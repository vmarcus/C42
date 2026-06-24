using FluentAvalonia.UI.Navigation;

namespace C42.Navigation;

public interface INavigationAware
{
    void OnNavigatingTo(FANavigatingCancelEventArgs args) {}
    void OnNavigatedFrom(FANavigationEventArgs args) {}
}
