using Avalonia.Controls;
using Avalonia.Interactivity;
using CommunityToolkit.Mvvm.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace C42.Activatable;

public class ActivatableView : UserControl
{
    private readonly ViewActivationHost _activation;

    protected ActivatableView()
    {
        _activation = new ViewActivationHost(
            () => DataContext,
            Ioc.Default.GetRequiredService<ILogger<ActivatableView>>());
    }

    protected override void OnLoaded(RoutedEventArgs e)
    {
        base.OnLoaded(e);
        _activation.Activate();
    }

    protected override void OnUnloaded(RoutedEventArgs e)
    {
        base.OnUnloaded(e);
        _activation.Deactivate();
    }
}
