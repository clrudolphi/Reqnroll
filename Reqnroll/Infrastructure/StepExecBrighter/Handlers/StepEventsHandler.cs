using Paramore.Brighter;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Reqnroll.Infrastructure.StepExecBrighter.Handlers;

public class StepEventsHandler<T> : RequestHandlerAsync<T> where T : ExecuteStepCommand, IRequest
{
    public override async Task<T> HandleAsync(T command, CancellationToken cancellationToken = default)
    {
        (var status, var except) = await command.TestExecutionEngine.PublishBeforeStepEvent(command.ContextManager, command.StepExecutionContext);
        command.StepExecutionContext.stepStatus = status;
        command.StepExecutionContext.stepException = except;

        command = await base.HandleAsync(command, cancellationToken);

        await command.TestExecutionEngine.PublishAfterStepEvent(command.ContextManager, command.StepExecutionContext);
        return command;
    }
}

public class StepEventsAttribute : RequestHandlerAttribute
{
    public StepEventsAttribute(int step, HandlerTiming timing = HandlerTiming.Before)
        : base(step, timing)
    { }

    public override Type GetHandlerType()
    {
        return typeof(StepEventsHandler<>);
    }
}