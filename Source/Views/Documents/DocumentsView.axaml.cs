using C42.Navigation;
using C42.ViewModels;
using FluentAvalonia.UI.Navigation;

namespace C42.Views;

[NavigationItem(
    "Производство",
    "Акты",
    "Список актов. Связанные документы. Данные о местах.",
    "Document",
    NavMenuRegion.Main,
    1)]
public partial class DocumentsView : ViewBase<DocumentsViewModel>, INavigationAware
{
    public DocumentsView()
    {
        InitializeComponent();
    }

    public void OnNavigatingTo(FANavigatingCancelEventArgs args)
    {
    }

    public void OnNavigatedFrom(FANavigationEventArgs args)
    {
    }
}
