using System;
using System.Threading;
using System.Threading.Tasks;

namespace C42.Services;

public class Debouncer
{
    private CancellationTokenSource? _cts;

    public async Task RunAsync(Func<CancellationToken, Task> action, int delayMs = 300)
    {
        // Корректно отменяем предыдущий запуск, если он есть
        var previous = _cts;
        if (previous is not null)
        {
            await previous.CancelAsync();
            previous.Dispose();
        }

        var cts = new CancellationTokenSource();
        _cts = cts;
        var token = cts.Token;

        try
        {
            await Task.Delay(delayMs, token);
            await action(token);
        }
        catch (OperationCanceledException)
        {
            // ожидаемо при debounce
        }
    }
}

