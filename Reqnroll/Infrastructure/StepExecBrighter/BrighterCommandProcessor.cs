using Paramore.Brighter;
using Paramore.Brighter.Transforms.Storage;
using Reqnroll.BoDi;
using Reqnroll.Infrastructure.StepExecBrighter.Handlers;
using System;
using System.Collections.Generic;
using System.Text;

namespace Reqnroll.Infrastructure.StepExecBrighter;

public interface IBrighterCommandProcessor
{
    CommandProcessor CommandProcessor { get; }
}

public class BrighterCommandProcessor : IBrighterCommandProcessor
{
    private SubscriberRegistry registry;
    public CommandProcessor CommandProcessor { get; private set; }
    public BrighterCommandProcessor(IAmAHandlerFactoryAsync handlerFactory)
    {
        registry = new SubscriberRegistry();
        registry.RegisterAsync<ExecuteStepCommand, InvokeHandler>();

        CommandProcessor = CommandProcessorBuilder.With()
            .Handlers(new HandlerConfiguration(registry, handlerFactory))
            .DefaultPolicy()
            .NoExternalBus()
            .RequestContextFactory(new InMemoryRequestContextFactory())
            .Build();
    }
}

internal class HandlerFactory : IAmAHandlerFactoryAsync
{
    private readonly IObjectContainer _objectContainer;

    public HandlerFactory(IObjectContainer objectContainer)
    {
        _objectContainer = objectContainer;
    }
    public IHandleRequestsAsync Create(Type handlerType)
    {
        return (IHandleRequestsAsync)_objectContainer.Resolve(handlerType);
    }

    public void Release(IHandleRequestsAsync handler)
    {
    }
}