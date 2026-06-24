using System.Threading;
using System.Threading.Tasks;
using C42.Activatable;
using CommunityToolkit.Mvvm.ComponentModel;

namespace C42.ViewModels;

public abstract class ViewModelBase : ObservableRecipient, IViewActivation
{
    public virtual Task OnViewActivated(CancellationToken viewCts = default) => Task.CompletedTask;
    public virtual void OnViewDeactivated() {}
}
