using System;
using System.Collections.Generic;
using UnityEngine;

namespace BunkerMaster.Core
{
    /// <summary>
    /// Typed publish/subscribe hub, so systems never reference each other directly.
    /// Subscribe in OnEnable, unsubscribe in OnDisable.
    /// </summary>
    public static class EventBus
    {
        private static readonly Dictionary<Type, Delegate> _handlers = new();

        public static void Subscribe<T>(Action<T> handler) where T : struct, IGameEvent
        {
            _handlers.TryGetValue(typeof(T), out Delegate current);
            _handlers[typeof(T)] = (Action<T>)current + handler;
        }

        public static void Unsubscribe<T>(Action<T> handler) where T : struct, IGameEvent
        {
            if (!_handlers.TryGetValue(typeof(T), out Delegate current)) return;

            Action<T> remaining = (Action<T>)current - handler;
            if (remaining == null) _handlers.Remove(typeof(T));
            else _handlers[typeof(T)] = remaining;
        }

        public static void Publish<T>(T gameEvent) where T : struct, IGameEvent
        {
            if (_handlers.TryGetValue(typeof(T), out Delegate current))
                ((Action<T>)current).Invoke(gameEvent);
        }

        // The project enters Play mode without a domain reload, so static state
        // would otherwise survive from the previous run.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        public static void Clear() => _handlers.Clear();
    }
}
