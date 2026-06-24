using System;
using System.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel;

namespace C42.StateChannel;

public sealed partial class SharedStateChannel<T>(T initialValue = default!) : ObservableObject
{
    [ObservableProperty]
    private T _value = initialValue;

    public IDisposable Subscribe(Action<T> onChanged, bool invokeImmediately = false)
    {
        PropertyChangedEventHandler handler = (_, e) =>
        {
            if (e.PropertyName == nameof(Value))
                onChanged(Value);
        };

        PropertyChanged += handler;

        if (invokeImmediately)
            onChanged(Value);

        return new Subscription(() => PropertyChanged -= handler);
    }

    private sealed class Subscription : IDisposable
    {
        private readonly Action _dispose;
        private bool _isDisposed;

        public Subscription(Action dispose)
        {
            _dispose = dispose;
        }

        public void Dispose()
        {
            if (_isDisposed)
                return;

            _isDisposed = true;
            _dispose();
        }
    }
}
