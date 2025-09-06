* State Machine Definition For the Step Execution logic within TestExecutionEngine

The method `ExecuteStepAsync` within the `TestExecutionEngine` has been modified 
to use a state machine (leveraging the `stateless` library).

```mermaid
stateDiagram-v2
    [*] --> Initializing

    Initializing --> FindingMatchingStepBinding: ExecuteStep
    FindingMatchingStepBinding --> CalculatingArguments: Match Found
    FindingMatchingStepBinding --> FiringStepStartedEvent: Match Not Found
    FindingMatchingStepBinding --> FiringStepStartedEvent: when status != OK 

    CalculatingArguments --> HandlingObsolete: Arguments OK
    CalculatingArguments --> TracingStepStatus: Arguments Failed
 
    HandlingObsolete --> ExecutingBeforeStepHook: Not Obsolete
    HandlingObsolete --> TracingStepStatus: Obsolete
  
    ExecutingBeforeStepHook--> FiringStepStartedEvent: BeforeStepHookExecuted
    ExecutingBeforeStepHook --> TracingStepStatus: BeforeStepHookException

    FiringStepStartedEvent--> ExecutingBinding: StepStartedEventFired
    FiringStepStartedEvent --> ExecutingSkipHandlers: StepStartedEventFired

    ExecutingBinding--> TracingStepStatus: BindingExecuted
    ExecutingSkipHandlers--> TracingStepStatus: SkipHandlersExecuted

    TracingStepStatus --> FiringStepFinishedEvent: StepStatusTraced

    FiringStepFinishedEvent--> ExecutingAfterStepHook: StepFinishedEventFired
    FiringStepFinishedEvent --> [*]: StepFinishedEventFired
    ExecutingAfterStepHook --> [*]: AfterStepHookExecuted
```