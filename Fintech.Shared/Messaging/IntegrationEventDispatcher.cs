using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fintech.Shared.Messaging
{
    public sealed class IntegrationEventDispatcher : IIntegrationEventDispatcher
    {
        private readonly IEventBus _eventBus;
        private readonly ILogger<IntegrationEventDispatcher> _logger;

        public IntegrationEventDispatcher(IEventBus eventBus, ILogger<IntegrationEventDispatcher> logger)
        {
            _eventBus = eventBus;
            _logger = logger;
        }
        public async Task DispatchAsync<T>(T @event, string routingKey, CancellationToken ct = default)
        {
            // Logueamos qué vamos a publicar (tipo + routingKey)
            _logger.LogInformation(
                "Dispatching integration event {EventType} with routingKey {RoutingKey}",
                typeof(T).Name,
                routingKey);

            // Delegamos en IEventBus. Para RabbitMqEventBus, acá adentro se harán los publisher confirms.
            await _eventBus.PublishAsync(@event, routingKey, ct);

            // Si PublishAsync no tiró excepción, asumimos que el broker confirmó el mensaje
            _logger.LogInformation(
                "Integration event {EventType} dispatched successfully",
                typeof(T).Name);

        }
    }
}
