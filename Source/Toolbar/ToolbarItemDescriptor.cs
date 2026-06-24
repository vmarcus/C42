using System.Windows.Input;
using C42.Toolbar;

internal sealed class ToolbarItemDescriptor
{
    public ToolbarItemAttribute Attribute { get; }
    public PropertyAccessor<ICommand> Command { get; }
    public PropertyAccessor<bool>? Visible { get; }
    public PropertyAccessor<bool>? Enabled { get; }

    public ToolbarItemDescriptor(
        ToolbarItemAttribute attribute,
        PropertyAccessor<ICommand> command,
        PropertyAccessor<bool>? visible,
        PropertyAccessor<bool>? enabled)
    {
        Attribute = attribute;
        Command = command;
        Visible = visible;
        Enabled = enabled;
    }
}
