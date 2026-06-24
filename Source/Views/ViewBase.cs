using C42.Activatable;
using CommunityToolkit.Mvvm.DependencyInjection;

namespace C42.Views;

public class ViewBase<T> : ActivatableView where T : class
{
    protected ViewBase()
    {
        ViewModel = Ioc.Default.GetRequiredService<T>();
        DataContext = ViewModel;
    }

    protected T ViewModel { get; }
}
