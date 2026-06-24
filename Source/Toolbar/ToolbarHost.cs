using System;
using System.Collections.Generic;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;

namespace C42.Toolbar;

public sealed partial class ToolbarHost : ObservableObject, IToolbarHost
{
    private ToolbarContext? _shared;
    private long _sequence;
    private readonly List<ToolbarLayer> _layers = [];

    private ToolbarRegionViewModel NavigationVm { get; } = new();
    private ToolbarRegionViewModel MainVm { get; } = new();
    private ToolbarRegionViewModel ContextualVm { get; } = new();
    private ToolbarRegionViewModel StatusVm { get; } = new();
    public IToolbarRegion Navigation => NavigationVm;
    public IToolbarRegion Main => MainVm;
    public IToolbarRegion Contextual => ContextualVm;
    public IToolbarRegion Status => StatusVm;

    [ObservableProperty] private object? _searchContent;
    [ObservableProperty] private ToolbarContext? _activeContext;

    partial void OnActiveContextChanged(ToolbarContext? value)
    {
        Rebuild();
    }

    public void SetShared(ToolbarContext context)
    {
        _shared = context;
        Rebuild();
    }

    public void ClearShared()
    {
        _shared = null;
        Rebuild();
    }

    public void SetActive(ToolbarContext? context)
    {
        ActiveContext = context;
    }

    public IToolbarScope Push(ToolbarContext context)
    {
        var layer = new ToolbarLayer(context, ++_sequence);

        _layers.Add(layer);

        Rebuild();

        return new ToolbarScope(() =>
        {
            _layers.Remove(layer);

            Rebuild();
        });
    }

    private IEnumerable<ToolbarContext> EnumerateContexts()
    {
        if (_shared != null)
            yield return _shared;

        if (ActiveContext != null)
            yield return ActiveContext;

        foreach (var layer in _layers.OrderBy(x => x.Sequence))
            yield return layer.Context;
    }

    private void Rebuild()
    {
        var contexts = EnumerateContexts().ToList();
        RebuildRegion(NavigationVm, ToolbarRegion.Navigation, contexts);
        RebuildRegion(MainVm, ToolbarRegion.Main, contexts);
        RebuildRegion(ContextualVm, ToolbarRegion.Contextual, contexts);
        RebuildRegion(StatusVm, ToolbarRegion.Status, contexts);
        SearchContent = contexts.LastOrDefault(x => x.SearchContent != null)?.SearchContent;
    }

    private static void RebuildRegion(
        ToolbarRegionViewModel region,
        ToolbarRegion targetRegion,
        IReadOnlyList<ToolbarContext> contexts)
    {
        var items = contexts
                .SelectMany(x => x.Items)
                .Where(x => x.Region == targetRegion)
                .OrderBy(x => x.Priority)
                .ToList();
        region.Replace(items);
    }

    public void Invalidate()
    {
        Rebuild();
    }
}
