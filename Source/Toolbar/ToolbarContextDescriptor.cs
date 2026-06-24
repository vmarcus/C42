using System.Collections.Generic;

namespace C42.Toolbar;

internal sealed class ToolbarContextDescriptor(IReadOnlyList<ToolbarItemDescriptor> items)
{
    public IReadOnlyList<ToolbarItemDescriptor> Items { get; } = items;
}
