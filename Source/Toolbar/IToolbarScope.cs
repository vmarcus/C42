using System;

namespace C42.Toolbar;

public interface IToolbarScope : IDisposable
{
    bool IsDisposed { get; }
}
