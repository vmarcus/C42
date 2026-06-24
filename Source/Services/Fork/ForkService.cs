using System;
using System.Diagnostics;

namespace C42.Services;

public sealed class ForkService : IForkService
{
    public void StartFork(string? pageTitle)
    {
        Process.Start(new ProcessStartInfo
        {
            FileName = Environment.ProcessPath,
            Arguments = $"--fork --page {pageTitle ?? "Home"}",
            UseShellExecute = true
        });
    }
}
