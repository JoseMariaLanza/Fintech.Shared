namespace Fintech.Shared.Messaging
{
    public interface IIntegrationEventDispatcher
    {
        Task DispatchAsync<T>(T @event, string routingKey, CancellationToken ct = default);
    }
}
