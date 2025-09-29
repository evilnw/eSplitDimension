using System.Collections.ObjectModel;
using System.Windows.Input;
using Avalonia.Controls;
using Avalonia.Platform.Storage;
using eSplitDimension.Commands;
using eSplitDimension.Services.VisioService;
using eSplitDimension.Utilities;

namespace eSplitDimension.ViewModels;

class MainWindowViewModel : ViewModelBase
{
    private string? _filePath;
    private string? _targetDirectory;
    private bool _isInProgress;
    private CancellationTokenSource? _cancellationTokenSource;

    public ICommand<Window> SelectFileCommand { get; }
    public ICommand<Window> SelectTargetDirectoryCommand { get; }
    public ICommand StartSplitCommand { get; }
    public ICommand CancelSplitCommand { get; }

    public ObservableCollection<string> Messages { get; }

    public string? FilePath
    {
        get => _filePath;
        set
        {
            _filePath = value;
            OnPropertyChanged(nameof(FilePath));
        }
    }

    public string? TargetDirectory
    {
        get => _targetDirectory;
        set
        {
            _targetDirectory = value;
            OnPropertyChanged(nameof(TargetDirectory));
        }
    }

    public bool IsInProgress
    {
        get => _isInProgress;
        set { _isInProgress = value; OnPropertyChanged(nameof(IsInProgress)); }
    }

    public MainWindowViewModel()
    {
        IsInProgress = false;
        Messages = new ObservableCollection<string>();
        SelectFileCommand = new Command<Window>(async (window) => await SelectFileAsync(window));
        SelectTargetDirectoryCommand = new Command<Window>(async (window) => await SelectTargetDirectoryAsync(window));
        StartSplitCommand = new Command(async () => await StartSplitFileAsync());
        CancelSplitCommand = new Command(CancelSplitFile);
    }

    private async Task SelectFileAsync(Window window)
    {
        var filePickerOptions = new FilePickerOpenOptions()
        {
            AllowMultiple = false,
            FileTypeFilter = new[]
            {
                new FilePickerFileType("VisioFileTypes")
                {
                    Patterns = new[] { "*.vsdx" }
                }
            }
        };

        var files = await window.StorageProvider.OpenFilePickerAsync(filePickerOptions);
        FilePath = files.FirstOrDefault()?.Path.LocalPath;

        if (String.IsNullOrEmpty(TargetDirectory))
            TargetDirectory = Path.GetDirectoryName(FilePath);
    }

    private async Task SelectTargetDirectoryAsync(Window window)
    {
        var storageProvider = TopLevel.GetTopLevel(window)!.StorageProvider;
        var folders = await storageProvider.OpenFolderPickerAsync(new FolderPickerOpenOptions());

        if (!folders.Any())
            return;

        TargetDirectory = folders[0].TryGetLocalPath();
    }

    private async Task StartSplitFileAsync()
    {
        if (_isInProgress || String.IsNullOrEmpty(_filePath) || String.IsNullOrEmpty(_targetDirectory))
            return;

        Messages.Clear();
        Messages.Add($"Началось разделение файла {_filePath}");

        _isInProgress = true;
        _cancellationTokenSource?.Cancel();
        _cancellationTokenSource = new CancellationTokenSource();
        var cancellationToken = _cancellationTokenSource.Token;

        var pagesExtractorService = new PagesExtractorService();
        using var fileStream = new FileStream(_filePath!, FileMode.Open);

        var pages = await pagesExtractorService.ExtractPagesAsync(fileStream, _cancellationTokenSource.Token);

        foreach (var page in pages)
        {
            var safeFileName = FileNameHelper.GetSafeFileName(page.PageName);
            var fileFullPath = Path.Combine(_targetDirectory!, $"{safeFileName}.vsdx");

            if (File.Exists(fileFullPath))
            {
                var fileIndex = Enumerable.Range(1, 100000)
                    .FirstOrDefault(i => !File.Exists(Path.Combine(_targetDirectory!, $"{safeFileName}({i}).vsdx")));
                fileFullPath = Path.Combine(_targetDirectory!, $"{safeFileName}({fileIndex}).vsdx");
            }

            await File.WriteAllBytesAsync(fileFullPath, page.Content, _cancellationTokenSource.Token);
        }

        Messages.Add($"Готово");

        _isInProgress = false;
    }

    private void CancelSplitFile()
    {
        _cancellationTokenSource?.Cancel();
        IsInProgress = false;
    }
}