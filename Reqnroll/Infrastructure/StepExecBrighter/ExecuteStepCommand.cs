using Paramore.Brighter;
using Reqnroll.Bindings;
using System;

namespace Reqnroll.Infrastructure.StepExecBrighter;

public class ExecuteStepCommand : Command
{
    public ExecuteStepCommand(IContextManager contextManager, StepInstance stepInstance, StepExecutionContext stepExecutionContext, TestExecutionEngine testExecutionEngine)
        : base(Guid.NewGuid())
    {
        ContextManager = contextManager;
        StepInstance = stepInstance;
        TestExecutionEngine = testExecutionEngine;
        StepExecutionContext = stepExecutionContext;
    }
    public IContextManager ContextManager { get; private set; }
    public StepInstance StepInstance { get; private set; }

    public TestExecutionEngine TestExecutionEngine { get; private set; }

    public StepExecutionContext StepExecutionContext {get; private set;}
}
