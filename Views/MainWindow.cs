using Avalonia;
using Avalonia.Controls;
using Avalonia.Data;
using Avalonia.Data.Converters;
using Avalonia.Media;
using eFlowAutomation.UI.Views.Common.Buttons;
using eSplitDimension.Resources.Icons;
using eSplitDimension.Utilities.Extensions;
using eSplitDimension.ViewModels;
using eSplitDimension.ViewModels.Appearance;
using eSplitDimension.Views.Common.Controls;

namespace eSplitDimension.Views.MainWindow;

public partial class MainWindow : Window
{
    private readonly MainWindowViewModel _viewModel;

    public MainWindow()
    {
        Title = "eSplit Dimension";
        WindowStartupLocation = WindowStartupLocation.CenterScreen;

        _viewModel = new MainWindowViewModel();
        DataContext = _viewModel;

        MinWidth = 450;
        MinHeight = 350;
        Width = 750;
        Height = 450;

        Content = CreateContent();

        Bind(
            Window.BackgroundProperty,
            new Binding(nameof(AppearanceViewModel.SeconderyBrush))
            {
                Source = AppearanceViewModel.Instance
            });
    }

    private Control CreateContent()
    {
        var headerPart = CreateFilePickerHeaderPart();
        var filePicker = CreateFilePickerPart();
        var targetDirectoryHeaderPart = CreateTargetDirectoryHeaderPart();
        var targetDirectoryPicker = CreateTargetDirectoryPicker();
        var topLine = new StyledBorder() { BorderThickness = new Thickness(0, 0, 0, 1) };
        var information = new ScrollViewer() { Content = CreateInformationPanel() };
        var bottomLine = new StyledBorder() { BorderThickness = new Thickness(0, 0, 0, 1) };
        var buttonsPanel = new StackPanel()
        {
            VerticalAlignment = Avalonia.Layout.VerticalAlignment.Bottom,
            Orientation = Avalonia.Layout.Orientation.Horizontal,
            Margin = new Thickness(10, 5),
            Children = { CreateStartButton(), CreateCancelButton() }
        };

        DockPanel.SetDock(headerPart, Dock.Top);
        DockPanel.SetDock(filePicker, Dock.Top);
        DockPanel.SetDock(targetDirectoryHeaderPart, Dock.Top);
        DockPanel.SetDock(targetDirectoryPicker, Dock.Top);
        DockPanel.SetDock(topLine, Dock.Top);
        DockPanel.SetDock(information, Dock.Top);

        DockPanel.SetDock(buttonsPanel, Dock.Bottom);
        DockPanel.SetDock(bottomLine, Dock.Bottom);

        return new DockPanel()
        {
            Children =
            {
                headerPart,
                filePicker,
                targetDirectoryHeaderPart,
                targetDirectoryPicker,
                topLine,
                information,
                buttonsPanel,
                bottomLine
            }
        };
    }

    private Control CreateFilePickerHeaderPart()
        => new TextBlock()
        {
            Text = "Выберите файл",
            Margin = new Thickness(10, 5),
            FontSize = 16,
            FontWeight = FontWeight.Bold,
        };

    private TextBlock CreateTargetDirectoryHeaderPart()
        => new TextBlock()
        {
            Text = "Сохранить в папку",
            Margin = new Thickness(10, 5),
            FontSize = 16,
            FontWeight = FontWeight.Bold,
        };

    private Control CreateTargetDirectoryPicker()
    {
        var targetDirectoryTextBlock = new TextBlock()
        {
            VerticalAlignment = Avalonia.Layout.VerticalAlignment.Center,
            Margin = new Thickness(5, 0)
        };

        targetDirectoryTextBlock.Bind(
            TextBlock.TextProperty,
            new Binding(nameof(MainWindowViewModel.TargetDirectory)));

        var targetDirectory = new StyledBorder()
        {
            Child = targetDirectoryTextBlock,
            BorderThickness = new Thickness(1)
        };

        var targetDirectoryPickerButton = new IconOnlyButton(GeometryIcons.FolderSelect)
        {
            Margin = new Thickness(5, 0, 0, 0),
            Command = _viewModel.SelectTargetDirectoryCommand,
            CommandParameter = this
        };

        var grid = new Grid()
        {
            ColumnDefinitions = new ColumnDefinitions("*, Auto"),
            RowDefinitions = new RowDefinitions("Auto"),
            Margin = new Thickness(10, 5)
        };
        grid.AddChild(targetDirectory, 0, 0);
        grid.AddChild(targetDirectoryPickerButton, 1, 0);

        return grid;
    }

    private Control CreateFilePickerPart()
    {
        var filePathTextBlock = new TextBlock()
        {
            VerticalAlignment = Avalonia.Layout.VerticalAlignment.Center,
            Margin = new Thickness(5, 0)
        };

        filePathTextBlock.Bind(
            TextBlock.TextProperty,
            new Binding(nameof(MainWindowViewModel.FilePath), BindingMode.OneWay));

        var textBlockBorder = new StyledBorder()
        {
            Child = filePathTextBlock,
            BorderThickness = new Thickness(1)
        };

        var filePickerButton = new IconOnlyButton(GeometryIcons.FileSelect)
        {
            Margin = new Thickness(5, 0, 0, 0),
            Command = _viewModel.SelectFileCommand,
            CommandParameter = this
        };

        var grid = new Grid()
        {
            ColumnDefinitions = new ColumnDefinitions("*, Auto"),
            RowDefinitions = new RowDefinitions("Auto"),
            Margin = new Thickness(10, 5)
        };
        grid.AddChild(textBlockBorder, 0, 0);
        grid.AddChild(filePickerButton, 1, 0);

        return grid;
    }

    private Control CreateInformationPanel()
    {
        var listBox = new ListBox()
        {
            ItemsSource = _viewModel.Messages
        };

        return listBox;
    }

    private Button CreateStartButton()
    {
        var acceptButton = new IconOnlyButton(GeometryIcons.Play)
        {
            Command = _viewModel.StartSplitCommand,
            CommandParameter = this,
            Margin = new Thickness(0, 0, 5, 0)
        };

        acceptButton.Bind(
            Button.IsEnabledProperty,
            new Binding(nameof(MainWindowViewModel.IsInProgress), BindingMode.OneWay)
            {
                Converter = BoolConverters.Not
            });

        return acceptButton;
    }

    private Button CreateCancelButton()
    {
        var cancelButton = new IconOnlyButton(GeometryIcons.Stop)
        {
            Command = _viewModel.CancelSplitCommand,
            CommandParameter = this,
            Margin = new Thickness(5, 0, 0, 0)
        };

        cancelButton.Bind(
            Button.IsEnabledProperty,
            new Binding(nameof(MainWindowViewModel.IsInProgress), BindingMode.OneWay));

        return cancelButton;
    }

}