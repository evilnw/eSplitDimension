using Avalonia.Media;

namespace eSplitDimension.ViewModels.Appearance;

class AppearanceViewModel : ViewModelBase
{
    private IBrush? _primaryBrush;
    private IBrush? _seconderyBrush;
    private IBrush? _borderBrush;
    private IBrush? _detailBrush;

    private static AppearanceViewModel? _viewModel;

    private AppearanceViewModel() { }

    public static AppearanceViewModel Instance
        => _viewModel ??= new AppearanceViewModel();

    public IBrush? PrimaryBrush
    {
        get => _primaryBrush;
        private set { _primaryBrush = value; OnPropertyChanged(nameof(PrimaryBrush)); }
    }

    public IBrush? SeconderyBrush
    {
        get => _seconderyBrush;
        private set { _seconderyBrush = value; OnPropertyChanged(nameof(SeconderyBrush)); }
    }

    public IBrush? BorderBrush
    {
        get => _borderBrush;
        private set { _borderBrush = value; OnPropertyChanged(nameof(BorderBrush)); }
    }

    public IBrush? DetailBrush
    {
        get => _detailBrush;
        private set { _detailBrush = value; OnPropertyChanged(nameof(DetailBrush)); }
    }

    public void SetAppearance(Resources.Themes.Appearance appearance)
    {
        PrimaryBrush = appearance.PrimaryBrush;
        SeconderyBrush = appearance.SeconderyBrush;
        BorderBrush = appearance.BorderBrush;
        DetailBrush = appearance.DetailBrush;
    }
}