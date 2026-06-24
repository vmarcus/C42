using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using AsyncAwaitBestPractices;
using Avalonia.Collections;
using C42.DataTable;
using C42.Services;
using C42.StateChannel;
using C42.StateKeys;
using CommunityToolkit.Mvvm.ComponentModel;

namespace C42.ViewModels;

public partial class InitialPackagesViewModel(ISharedState sharedState, IDependentFilterService dependentFilterService)
    : ViewModelBase
{
    private IDisposable? _querySubscription;
    private static readonly Debouncer Debouncer = new();

    public override async Task OnViewActivated(CancellationToken viewCts = default)
    {
        await base.OnViewActivated(viewCts);

        _querySubscription = sharedState
            .Subscribe(SharedStateKeys.SelectedDocument, DocumentsRowChanged, true);
    }

    public override void OnViewDeactivated()
    {
        base.OnViewDeactivated();

        _querySubscription?.Dispose();
        _querySubscription = null;
    }

    private void DocumentsRowChanged(Dictionary<string, object>? selectedRow)
    {
        if (selectedRow == null)
            return;

        const string orderIdColumn = "OrderID";
        Debouncer.RunAsync(ct =>
        {
            dependentFilterService.BuildAndExecute(State, selectedRow, [orderIdColumn], ct);
            return Task.CompletedTask;
        }).SafeFireAndForget();
    }

    public AvaloniaDictionary<string, object> Options { get; set; } = new()
    {
        { "ScriptName", "InitialPackages" },
        { "PageSize", 300 }
    };

    [ObservableProperty] private GridState _state = new();
    [ObservableProperty] private string? _initialQuery;
    [ObservableProperty] private Dictionary<string, object>? _selectedRow;
}
