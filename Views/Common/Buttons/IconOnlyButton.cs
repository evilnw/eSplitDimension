using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Data;
using Avalonia.Media;
using eSplitDimension.ViewModels.Appearance;
using eSplitDimension.Views.Common.Controls;

namespace eFlowAutomation.UI.Views.Common.Buttons;

class IconOnlyButton : Button
{
    public IconOnlyButton(Geometry icon)
    {
        Background = Brushes.Transparent;
        BorderThickness = new Thickness(1);
        MinWidth = 70;
        Content = new StyledShapePath(icon)
        {
            Height = 24,
            HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Center,
            VerticalAlignment = Avalonia.Layout.VerticalAlignment.Center
        };

        Bind(
            Button.BorderBrushProperty,
            new Binding(nameof(AppearanceViewModel.BorderBrush), BindingMode.OneWay)
            {
                Source = AppearanceViewModel.Instance
            });
    }

    protected override Type StyleKeyOverride => typeof(Button);
}