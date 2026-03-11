using System;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Input;
using Avalonia.Platform.Storage;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PdfToolbox.Models;
using PdfToolbox.Services;

namespace PdfToolbox.ViewModels;

public partial class CompressViewModel : ViewModelBase
{
    private readonly IPdfService _pdfService;
    private IStorageProvider? _storageProvider;

    [ObservableProperty]
    private string _filePath = string.Empty;

    [ObservableProperty]
    private string _fileName = string.Empty;

    [ObservableProperty]
    private long _originalSize;

    [ObservableProperty]
    private long _compressedSize;

    [ObservableProperty]
    private CompressionPreset _selectedPreset = CompressionPreset.Balanced;

    [ObservableProperty]
    private string _statusMessage = "Select a compression preset";

    [ObservableProperty]
    private bool _isCompressing;

    public string OriginalSizeFormatted => FormatFileSize(OriginalSize);
    public string CompressedSizeFormatted => CompressedSize > 0 ? FormatFileSize(CompressedSize) : "—";
    public string CompressionRatio => CompressedSize > 0 && OriginalSize > 0
        ? $"{(1.0 - (double)CompressedSize / OriginalSize) * 100:F0}% smaller"
        : "—";

    public string EstimatedSize => SelectedPreset switch
    {
        CompressionPreset.HighQuality => FormatFileSize((long)(OriginalSize * 0.8)),
        CompressionPreset.Balanced => FormatFileSize((long)(OriginalSize * 0.5)),
        CompressionPreset.Maximum => FormatFileSize((long)(OriginalSize * 0.3)),
        _ => "Varies"
    };

    public static CompressionPreset HighQualityPreset => CompressionPreset.HighQuality;
    public static CompressionPreset BalancedPreset => CompressionPreset.Balanced;
    public static CompressionPreset MaximumPreset => CompressionPreset.Maximum;

    public ICommand CompressCommand { get; }

    public event EventHandler<string>? CompressCompleted;

    public CompressViewModel(IPdfService pdfService, string filePath, long fileSize)
    {
        _pdfService = pdfService;
        FilePath = filePath;
        FileName = Path.GetFileName(filePath);
        OriginalSize = fileSize;

        CompressCommand = new AsyncRelayCommand(CompressAsync, () => !IsCompressing);
    }

    public void SetStorageProvider(IStorageProvider storageProvider)
    {
        _storageProvider = storageProvider;
    }

    partial void OnSelectedPresetChanged(CompressionPreset value)
    {
        OnPropertyChanged(nameof(EstimatedSize));
    }

    private async Task CompressAsync()
    {
        if (_storageProvider == null) return;

        var baseName = Path.GetFileNameWithoutExtension(FileName);
        var saveFile = await _storageProvider.SaveFilePickerAsync(new FilePickerSaveOptions
        {
            Title = "Save Compressed PDF",
            SuggestedFileName = $"{baseName}_compressed.pdf",
            FileTypeChoices = new[] { new FilePickerFileType("PDF Files") { Patterns = new[] { "*.pdf" } } },
            DefaultExtension = "pdf"
        });

        if (saveFile?.Path is null) return;

        IsCompressing = true;
        StatusMessage = "Compressing document...";
        (CompressCommand as IRelayCommand)?.NotifyCanExecuteChanged();

        try
        {
            var outputPath = saveFile.Path.LocalPath;
            var success = await _pdfService.CompressDocumentAsync(FilePath, outputPath, SelectedPreset);

            if (success)
            {
                var outputInfo = new FileInfo(outputPath);
                CompressedSize = outputInfo.Length;
                OnPropertyChanged(nameof(CompressedSizeFormatted));
                OnPropertyChanged(nameof(CompressionRatio));
                StatusMessage = $"Compressed: {OriginalSizeFormatted} → {CompressedSizeFormatted} ({CompressionRatio})";
                CompressCompleted?.Invoke(this, outputPath);
            }
            else
            {
                StatusMessage = "Error: Compression failed";
            }
        }
        catch (Exception ex)
        {
            StatusMessage = $"Error: {ex.Message}";
        }
        finally
        {
            IsCompressing = false;
            (CompressCommand as IRelayCommand)?.NotifyCanExecuteChanged();
        }
    }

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
