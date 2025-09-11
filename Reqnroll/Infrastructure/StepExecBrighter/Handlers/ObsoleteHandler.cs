using Paramore.Brighter;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Reqnroll.Infrastructure.StepExecBrighter.Handlers;

internal class ObsoleteHandler<T> : RequestHandlerAsync<ExecuteStepCommand> where T : ExecuteStepCommand, IRequest
{
    public override async Task<ExecuteStepCommand> HandleAsync(ExecuteStepCommand command, CancellationToken cancellationToken = default)
    {
        (var status, var except) = await command.TestExecutionEngine.HandleObsoleteStepDefinition(command.StepExecutionContext);
        command.StepExecutionContext.stepStatus = status;
        command.StepExecutionContext.stepException = except;
        return await base.HandleAsync(command, cancellationToken);
    }

}

public class ObsoleteHandlerAttribute : RequestHandlerAttribute
{
    public ObsoleteHandlerAttribute(int step, HandlerTiming timing = HandlerTiming.Before)
        : base(step, timing)
    { }

    public override Type GetHandlerType()
    {
        return typeof(ObsoleteHandler<>);
    }
}