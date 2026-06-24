using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using C42.Navigation;

namespace C42.ViewModels;

public partial class HomeViewModel : ViewModelBase
{
    public HomeViewModel(INavigationService navigationService)
    {
        var items = navigationService.GetRoutes();
        foreach (var item in items.Where(item => item.Key is not "(none)"))
        {
            Routes.Add(new RouteElement { Key = item.Key, Items = item.Value });
        }
    }

    public override Task OnViewActivated(CancellationToken viewCts = default)
    {
        base.OnViewActivated(viewCts);

        return Task.CompletedTask;
    }

    public ObservableCollection<RouteElement> Routes { get; set; } = [];
}

public class RouteElement
{
    public string? Key { get; set; }
    public List<RouteItem>? Items { get; set; }
}
