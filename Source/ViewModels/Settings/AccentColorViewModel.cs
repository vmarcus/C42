using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Threading;
using System.Threading.Tasks;
using Avalonia.Media;
using C42.Services;
using CommunityToolkit.Mvvm.Input;

namespace C42.ViewModels;

public partial class AccentColorViewModel : ViewModelBase
{
    private readonly IAccentColorService _accentColorService;

    public AccentColorViewModel(
        IAccentColorService accentColorService,
        IPredefinedAccentColorsProvider predefinedAccentColorsProvider,
        IPreviewDataProvider previewDataProvider)
    {
        _accentColorService = accentColorService;

        PredefinedColors = predefinedAccentColorsProvider.GetColors();
        PreviewRows = previewDataProvider.GetCollection<PreviewPerson>(PreviewDataSet.AccentColorTable);
    }

    public override Task OnViewActivated(CancellationToken token = default)
    {
        var color = _accentColorService.GetSystemAccentColor();

        _customAccentColor = color;
        _listBoxColor = _customAccentColor;

        OnPropertyChanged(nameof(CustomAccentColor));
        OnPropertyChanged(nameof(ListBoxColor));

        return Task.CompletedTask;
    }

    [RelayCommand]
    private void SaveAccentColor()
    {
        _accentColorService.SaveAccentColor(_customAccentColor);
    }

    [RelayCommand]
    private void ResetAccentColor()
    {
        var color = _accentColorService.ResetAccentColor();

        _customAccentColor = color;
        _listBoxColor = color;

        OnPropertyChanged(nameof(CustomAccentColor));
        OnPropertyChanged(nameof(ListBoxColor));
    }

    public IReadOnlyList<Color> PredefinedColors { get; }

    private Color? _listBoxColor;
    public Color? ListBoxColor
    {
        get => _listBoxColor;
        set
        {
            SetProperty(ref _listBoxColor, (Color)value!);
            _customAccentColor = value.Value;
            OnPropertyChanged(nameof(CustomAccentColor));
            _accentColorService.ApplyAccentColor(value.Value);
        }
    }

    private Color _customAccentColor = Colors.SlateBlue;
    public Color CustomAccentColor
    {
        get => _customAccentColor;
        set
        {
            if (!SetProperty(ref _customAccentColor, value)) return;
            _listBoxColor = value;
            OnPropertyChanged(nameof(ListBoxColor));
            _accentColorService.ApplyAccentColor(value);
        }
    }

    // sample data for DataGrid
    public ObservableCollection<PreviewPerson> PreviewRows { get; }
}
