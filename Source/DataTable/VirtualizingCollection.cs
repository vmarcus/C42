using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Threading;
using System.Threading.Tasks;
using C42.DataService;

namespace C42.DataTable;

public class VirtualizingCollection(
    IDataProvider provider,
    string scriptName,
    GridState gridState,
    int pageSize = 200)
{
    private readonly SemaphoreSlim _loadLock = new(1, 1);
    public ObservableCollection<Dictionary<string, object>> Items { get; } = [];
    public bool HasMoreItems = true;

    public void Clear()
    {
        Items.Clear();
        HasMoreItems = true;
    }

    public async Task LoadNextPage(CancellationToken token = default)
    {
        if (!HasMoreItems) return;

        if (!await _loadLock.WaitAsync(0, token)) return;

        try
        {
            if (!HasMoreItems) return; // повторная проверка после захвата семафора

            var offset = Items.Count;
            var page = await provider.GetPage(scriptName, offset, pageSize, gridState, token);
            if (page.Count < pageSize) HasMoreItems = false;

            foreach (var item in page)
                Items.Add(item);
        }
        finally
        {
            _loadLock.Release();
        }
    }

    public async Task Reload()
    {
        Clear();
        await LoadNextPage(CancellationToken.None);
    }
}
