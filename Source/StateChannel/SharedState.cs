using System;
using System.Collections.Concurrent;

namespace C42.StateChannel;

public sealed class SharedState : ISharedState
{
    private readonly ConcurrentDictionary<string, object> _channels = new();

    public SharedStateChannel<T> Channel<T>(SharedStateKey<T> key, T initialValue = default!)
    {
        var channelObj = _channels.GetOrAdd(
            key.Value,
            _ => new SharedStateChannel<T>(initialValue));

        if (channelObj is not SharedStateChannel<T> typed)
        {
            throw new InvalidOperationException(
                $"Channel '{key.Value}' already exists with another type. Requested: {typeof(T).Name}");
        }

        return typed;
    }

    public T? Get<T>(SharedStateKey<T> key)
    {
        return Channel(key!).Value;
    }

    public void Set<T>(SharedStateKey<T> key, T value)
    {
        Channel(key!).Value = value;
    }

    public IDisposable Subscribe<T>(SharedStateKey<T> key, Action<T> onChanged, bool invokeImmediately = false)
    {
        return Channel(key!).Subscribe(onChanged!, invokeImmediately);
    }
}
