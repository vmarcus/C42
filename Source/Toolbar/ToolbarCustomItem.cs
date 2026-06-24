namespace C42.Toolbar;

public sealed class ToolbarCustomItem : ToolbarItem
{
    public object ViewModel { get; }

    public ToolbarCustomItem(ToolbarRegion region, object viewModel, int priority = 0)
        : base(region, priority)
    {
        ViewModel = viewModel;
    }
}
