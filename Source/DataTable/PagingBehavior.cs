using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using AsyncAwaitBestPractices;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Threading;
using Avalonia.VisualTree;
using C42.DataService;
using C42.Metadata;
using Microsoft.Extensions.Logging;
using CommunityToolkit.Mvvm.DependencyInjection;

namespace C42.DataTable;

public class PagingBehavior : FeatureBehavior<DataGrid>, IFeatureOptionsAware
{
    private static readonly ILogger<PagingBehavior> Logger;
    private static readonly IDataProvider DataProvider;
    private static readonly DataGridColumnFactory ColumnFactory;

    public static readonly AttachedProperty<string> ScriptNameProperty =
        AvaloniaProperty.RegisterAttached<DataGrid, string>("ScriptName", typeof(PagingBehavior));

    public static readonly AttachedProperty<int> PageSizeProperty =
        AvaloniaProperty.RegisterAttached<DataGrid, int>("PageSize", typeof(PagingBehavior), 200);

    public static readonly AttachedProperty<bool> IsLoadingProperty =
        AvaloniaProperty.RegisterAttached<DataGrid, bool>("IsLoading", typeof(PagingBehavior), true);

    private static readonly AttachedProperty<bool> InitOnAttachHookedProperty =
        AvaloniaProperty.RegisterAttached<DataGrid, bool>("InitOnAttachHooked", typeof(PagingBehavior), false);

    private static readonly AttachedProperty<CancellationTokenSource?> InitCtsProperty =
        AvaloniaProperty.RegisterAttached<DataGrid, CancellationTokenSource?>("InitCts", typeof(PagingBehavior));

    public static string GetScriptName(DataGrid obj) => obj.GetValue(ScriptNameProperty);
    public static void SetScriptName(DataGrid obj, string value) => obj.SetValue(ScriptNameProperty, value);
    public static int GetPageSize(DataGrid obj) => obj.GetValue(PageSizeProperty);
    public static void SetPageSize(DataGrid obj, int value) => obj.SetValue(PageSizeProperty, value);
    public static bool GetIsLoading(DataGrid obj) => obj.GetValue(IsLoadingProperty);
    public static void SetIsLoading(DataGrid obj, bool value) => obj.SetValue(IsLoadingProperty, value);

    static PagingBehavior()
    {
        Logger = Ioc.Default.GetRequiredService<ILogger<PagingBehavior>>();
        DataProvider = Ioc.Default.GetRequiredService<IDataProvider>();
        ColumnFactory = Ioc.Default.GetRequiredService<DataGridColumnFactory>();

        ScriptNameProperty.Changed.Subscribe(OnScriptNameChanged);
    }

    public void OnFeatureOptionsChanged(DataGrid grid)
    {
        var pageSize = grid.GetOption(FeatureOptionKeys.PageSize, 200);
        if (GetPageSize(grid) != pageSize)
            SetPageSize(grid, pageSize);

        var scriptName = grid.GetOption(FeatureOptionKeys.ScriptName, string.Empty);
        if (GetScriptName(grid) != scriptName)
            SetScriptName(grid, scriptName);
    }

    private static void OnScriptNameChanged(AvaloniaPropertyChangedEventArgs<string> e)
    {
        if (e.Sender is not DataGrid grid)
            return;

        var newSql = e.NewValue.Value;

        if (string.IsNullOrEmpty(newSql) || string.IsNullOrWhiteSpace(newSql))
            return;

        TrySetIsLoading(grid, true);

        var cts = ReplaceInitCts(grid);

        if (!GetIsLoading(grid))
        {
            if (grid.GetValue(InitOnAttachHookedProperty))
                return;

            grid.SetValue(InitOnAttachHookedProperty, true);
            grid.AttachedToVisualTree += OnAttached;
            return;

            void OnAttached(object? _, VisualTreeAttachmentEventArgs __)
            {
                grid.AttachedToVisualTree -= OnAttached;
                grid.SetValue(InitOnAttachHookedProperty, false);
                var currentCts = grid.GetValue(InitCtsProperty);
                if (currentCts is null) return;
                RunInitializeSafeAsync(grid, currentCts.Token)
                    .SafeFireAndForget(onException: ex => App.LogUnhandledException(ex, nameof(PagingBehavior)));
            }
        }

        RunInitializeSafeAsync(grid, cts.Token)
            .SafeFireAndForget(onException: ex => App.LogUnhandledException(ex, nameof(PagingBehavior)));
    }

    private static void TrySetIsLoading(DataGrid grid, bool value) =>
        Dispatcher.UIThread.Invoke(() => SetIsLoading(grid, value));

    private static CancellationTokenSource ReplaceInitCts(DataGrid grid)
    {
        var old = grid.GetValue(InitCtsProperty);
        if (old is not null)
        {
            old.Cancel();
            old.Dispose();
        }

        var @new = new CancellationTokenSource();
        grid.SetValue(InitCtsProperty, @new);
        return @new;
    }

    private static async Task RunInitializeSafeAsync(DataGrid grid, CancellationToken cancellationToken)
    {
        if (cancellationToken.IsCancellationRequested)
            return;

        try
        {
            await Initialize(grid, cancellationToken).ConfigureAwait(false);

            if (cancellationToken.IsCancellationRequested)
                return;

            TrySetIsLoading(grid, false);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            TrySetIsLoading(grid, true);
        }
        catch (Exception ex)
        {
            TrySetIsLoading(grid, true);
            Logger.LogError("[{DynamicMetadataName}] Initialize failed: {Exception}", nameof(PagingBehavior), ex);
            throw;
        }
    }

    private static async Task Initialize(DataGrid grid, CancellationToken cancellationToken = default)
    {
        var sql = GetScriptName(grid);
        var pageSize = GetPageSize(grid);

        try
        {
            var metadata = await DataProvider.GetMetadata(sql, cancellationToken);
            if (metadata.Count == 0) return;

            grid.Columns.Clear();

            cancellationToken.ThrowIfCancellationRequested();

            foreach (var m in metadata)
            {
                var col = ColumnFactory?.Create(m);
                if (col == null) continue;
                col.IsVisible = m.IsVisible;
                col.SortMemberPath = m.Name; // важно для сортировки
                if (m.Width.HasValue) col.Width = new DataGridLength(m.Width.Value);
                grid.Columns.Add(col);
            }

            if (grid.Tag is not GridState state)
            {
                state = new GridState
                {
                    Columns = metadata
                };
                grid.Tag = state;
            }
            else
            {
                state.Columns = metadata;
            }

            state.Collection = new VirtualizingCollection(DataProvider, sql, state, pageSize);
            // по дефолту берем первую колонку как ключ сортировки (как правило, так оно и бывает)
            state.SortColumn = grid.Columns.FirstOrDefault()?.SortMemberPath;
            if (state.SortColumn != null && state.Collection.Items.Count > 0)
            {
                state.Collection.Items[0].TryGetValue(state.SortColumn, out var value);
                // if (value != null) state.Filters.Items.Add(state.SortColumn, value);
            }

            grid.ItemsSource = state.Collection.Items;
            await LoadPage(grid, cancellationToken);

            state.Filters.FiltersContextChanged += async () =>
            {
                TrySetIsLoading(grid, true);
                state.Collection.Items.Clear();
                state.Collection.HasMoreItems = true;
                await LoadPage(grid, cancellationToken);
                TrySetIsLoading(grid, false);
            };
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
        }
        catch (Exception e)
        {
            Logger.LogInformation(e, "Data loading failed for {GridControl}", grid.Name);
            throw;
        }

        AttachVerticalScroll(grid);
    }

    private static async Task LoadPage(DataGrid grid, CancellationToken cancellationToken)
    {
        if (grid.Tag is not GridState state) return;
        await state.Collection?.LoadNextPage(cancellationToken)!;
        grid.SelectedIndex = 0;
    }

    private static void AttachVerticalScroll(DataGrid grid)
    {
        if (grid.Tag is not GridState) return;

        var vsb = grid.GetVisualDescendants()
            .OfType<ScrollBar>()
            .FirstOrDefault(x => x.Name == "PART_VerticalScrollbar");

        if (vsb is null) return;

        vsb.ValueChanged -= OnScrollBarValueChanged;
        vsb.ValueChanged += OnScrollBarValueChanged;
        return;

        void OnScrollBarValueChanged(object? sender, RangeBaseValueChangedEventArgs e)
        {
            if (sender is not ScrollBar sb) return;
            if (grid.Tag is not GridState state) return;
            if (e.NewValue < sb.Maximum * 0.9) return;
            // почти внизу
            state.Collection!.LoadNextPage(CancellationToken.None)
                .SafeFireAndForget(onException: ex => App.LogUnhandledException(ex, nameof(PagingBehavior)));
        }
    }

    public override DataGridFeature Feature { get; } = DataGridFeature.Paging;
}
