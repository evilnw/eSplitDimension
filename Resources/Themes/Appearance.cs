using Avalonia.Media;

namespace eSplitDimension.Resources.Themes;

class Appearance
{
    public required string Name { get; set; }
    public required IBrush PrimaryBrush { get; set; }
    public required IBrush SeconderyBrush { get; set; }
    public required IBrush BorderBrush { get; set; }
    public required IBrush DetailBrush { get; set; }
} 
