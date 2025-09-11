using Paramore.Brighter;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Reqnroll.Infrastructure.StepExecBrighter.Handlers;

public class StepHooksHandler<T> : RequestHandlerAsync<T> where T : ExecuteStepCommand, IRequest
{
    public override async Task<T> HandleAsync(T command, CancellationToken cancellationToken = default)
    {
        (var status, var except) = await command.TestExecutionEngine.InvokeBeforeHook(command.StepExecutionContext);
        command.StepExecutionContext.stepStatus = status;
        command.StepExecutionContext.stepException = except;

        command = await base.HandleAsync(command, cancellationToken);

        await command.TestExecutionEngine.InvokeAfterHook(command.StepExecutionContext);
        return command;
    }
}

public class StepHooksAttribute : RequestHandlerAttribute
{
    public StepHooksAttribute(int step, HandlerTiming timing = HandlerTiming.Before)
        : base(step, timing)
    { }

    public override Type GetHandlerType()
    {
        return typeof(StepHooksHandler<>);
    }
}