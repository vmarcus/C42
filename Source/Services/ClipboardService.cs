using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Input.Platform;

namespace C42.Services;

public static class ClipboardService
{
    public static TopLevel? Owner { get; set; }

    public static async Task SetTextAsync(string text)
    {
        if (Owner?.Clipboard != null)
            await Owner.Clipboard.SetTextAsync(text);
    }
}
