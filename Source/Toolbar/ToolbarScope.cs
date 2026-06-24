using System;

namespace C42.Toolbar;

public sealed class ToolbarScope : IToolbarScope
{
    private readonly Action _dispose;
    public bool IsDisposed { get; private set; }

    public ToolbarScope(Action dispose)
    {
        _dispose = dispose;
    }

    public void Dispose()
    {
        if (IsDisposed) return;
        IsDisposed = true;
        _dispose();
    }
}
