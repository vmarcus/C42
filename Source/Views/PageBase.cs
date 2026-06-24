using C42.Activatable;
using CommunityToolkit.Mvvm.DependencyInjection;

namespace C42.Views;

public class PageBase<T> : ActivatablePage where T : class
{
    protected PageBase()
    {
        ViewModel = Ioc.Default.GetRequiredService<T>();
        DataContext = ViewModel;
    }

    protected T ViewModel { get; }
}
