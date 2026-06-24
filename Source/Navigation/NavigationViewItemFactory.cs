using System;
using System.Collections.Generic;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using FluentAvalonia.UI.Controls;

namespace C42.Navigation;

public sealed class NavigationViewItemFactory : INavigationViewItemFactory
{
    public IReadOnlyList<object> Create(IReadOnlyList<DiscoveredNavigationItem> navigationItems)
    {
        var result = new List<object>();

        var grouped = navigationItems
            .GroupBy(x => x.Group)
            .OrderBy(g => g.Min(x => x.Order));

        foreach (var group in grouped)
        {
            if (!string.IsNullOrWhiteSpace(group.Key))
            {
                result.Add(new FANavigationViewItemHeader
                {
                    Content = group.Key,
                });
            }

            result.AddRange(group
                .OrderBy(x => x.Order)
                .Select(item => new FANavigationViewItem
                {
                    Tag = item.Source,
                    Content = item.Title,
                    IconSource = GetIconSource(item.Icon),
                    SelectsOnInvoked = true
                }));
        }

        return result;
    }

    private static FAIconSource GetIconSource(string key)
    {
        var icon = Application.Current!.FindResource(key);
        if (icon is not UnsetValueType)
        {
            switch (icon)
            {
                case FAIconSource source:
                    return source;
                case string s:
                    return new FAFontIconSource { Glyph = s, FontFamily = App.SystemIconFont };
            }
        }

        icon = Enum.TryParse<FASymbol>(key, out var result)
            ? new FASymbolIconSource { Symbol = result }
            : new FASymbolIconSource { Symbol = FASymbol.Add };

        return (FAIconSource)icon;
    }
}
