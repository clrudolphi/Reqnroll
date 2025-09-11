using Paramore.Brighter;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Reqnroll.Infrastructure.StepExecBrighter.Handlers;

public class CalculateArgumentsHandler<T> : RequestHandlerAsync<ExecuteStepCommand> 
{
    public override async Task<ExecuteStepCommand> HandleAsync(ExecuteStepCommand command, CancellationToken cancellationToken = default)
    {
        (var status, var except) = await command.TestExecutionEngine.CalculateArguments(
            command.StepExecutionContext);
        command.StepExecutionContext.stepStatus = status;
        command.StepExecutionContext.stepException = except;
        return await base.HandleAsync(command, cancellationToken);
    }
}

public class CalculateArgumentsAttribute : RequestHandlerAttribute
{
    public CalculateArgumentsAttribute(int step, HandlerTiming timing = HandlerTiming.Before)
        : base(step, timing)
    { }

    public override Type GetHandlerType()
    {
        return typeof(CalculateArgumentsHandler<>);
    }
}