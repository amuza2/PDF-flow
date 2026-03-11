using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Avalonia.Platform.Storage;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PdfToolbox.Services;

namespace PdfToolbox.ViewModels;

public enum BatchOperation
{
    Compress,
    Rotate90,
    Rotate180,
    Rotate270,
    AddWatermark,
    ConvertToImages
}

public partial class BatchFileItem : ObservableObject
{
    [ObservableProperty]
    private string _fileName = string.Empty;

    [ObservableProperty]
    private string _filePath = string.Empty;

    [ObservableProperty]
    private long _fileSize;

    [ObservableProperty]
    private int _pageCount;

    [ObservableProperty]
    private string _status = "Pending";

    [ObservableProperty]
    private bool _isProcessing;

    [ObservableProperty]
    private bool _isCompleted;

    [ObservableProperty]
    private bool _hasError;

    public string FileSizeFormatted => FormatFileSize(FileSize);

    private static string FormatFileSize(long bytes)
    {
        string[] sizes = { "B", "KB", "MB", "GB" };
        double len = bytes;
        int order = 0;
        while (len >= 1024 && order < sizes.Length - 1)
        {
            order++;
            len /= 1024;
        }
        return $"{len:0.##} {sizes[order]}";
    }
}

public partial class BatchProcessingViewModel : ObservableObject
{
    private readonly IPdfService _pdfService;
    private IStorageProvider? _storageProvider;

    [ObservableProperty]
    private ObservableCollection<BatchFileItem> _files = new();

    [ObservableProperty]
    private BatchOperation _selectedOperation = BatchOperation.Compress;

    [ObservableProperty]
    private string _outputFolder = string.Empty;

    [ObservableProperty]
    private bool _isProcessing;

    [ObservableProperty]
    private int _totalFiles;

    [ObservableProperty]
    private int _processedFiles;

    [ObservableProperty]
    private int _successCount;

    [ObservableProperty]
    private int _errorCount;

    [ObservableProperty]
    private string _statusMessage = "Ready";

    // Compression settings
    [ObservableProperty]
    private string _compressionQuality = "Medium";

    // Watermark settings
    [ObservableProperty]
    private string _watermarkText = string.Empty;

    [ObservableProperty]
    private double _watermarkOpacity = 0.3;

    // Image conversion settings
    [ObservableProperty]
    private string _imageFormat = "PNG";

    [ObservableProperty]
    private int _imageDpi = 150;

    public IAsyncRelayCommand AddFilesCommand { get; }
    public IRelayCommand<BatchFileItem> RemoveFileCommand { get; }
    public IRelayCommand ClearFilesCommand { get; }
    public IAsyncRelayCommand SelectOutputFolderCommand { get; }
    public IAsyncRelayCommand StartProcessingCommand { get; }
    public IRelayCommand CancelCommand { get; }

    public List<string> Operations { get; } = new()
    {
        "Compress",
        "Rotate 90° CW",
        "Rotate 180°",
        "Rotate 270° CW",
        "Add Watermark",
        "Convert to Images"
    };

    public List<string> CompressionQualities { get; } = new() { "Low", "Medium", "High", "Maximum" };
    public List<string> ImageFormats { get; } = new() { "PNG", "JPEG" };

    public BatchProcessingViewModel(IPdfService pdfService)
    {
        _pdfService = pdfService;

        AddFilesCommand = new AsyncRelayCommand(AddFilesAsync);
        RemoveFileCommand = new RelayCommand<BatchFileItem>(RemoveFile);
        ClearFilesCommand = new RelayCommand(ClearFiles);
        SelectOutputFolderCommand = new AsyncRelayCommand(SelectOutputFolderAsync);
        StartProcessingCommand = new AsyncRelayCommand(StartProcessingAsync, CanStartProcessing);
        CancelCommand = new RelayCommand(Cancel);
    }

    public void SetStorageProvider(IStorageProvider storageProvider)
    {
        _storageProvider = storageProvider;
    }

    private async Task AddFilesAsync()
    {
        if (_storageProvider == null) return;

        try
        {
            var files = await _storageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
            {
                Title = "Select PDF Files for Batch Processing",
                AllowMultiple = true,
                FileTypeFilter = new[] { new FilePickerFileType("PDF Files") { Patterns = new[] { "*.pdf" } } }
            });

            foreach (var file in files)
            {
                var filePath = file.Path.LocalPath;
                if (!Files.Any(f => f.FilePath == filePath))
                {
                    var document = await _pdfService.OpenDocumentAsync(filePath);
                    if (document != null)
                    {
                        Files.Add(new BatchFileItem
                        {
                            FileName = document.FileName,
                            FilePath = document.FilePath,
                            FileSize = document.FileSize,
                            PageCount = document.PageCount
                        });
                    }
                }
            }

            TotalFiles = Files.Count;
            StartProcessingCommand.NotifyCanExecuteChanged();
        }
        catch (Exception ex)
        {
            StatusMessage = $"Error adding files: {ex.Message}";
        }
    }

    private void RemoveFile(BatchFileItem? file)
    {
        if (file != null)
        {
            Files.Remove(file);
            TotalFiles = Files.Count;
            StartProcessingCommand.NotifyCanExecuteChanged();
        }
    }

    private void ClearFiles()
    {
        Files.Clear();
        TotalFiles = 0;
        ProcessedFiles = 0;
        SuccessCount = 0;
        ErrorCount = 0;
        StartProcessingCommand.NotifyCanExecuteChanged();
    }

    private async Task SelectOutputFolderAsync()
    {
        if (_storageProvider == null) return;

        try
        {
            var folders = await _storageProvider.OpenFolderPickerAsync(new FolderPickerOpenOptions
            {
                Title = "Select Output Folder",
                AllowMultiple = false
            });

            if (folders.Count > 0)
            {
                OutputFolder = folders[0].Path.LocalPath;
                StartProcessingCommand.NotifyCanExecuteChanged();
            }
        }
        catch (Exception ex)
        {
            StatusMessage = $"Error selecting folder: {ex.Message}";
        }
    }

    private bool CanStartProcessing()
    {
        return Files.Count > 0 && !string.IsNullOrEmpty(OutputFolder) && !IsProcessing;
    }

    private async Task StartProcessingAsync()
    {
        IsProcessing = true;
        ProcessedFiles = 0;
        SuccessCount = 0;
        ErrorCount = 0;

        try
        {
            foreach (var file in Files)
            {
                file.IsProcessing = true;
                file.Status = "Processing...";

                try
                {
                    await ProcessFileAsync(file);
                    file.IsCompleted = true;
                    file.HasError = false;
                    file.Status = "Completed";
                    SuccessCount++;
                }
                catch (Exception ex)
                {
                    file.HasError = true;
                    file.Status = $"Error: {ex.Message}";
                    ErrorCount++;
                }
                finally
                {
                    file.IsProcessing = false;
                    ProcessedFiles++;
                }
            }

            StatusMessage = $"Completed: {SuccessCount} successful, {ErrorCount} errors";
        }
        finally
        {
            IsProcessing = false;
            StartProcessingCommand.NotifyCanExecuteChanged();
        }
    }

    private async Task ProcessFileAsync(BatchFileItem file)
    {
        var outputFileName = Path.GetFileNameWithoutExtension(file.FileName);
        var outputPath = string.Empty;

        switch (SelectedOperation)
        {
            case BatchOperation.Compress:
                outputPath = Path.Combine(OutputFolder, $"{outputFileName}_compressed.pdf");
                var preset = CompressionQuality switch
                {
                    "Low" => Models.CompressionPreset.Balanced,
                    "Medium" => Models.CompressionPreset.Balanced,
                    "High" => Models.CompressionPreset.HighQuality,
                    "Maximum" => Models.CompressionPreset.Maximum,
                    _ => Models.CompressionPreset.Balanced
                };
                await _pdfService.CompressDocumentAsync(file.FilePath, outputPath, preset);
                break;

            case BatchOperation.Rotate90:
                outputPath = Path.Combine(OutputFolder, $"{outputFileName}_rotated.pdf");
                await RotateAllPagesAsync(file.FilePath, outputPath, 90);
                break;

            case BatchOperation.Rotate180:
                outputPath = Path.Combine(OutputFolder, $"{outputFileName}_rotated.pdf");
                await RotateAllPagesAsync(file.FilePath, outputPath, 180);
                break;

            case BatchOperation.Rotate270:
                outputPath = Path.Combine(OutputFolder, $"{outputFileName}_rotated.pdf");
                await RotateAllPagesAsync(file.FilePath, outputPath, 270);
                break;

            case BatchOperation.AddWatermark:
                outputPath = Path.Combine(OutputFolder, $"{outputFileName}_watermarked.pdf");
                await AddWatermarkToFileAsync(file.FilePath, outputPath);
                break;

            case BatchOperation.ConvertToImages:
                await ConvertToImagesAsync(file.FilePath, outputFileName);
                break;
        }
    }

    private async Task RotateAllPagesAsync(string inputPath, string outputPath, int degrees)
    {
        var doc = await _pdfService.OpenDocumentAsync(inputPath);
        if (doc == null) throw new Exception("Failed to open PDF");

        File.Copy(inputPath, outputPath, overwrite: true);

        for (int i = 1; i <= doc.PageCount; i++)
        {
            await _pdfService.RotatePageAsync(outputPath, i, degrees);
        }
    }

    private async Task AddWatermarkToFileAsync(string inputPath, string outputPath)
    {
        var options = new Models.WatermarkOptions
        {
            Text = WatermarkText,
            Opacity = WatermarkOpacity,
            FontSize = 48,
            Rotation = 45,
            Color = "#808080"
        };

        await _pdfService.AddWatermarkAsync(inputPath, outputPath, options);
    }

    private async Task ConvertToImagesAsync(string inputPath, string outputFileName)
    {
        var format = ImageFormat.ToLower() == "png" ? Models.ImageExportFormat.Png : Models.ImageExportFormat.Jpeg;
        await _pdfService.ExportToImagesAsync(inputPath, OutputFolder, format, ImageDpi);
    }

    private void Cancel()
    {
        // Dialog will close
    }
}
