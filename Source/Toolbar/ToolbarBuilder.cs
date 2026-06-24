using System;
using System.ComponentModel;
using System.Linq;
using CommunityToolkit.Mvvm.Input;

namespace C42.Toolbar;

internal static class ToolbarBuilder
{
    public static ToolbarContext Build(object viewModel)
    {
        ArgumentNullException.ThrowIfNull(viewModel);

        var descriptor = ToolbarMetadataCache.GetOrCreate(viewModel.GetType());

        var items = descriptor.Items
                .Select(x => CreateItem(viewModel, x)).ToList();

        return new ToolbarContext(items);
    }

    private static ToolbarItem CreateItem(object viewModel, ToolbarItemDescriptor descriptor)
    {
        return descriptor.Attribute switch
        {
            ToolbarButtonAttribute button => CreateButton(viewModel, descriptor, button),
            _ => throw new NotSupportedException(
                    $"Toolbar attribute '{descriptor.Attribute.GetType().Name}' is not supported.")
        };
    }

    private static ToolbarButtonItem CreateButton(object vm, ToolbarItemDescriptor descriptor, ToolbarButtonAttribute attribute)
    {
        var item = new ToolbarButtonItem
        (
            attribute.Region,
            "",
            (IRelayCommand)descriptor.Command.Getter(vm),
            attribute.Priority,
            attribute.Icon,
            attribute.Tooltip
        );

        if (descriptor.Visible != null)
        {
            item.IsVisible = descriptor.Visible.Getter(vm);
        }

        if (descriptor.Enabled != null)
        {
            item.IsEnabled = descriptor.Enabled.Getter(vm);
        }

        AttachBindings(vm, item, descriptor);

        return item;
    }

    private static void AttachBindings(object vm, ToolbarButtonItem item, ToolbarItemDescriptor descriptor)
    {
        if (vm is not INotifyPropertyChanged npc)
            return;

        npc.PropertyChanged += (_, e) =>
        {
            if (descriptor.Visible != null && e.PropertyName == descriptor.Visible.PropertyName)
            {
                item.IsVisible = descriptor.Visible.Getter(vm);
            }

            if (descriptor.Enabled != null && e.PropertyName == descriptor.Enabled.PropertyName)
            {
                item.IsEnabled = descriptor.Enabled.Getter(vm);
            }
        };
    }
}
