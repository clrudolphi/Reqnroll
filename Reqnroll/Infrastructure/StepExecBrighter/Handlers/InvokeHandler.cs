using Paramore.Brighter;
using System.Threading;
using System.Threading.Tasks;

namespace Reqnroll.Infrastructure.StepExecBrighter.Handlers;

public class InvokeHandler : RequestHandlerAsync<ExecuteStepCommand>
{
    [Preamble(step: 1)]
    [FindMatch(step: 2)]
    [CalculateArguments(step: 3)]
    [ObsoleteHandler(step: 4)]
    [StepHooks(step: 5)]
    [StepEvents(step: 6)]
    [Trace(step: 7, HandlerTiming.After)]
    public override async Task<ExecuteStepCommand> HandleAsync(ExecuteStepCommand command, CancellationToken cancellationToken = default)
    {
        (var status, var except) = await command.TestExecutionEngine.InvokeBinding(
            command.ContextManager,
            command.StepExecutionContext);
        command.StepExecutionContext.stepStatus = status;
        command.StepExecutionContext.stepException = except;
        return await base.HandleAsync(command, cancellationToken);
    }
}