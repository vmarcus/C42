using System;
using System.Threading;
using System.Threading.Tasks;
using AsyncAwaitBestPractices;
using Microsoft.Extensions.Logging;

namespace C42.Activatable;

public sealed class ViewActivationHost(Func<object?> dataContextAccessor, ILogger logger)
{
    private CancellationTokenSource? _activationCts;

    public void Activate()
    {
        if (dataContextAccessor() is not IViewActivation vm)
            return;

        _activationCts?.Cancel();
        _activationCts?.Dispose();

        _activationCts = new CancellationTokenSource();

        RunActivationAsync(vm, _activationCts.Token).SafeFireAndForget();
    }

    public void Deactivate()
    {
        _activationCts?.Cancel();
        _activationCts?.Dispose();
        _activationCts = null;

        if (dataContextAccessor() is IViewActivation vm)
            vm.OnViewDeactivated();
    }

    private async Task RunActivationAsync(IViewActivation vm, CancellationToken token)
    {
        try
        {
            await vm.OnViewActivated(token);
        }
        catch (OperationCanceledException)
        {
        }
        catch (Exception ex)
        {
            const string message = "Error during view activation";
            logger.LogError(ex, message);
            throw new ApplicationException(message, ex);
        }
    }
}
