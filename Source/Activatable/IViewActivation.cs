using System.Threading;
using System.Threading.Tasks;

namespace C42.Activatable;

public interface IViewActivation
{
    Task OnViewActivated(CancellationToken viewCts = default);
    void OnViewDeactivated();
}
