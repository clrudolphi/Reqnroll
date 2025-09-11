using Reqnroll.Bindings;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Reqnroll.Infrastructure.StepExecBrighter;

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
    public bool isStepSkippedBecauseOfPreviousErrors = false;
}
