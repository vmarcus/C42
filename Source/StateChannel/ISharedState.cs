using System;

namespace C42.StateChannel;

public interface ISharedState
{
    SharedStateChannel<T> Channel<T>(SharedStateKey<T> key, T initialValue = default!);

    T? Get<T>(SharedStateKey<T> key);

    void Set<T>(SharedStateKey<T> key, T value);

    IDisposable Subscribe<T>(SharedStateKey<T> key, Action<T> onChanged, bool invokeImmediately = false);
}
