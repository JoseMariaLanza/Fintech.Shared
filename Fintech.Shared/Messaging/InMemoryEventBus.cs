using System.Collections.Concurrent;

namespace Fintech.Shared.Messaging
{
    // Bus en memoria con Publish + Subscribe (solo para Dev/Test).
    public sealed class InMemoryEventBus : IEventBus
    {
        // Solo para inspección en tests: “bandeja” por tipo de evento (Drain<T>())
        private static readonly ConcurrentDictionary<Type, List<object>> _events = new();

        // Subscriptores por tipo de evento
        private static readonly ConcurrentDictionary<Type, List<Func<object, Task>>> _subs = new();

        public Task PublishAsync<T>(T @event, string? routingKey = null, CancellationToken ct = default)
        {
            //var list = _events.GetOrAdd(typeof(T), _ => new List<object>());
            //list.Add(@event!);
            //return Task.CompletedTask;

            // Guarda para assertions en tests
            var list = _events.GetOrAdd(typeof(T), _ => new List<object>());
            list.Add(@event!);

            // Notifica a quien se haya suscripto a este T
            if (_subs.TryGetValue(typeof(T), out var handlers))
            {
                var tasks = handlers.Select(h => h(@event!));
                return Task.WhenAll(tasks);
            }
            return Task.CompletedTask;
        }

        // Helpers para tests
        public static IReadOnlyList<T> Drain<T>()
        {
            if (_events.TryGetValue(typeof(T), out var list))
            {
                var typed = list.Cast<T>().ToList();
                list.Clear();
                return typed;
            }
            return Array.Empty<T>();
        }

        public static void ClearAll() => _events.Clear();

        public void Subscribe<T>(Func<T, Task> handler)
        {
            var list = _subs.GetOrAdd(typeof(T), _ => new List<Func<object, Task>>());
            list.Add(e => handler((T)e));
        }
    }
}
