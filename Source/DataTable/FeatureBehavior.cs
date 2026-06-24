using Avalonia;
using Avalonia.Xaml.Interactivity;

namespace C42.DataTable;

public abstract class FeatureBehavior<T> : Behavior<T>, IFeatureBehavior
    where T : AvaloniaObject
{
    public abstract DataGridFeature Feature { get; }

    public virtual void Enable() => OnFeatureEnabled();
    public virtual void Disable() => OnFeatureDisabled();

    protected virtual void OnFeatureEnabled() { }
    protected virtual void OnFeatureDisabled() { }
}
