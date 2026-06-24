using System;
using System.IO;
using System.IO.Pipes;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using AsyncAwaitBestPractices;
using Serilog;

namespace C42.Services;

public sealed class SingleInstanceService : IDisposable
{
    private const string MutexName = "A8CBB1F7-5F7F-4B8C-8A9B-45A5B4B1E001";
    private const string PipeName = "A8CBB1F7-5F7F-4B8C-8A9B-45A5B4B1E001";

    private readonly Mutex _mutex;
    private readonly CancellationTokenSource _cts = new();

    public bool IsPrimaryInstance { get; }

    public event Action<InstanceMessage>? MessageReceived;

    public SingleInstanceService()
    {
        _mutex = new Mutex(initiallyOwned: true, name: MutexName, createdNew: out var createdNew);

        IsPrimaryInstance = createdNew;

        if (IsPrimaryInstance)
        {
            RunServerAsync(_cts.Token).SafeFireAndForget();
        }
    }

    private async Task RunServerAsync(CancellationToken token)
    {
        while (!token.IsCancellationRequested)
        {
            try
            {
                await using var server = new NamedPipeServerStream(PipeName, PipeDirection.In);
                await server.WaitForConnectionAsync(token);
                using var reader = new StreamReader(server);
                var json = await reader.ReadToEndAsync(token);
                var message = JsonSerializer.Deserialize<InstanceMessage>(json);
                if (message != null)
                    MessageReceived?.Invoke(message);
            }
            catch (OperationCanceledException)
            {
                break;
            }
            catch (Exception ex)
            {
                Log.Error("Error processing message", ex);
            }
        }
    }

    public static async Task<bool> SendToPrimaryAsync(InstanceMessage message)
    {
        try
        {
            await using var client = new NamedPipeClientStream(".", PipeName, PipeDirection.Out);

            await client.ConnectAsync(1000);

            await using var writer = new StreamWriter(client);

            var json = JsonSerializer.Serialize(message);

            await writer.WriteAsync(json);
            await writer.FlushAsync();

            return true;
        }
        catch
        {
            return false;
        }
    }

    public void Dispose()
    {
        _cts.Cancel();
        _mutex.Dispose();
        _cts.Dispose();
    }
}
