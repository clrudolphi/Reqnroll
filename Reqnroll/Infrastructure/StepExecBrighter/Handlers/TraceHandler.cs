using Paramore.Brighter;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Reqnroll.Infrastructure.StepExecBrighter.Handlers;

public class TraceHandler<T> : RequestHandlerAsync<T> where T : ExecuteStepCommand, IRequest
{
    public override async Task<T> HandleAsync(T command, CancellationToken cancellationToken = default)
    {
        command.TestExecutionEngine.TraceStepExecution(command.StepInstance, command.StepExecutionContext);
        return await base.HandleAsync(command, cancellationToken);
    }
}

public class TraceAttribute : RequestHandlerAttribute
{
    public TraceAttribute(int step, HandlerTiming timing = HandlerTiming.Before)
        : base(step, timing)
    { }

    public override Type GetHandlerType()
    {
        return typeof(TraceHandler<>);
    }
}