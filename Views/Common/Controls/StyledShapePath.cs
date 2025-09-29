using Avalonia.Data;
using Avalonia.Media;
using eSplitDimension.ViewModels.Appearance;

namespace eSplitDimension.Views.Common.Controls;

class StyledShapePath : Avalonia.Controls.Shapes.Path
{
    public StyledShapePath(Geometry icon)
    {
        Data = icon;

        Bind(
            FillProperty,
            new Binding(nameof(AppearanceViewModel.DetailBrush), BindingMode.OneWay)
            {
                Source = AppearanceViewModel.Instance
            });
    }
}