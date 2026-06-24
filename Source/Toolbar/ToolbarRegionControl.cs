using Avalonia.Controls;
using System;
using Avalonia.Controls.Templates;
using Avalonia.Layout;

namespace C42.Toolbar;

public class ToolbarRegionControl : ItemsControl
{
    protected override Type StyleKeyOverride => typeof(ItemsControl);

    public ToolbarRegionControl()
    {
        ItemsPanel = new FuncTemplate<Panel>(() => new StackPanel
        {
            Orientation = Orientation.Horizontal,
            Spacing = 6
        })!;
    }
}
