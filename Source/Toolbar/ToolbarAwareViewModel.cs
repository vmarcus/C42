using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using C42.ViewModels;

namespace C42.Toolbar;

public abstract class ToolbarAwareViewModel(IToolbarHost toolbar) : ViewModelBase
{
    private readonly List<IToolbarScope> _ownedScopes = [];
    private ToolbarContext? _toolbarContext;

    public IToolbarHost Toolbar { get; } = toolbar;

    /// <summary>
    /// Creates page toolbar.
    /// Called once per ViewModel lifetime.
    /// </summary>
    protected virtual ToolbarContext BuildToolbar()
    {
        return ToolbarBuilder.Build(this);
    }

    /// <summary>
    /// Pushes temporary toolbar layer.
    /// Automatically disposed when a page is deactivated.
    /// </summary>
    protected IToolbarScope PushToolbar(ToolbarContext context)
    {
        var scope = Toolbar.Push(context);
        _ownedScopes.Add(scope);
        return scope;
    }

    /// <summary>
    /// Called after toolbar activation.
    /// </summary>
    protected virtual void OnToolbarActivated()
    {
    }

    /// <summary>
    /// Called before toolbar deactivation.
    /// </summary>
    protected virtual void OnToolbarDeactivated()
    {
    }

    protected ToolbarContext ToolbarContext
    {
        get { return _toolbarContext ??= BuildToolbar(); }
    }

    public override async Task OnViewActivated(CancellationToken viewCts = default)
    {
        await base.OnViewActivated(viewCts);

        Toolbar.SetActive(ToolbarContext);
        OnToolbarActivated();
    }

    public override void OnViewDeactivated()
    {
        base.OnViewDeactivated();

        OnToolbarDeactivated();

        foreach (var scope in _ownedScopes)
            scope.Dispose();

        _ownedScopes.Clear();

        if (Toolbar.ActiveContext == _toolbarContext)
        {
            Toolbar.SetActive(null);
        }
    }
}
