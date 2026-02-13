namespace Fintech.Shared.Messaging
{
    // Contrato común para buses de eventos (InMemory, RabbitMQ, etc.)
    public interface IEventBus
    {
        // Publica un evento (routingKey opcional para buses que la usan)
        Task PublishAsync<T>(T @event, string? routingKey = null, CancellationToken ct = default);

        // Se suscribe a un tipo de evento y ejecuta un handler asíncrono por mensaje
        void Subscribe<T>(Func<T, Task> handler);
        // Nota: usamos Func<T, Task> para mantenerlo simple y compatible con tu InMemory actual.
        // Cuando pasemos a RabbitMQ, el adapter implementará esta misma firma.
    }
}
