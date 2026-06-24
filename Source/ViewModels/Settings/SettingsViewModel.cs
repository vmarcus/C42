using System.Collections.ObjectModel;
using C42.Helpers;
using C42.Options;
using FluentAvalonia.Styling;

namespace C42.ViewModels;

public partial class SettingsViewModel : ViewModelBase
{
    private readonly IWritableOptions<LocalSettings> _options;

    public SettingsViewModel(IWritableOptions<LocalSettings> options)
    {
        _options = options;
        _currentAppTheme = _options.Value.Appearance.Theme;
    }

    private string? _currentAppTheme;
    public string? CurrentAppTheme
    {
        get => _currentAppTheme ?? FluentAvaloniaTheme.LightModeString;
        set
        {
            SetProperty(ref _currentAppTheme, value);
            var newTheme = Theme.GetThemeVariant(value);
            App.Window!.RequestedThemeVariant = newTheme;
            _options.Update(opt => opt.Appearance.Theme = value);
        }
    }

    public ObservableCollection<string> AppThemes { get; set; } =
    [
        "Default",
        FluentAvaloniaTheme.LightModeString,
        FluentAvaloniaTheme.DarkModeString
    ];
}
