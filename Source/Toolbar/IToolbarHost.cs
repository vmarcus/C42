namespace C42.Toolbar;

public interface IToolbarHost
{
    ToolbarContext? ActiveContext { get; }
    object? SearchContent { get; }
    IToolbarRegion Navigation { get; }
    IToolbarRegion Main { get; }
    IToolbarRegion Contextual { get; }
    IToolbarRegion Status { get; }

    void SetShared(ToolbarContext context);
    void ClearShared();
    void SetActive(ToolbarContext? context);
    IToolbarScope Push(ToolbarContext context);
    void Invalidate();
}
