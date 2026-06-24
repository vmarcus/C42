namespace C42.Toolbar;

internal sealed class ToolbarLayer(ToolbarContext context, long sequence)
{
    public ToolbarContext Context { get; } = context;

    public long Sequence { get; } = sequence;
}
