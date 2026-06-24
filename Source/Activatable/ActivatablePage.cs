using Avalonia.Controls;
using Avalonia.Interactivity;
using CommunityToolkit.Mvvm.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace C42.Activatable;

public class ActivatablePage : ContentPage
{
    private readonly ViewActivationHost _activation;

    protected ActivatablePage()
    {
        _activation = new ViewActivationHost(
            () => DataContext,
            Ioc.Default.GetRequiredService<ILogger<ActivatablePage>>());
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
