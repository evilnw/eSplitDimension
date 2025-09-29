using Avalonia.Controls;

namespace eSplitDimension.Utilities.Extensions;

public static class GridExtension
{
    public static void AddChild(this Grid grid, 
        Control element, 
        int column, 
        int row,
        int columnSpan = 0,
        int rowSpan = 0)
    {
        Grid.SetColumn(element, column);
        Grid.SetRow(element, row);

        if (columnSpan > 0)
        {
            Grid.SetColumnSpan(element, columnSpan);
        }

        if (rowSpan > 0)
        {
            Grid.SetRowSpan(element, rowSpan);
        }

        grid.Children.Add(element);
    }


}