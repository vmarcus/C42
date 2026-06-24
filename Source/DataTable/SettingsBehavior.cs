using System.Linq;
using Avalonia;
using Avalonia.Controls;

namespace C42.DataTable;

public class SettingsBehavior : AvaloniaObject
{
    public static readonly AttachedProperty<ColumnDefinitions> ColumnDefinitionsProperty =
        AvaloniaProperty.RegisterAttached<SettingsBehavior, ColumnDefinitions>("ColumnDefinitions", typeof(SettingsBehavior));

    public static void SetColumnDefinitions(AvaloniaObject element, ColumnDefinitions value) =>
        element.SetValue(ColumnDefinitionsProperty, value);
    public static ColumnDefinitions GetColumnDefinitions(AvaloniaObject element) =>
        element.GetValue(ColumnDefinitionsProperty);

    static SettingsBehavior()
    {
        ColumnDefinitionsProperty.Changed.AddClassHandler<Grid, ColumnDefinitions>((grid, e) =>
        {
            grid.ColumnDefinitions.Clear();

            if (e.NewValue.GetValueOrDefault() is { } columns)
                grid.ColumnDefinitions.AddRange(columns.Select(o => new ColumnDefinition()
                {
                    Width = o.Width,
                    SharedSizeGroup = o.SharedSizeGroup,
                }));
        });
    }
}
