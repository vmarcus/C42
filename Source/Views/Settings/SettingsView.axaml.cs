using C42.Navigation;
using C42.ViewModels;

namespace C42.Views;

[NavigationItem(
    "(none)",
    "Настройки",
    "Внешний вид. Настройки приложения.",
    "Settings",
    NavMenuRegion.Footer,
    100)]
public partial class SettingsView : ViewBase<SettingsViewModel>, INavigationAware
{
    public SettingsView()
    {
        InitializeComponent();
    }
}
