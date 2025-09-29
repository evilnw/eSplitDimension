using Avalonia.Media;

namespace eSplitDimension.Resources.Themes;

class AppearanceManager
{ 
    public Appearance GetDefaultLightApperance()
        => new Appearance()
        {
            Name = "Default",
            PrimaryBrush = new SolidColorBrush(Color.Parse("#ffffff")),
            SeconderyBrush = new SolidColorBrush(Color.Parse("#f8f8f8")),
            BorderBrush = new SolidColorBrush(Color.Parse("#e5e5e5")),
            DetailBrush = new SolidColorBrush(Color.Parse("#005CA3"))
        };

    public Appearance GetDefaultDarkApperance()
        => new Appearance()
        {
            Name = "Dark",
            PrimaryBrush = new SolidColorBrush(Color.Parse("#1f1f1f")),
            SeconderyBrush = new SolidColorBrush(Color.Parse("#181818")),
            BorderBrush = new SolidColorBrush(Color.Parse("#2b2b2b")),
            DetailBrush = new SolidColorBrush(Color.Parse("#0078D4"))
        };
}