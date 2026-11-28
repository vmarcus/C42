using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Threading;
using System.Threading.Tasks;
using Avalonia.Media;
using C42.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace C42.ViewModels;

public partial class ColorsViewModel : ViewModelBase
{
    private readonly IApplicationThemeService _applicationThemeService;

    public ColorsViewModel(
        IApplicationThemeService applicationThemeService,
        IPredefinedColorsProvider predefinedColorsProvider,
        IPreviewDataProvider previewDataProvider)
    {
        _applicationThemeService = applicationThemeService;

        PredefinedColors = predefinedColorsProvider.GetColors();
        PreviewRows = previewDataProvider.GetCollection<PreviewPerson>(PreviewDataSet.AccentColorTable);
    }

    public override Task OnViewActivated(CancellationToken token = default)
    {
        CustomAccentColor = _applicationThemeService.GetSystemAccentColor();
        ListBoxColor = CustomAccentColor;

        OnPropertyChanged(nameof(CustomAccentColor));
        OnPropertyChanged(nameof(ListBoxColor));

        return Task.CompletedTask;
    }

    [RelayCommand]
    private void SaveAccentColor()
    {
        _applicationThemeService.SaveAccentColor(CustomAccentColor);
    }

    [RelayCommand]
    private void ResetAccentColor()
    {
        var color = _applicationThemeService.ResetAccentColor();

        CustomAccentColor = color;
        ListBoxColor = color;

        OnPropertyChanged(nameof(CustomAccentColor));
        OnPropertyChanged(nameof(ListBoxColor));
    }

    public IReadOnlyList<Color> PredefinedColors { get; }

    [ObservableProperty] private Color? _listBoxColor;
    partial void OnListBoxColorChanged(Color? value)
    {
        if (!value.HasValue) return;
        CustomAccentColor = value;
        _applicationThemeService.ApplyAccentColor(value.Value);
    }

    [ObservableProperty] private Color? _customAccentColor = Colors.SlateBlue;
    partial void OnCustomAccentColorChanged(Color? value)
    {
        ListBoxColor = value;
        _applicationThemeService.ApplyAccentColor(value);
    }

    [ObservableProperty] private bool _isAccentColorSelected = true;
    [ObservableProperty] private bool _isTableColorLevel1Selected;
    [ObservableProperty] private bool _isTableColorLevel2Selected;
    [ObservableProperty] private bool _isTableColorLevel3Selected;

    // sample data for DataGrid
    public ObservableCollection<PreviewPerson> PreviewRows { get; }
}
