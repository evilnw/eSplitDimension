using Avalonia.Controls;
using Avalonia.Media;
using eSplitDimension.Resources.Icons;
using eSplitDimension.Views.Common.Controls;

namespace eSplitDimension.Views.Common.Buttons;

class DismissButton : Button
{
    public DismissButton()
    {
        Background = Brushes.Transparent;
        
        Content = new StyledShapePath(GeometryIcons.Dismiss)
        {
            RenderTransform = new ScaleTransform(0.5, 0.5),
            HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Center,
            VerticalAlignment = Avalonia.Layout.VerticalAlignment.Center
        };

        
    }
}