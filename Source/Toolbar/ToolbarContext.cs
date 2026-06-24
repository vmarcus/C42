using System.Collections.Generic;
using System.Linq;

namespace C42.Toolbar;

public sealed class ToolbarContext(IEnumerable<ToolbarItem> items, object? searchContent = null)
{
    public IReadOnlyList<ToolbarItem> Items { get; } = items.ToList();
    public object? SearchContent { get; } = searchContent;
}
