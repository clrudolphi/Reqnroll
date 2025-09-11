using Paramore.Brighter;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Reqnroll.Infrastructure.StepExecBrighter.Handlers;

public class PreambleHandler<T> : RequestHandlerAsync<T> where T : ExecuteStepCommand, IRequest
{
    public override async Task<T> HandleAsync(T command, CancellationToken cancellationToken = default)
    {
        await command.TestExecutionEngine.Preamble(command.ContextManager, command.StepInstance, command.StepExecutionContext);
        return await base.HandleAsync(command, cancellationToken);
    }
}
public class PreambleAttribute : RequestHandlerAttribute
{

    public PreambleAttribute(int step, HandlerTiming timing = HandlerTiming.Before)
        : base(step, timing)
    { }


    public override Type GetHandlerType()
    {
        return typeof(PreambleHandler<>);
    }
}