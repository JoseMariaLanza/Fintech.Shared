namespace Fintech.Shared.Messaging
{
    public interface IEventBus
    {
        Task PublishAsync<T>(T @event, string? routingKey  = null, CancellationToken ct = default);
    }
}
