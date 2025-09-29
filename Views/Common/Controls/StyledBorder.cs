using Avalonia.Controls;
using Avalonia.Data;
using eSplitDimension.ViewModels.Appearance;

namespace eSplitDimension.Views.Common.Controls;

class StyledBorder : Border
{
    public StyledBorder()
    {
        CornerRadius = new Avalonia.CornerRadius(4);
        
        Bind(
            BorderBrushProperty,
            new Binding(nameof(AppearanceViewModel.BorderBrush), BindingMode.OneWay)
            {
                Source = AppearanceViewModel.Instance
            });
    }
}