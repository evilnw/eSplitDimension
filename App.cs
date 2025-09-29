using System;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Themes.Fluent;
using eSplitDimension.Resources.Themes;
using eSplitDimension.ViewModels.Appearance;
using eSplitDimension.Views.MainWindow;

namespace eSplitDimension;

public partial class App : Application
{
    public override void Initialize()
    {
        RequestedThemeVariant = Avalonia.Styling.ThemeVariant.Light;
        Application.Current!.Styles.Add(new FluentTheme());

        var appearanceManager = new AppearanceManager();
        AppearanceViewModel.Instance.SetAppearance(appearanceManager.GetDefaultLightApperance());
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            desktop.MainWindow = new MainWindow();
        }

        base.OnFrameworkInitializationCompleted();
    }
}