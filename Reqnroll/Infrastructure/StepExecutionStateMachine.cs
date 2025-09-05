using Reqnroll.Bindings;
using Reqnroll.Configuration;
using Stateless;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Reqnroll.Infrastructure;

public enum State
{
    Initializing,
    FindingMatchingStepBinding,
    CalculatingArguments,
    HandlingObsolete,
    ExecutingBeforeStepHook,
    FiringStepStartedEvent,
    ExecutingBinding,
    ExecutingSkipHandlers,
    TracingStepStatus,
    FiringStepFinishedEvent,
    ExecutingAfterStepHook,
    End
}

public enum Trigger
{
    Initialized,
    MatchFound,
    MatchNotFound,
    ArgumentsOK,
    ArgumentsFailed,
    NotObsolete,
    Obsolete,
    StepStartedEventFired,
    BeforeStepHookExecuted,
    BeforeStepHookException,
    BindingExecuted,
    SkipHandlersExecuted,
    StepStatusTraced,
    StepFinishedEventFired,
    AfterStepHookExecuted
}
public class StepExecutionContext
{
    public ScenarioExecutionStatus stepStatus;
    public Exception stepException = null;
    public bool onStepStartHookExecuted = false;
    public BindingMatch match = null;
    public object[] arguments = null;
    public List<BindingMatch> candidatingMatches = null;
    public DurationHolder durationHolder = new DurationHolder();
    public bool SuppressRethrowOfException = false;
}

public class StepExecStateMachineState(IContextManager contextManager, StepInstance stepInstance, StepExecutionContext stepExecutionContext)
{
    public IContextManager ContextManager { get; } = contextManager;
    public StepInstance StepInstance { get; } = stepInstance;
    public StepExecutionContext StepExecutionContext { get; } = stepExecutionContext;
}

public class StepExecutionStateMachine
{
    private readonly StateMachine<State, Trigger> _machine;
    private readonly StepExecStateMachineState _context;

    public StepExecutionStateMachine(StepExecStateMachineState context, State initialState = State.Initializing)
    {
        _context = context;
        _machine = new StateMachine<State, Trigger>(initialState);


        // Configuration
        _machine.Configure(State.Initializing)
                .Permit(Trigger.Initialized, State.FindingMatchingStepBinding)
                // This is the * entry; OnEntryFromAsync is not needed for the initial trigger.
                ;
        _machine.Configure(State.FindingMatchingStepBinding)
                .PermitDynamic(Trigger.MatchFound, () => (context.StepExecutionContext.stepStatus != ScenarioExecutionStatus.OK) ? State.FiringStepStartedEvent : State.CalculatingArguments)
                .Permit(Trigger.MatchNotFound, State.FiringStepStartedEvent)
                .OnEntryAsync(async () => await OnFindingBindingMatchAsync(_context));
        ;

        _machine.Configure(State.CalculatingArguments)
            .Permit(Trigger.ArgumentsOK, State.HandlingObsolete)
            .Permit(Trigger.ArgumentsFailed, State.FiringStepStartedEvent)
            .OnEntryAsync(async () => await OnCalculatingArgumentsAsync(_context))
            ;

        _machine.Configure(State.HandlingObsolete)
            .Permit(Trigger.NotObsolete, State.ExecutingBeforeStepHook)
            .Permit(Trigger.Obsolete, State.FiringStepStartedEvent)
            .OnEntryAsync(async () => await OnHandlingObsoleteAsync(_context))
            ;

        _machine.Configure(State.ExecutingBeforeStepHook)
            .Permit(Trigger.BeforeStepHookException, State.TracingStepStatus)
            .Permit(Trigger.BeforeStepHookExecuted, State.FiringStepStartedEvent)
            .OnEntryAsync(async () => await OnExecutingBeforeStepHookAsync(_context))
            ;

        _machine.Configure(State.FiringStepStartedEvent)
            .PermitDynamic(Trigger.StepStartedEventFired, () =>
                (_context.StepExecutionContext.stepStatus == ScenarioExecutionStatus.OK)
                    ? State.ExecutingBinding
                    : State.ExecutingSkipHandlers)
            .OnEntryAsync(async () => await OnFiringStepStartedEventAsync(_context))
            ;

        _machine.Configure(State.ExecutingBinding)
            .Permit(Trigger.BindingExecuted, State.TracingStepStatus)
            .OnEntryAsync(async () => await OnExecutingBindingAsync(_context))
            ;

        _machine.Configure(State.ExecutingSkipHandlers)
            .Permit(Trigger.SkipHandlersExecuted, State.TracingStepStatus)
            .OnEntryAsync(async () => await OnExecutingSkipHandlersAsync(_context))
            ;

        _machine.Configure(State.TracingStepStatus)
            .Permit(Trigger.StepStatusTraced, State.FiringStepFinishedEvent)
            .OnEntryAsync(async () => await OnTracingStepStatusAsync(_context))
            ;

        _machine.Configure(State.FiringStepFinishedEvent)
            .PermitDynamic(Trigger.StepFinishedEventFired, () =>
            (_context.StepExecutionContext.onStepStartHookExecuted)
            ? State.ExecutingAfterStepHook
            : State.End)
            .OnEntryAsync(async () => await OnFiringStepFinishedEventAsync(_context))
            ;

        _machine.Configure(State.ExecutingAfterStepHook)
            .Permit(Trigger.AfterStepHookExecuted, State.End)
            .OnEntryAsync(async () => await OnExecutingAfterStepHookAsync(_context))
            ;
    }

    public async Task FireAsync(Trigger t)
    {
        await _machine.FireAsync(t);
    }
    // OnEntry/Exit functions
    public Func<StepExecStateMachineState, Task> OnFindingBindingMatchAsync;
    public Func<StepExecStateMachineState, Task> OnCalculatingArgumentsAsync;
    public Func<StepExecStateMachineState, Task> OnHandlingObsoleteAsync;
    public Func<StepExecStateMachineState, Task> OnExecutingBeforeStepHookAsync;
    public Func<StepExecStateMachineState, Task> OnFiringStepStartedEventAsync;
    public Func<StepExecStateMachineState, Task> OnExecutingBindingAsync;
    public Func<StepExecStateMachineState, Task> OnExecutingSkipHandlersAsync;
    public Func<StepExecStateMachineState, Task> OnTracingStepStatusAsync;
    public Func<StepExecStateMachineState, Task> OnFiringStepFinishedEventAsync;
    public Func<StepExecStateMachineState, Task> OnExecutingAfterStepHookAsync;

    public State CurrentState => _machine.State;
}

