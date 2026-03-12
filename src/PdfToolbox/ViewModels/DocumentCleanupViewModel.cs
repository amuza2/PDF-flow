using System;
using System.IO;
using System.Threading.Tasks;
using Avalonia.Platform.Storage;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PdfToolbox.Services;

namespace PdfToolbox.ViewModels;

public partial class DocumentCleanupViewModel : ObservableObject
{
    private readonly IDocumentCleanupService _cleanupService;
    private readonly string _inputFilePath;
    private IStorageProvider? _storageProvider;

    [ObservableProperty]
    private string _inputFileName;

    [ObservableProperty]
    private bool _enableDeskew = true;

    [ObservableProperty]
    private bool _enableCrop = true;

    [ObservableProperty]
    private string _outputPath = string.Empty;

    [ObservableProperty]
    private bool _isProcessing;

    [ObservableProperty]
    private int _progress;

    [ObservableProperty]
    private string _statusMessage = "Ready to clean up scanned document";

    [ObservableProperty]
    private bool _isCompleted;

    [ObservableProperty]
    private string _resultMessage = string.Empty;

    public IAsyncRelayCommand SelectOutputCommand { get; }
    public IAsyncRelayCommand ProcessCommand { get; }
    public IRelayCommand CancelCommand { get; }

    public DocumentCleanupViewModel(IDocumentCleanupService cleanupService, string inputFilePath)
    {
        _cleanupService = cleanupService;
        _inputFilePath = inputFilePath;
        _inputFileName = Path.GetFileName(inputFilePath);

        // Set default output path
        var directory = Path.GetDirectoryName(inputFilePath) ?? string.Empty;
        var fileNameWithoutExt = Path.GetFileNameWithoutExtension(inputFilePath);
        OutputPath = Path.Combine(directory, $"{fileNameWithoutExt}_cleaned.pdf");

        SelectOutputCommand = new AsyncRelayCommand(SelectOutputAsync);
        ProcessCommand = new AsyncRelayCommand(ProcessCleanupAsync, CanProcess);
        CancelCommand = new RelayCommand(Cancel);
    }

    public void SetStorageProvider(IStorageProvider storageProvider)
    {
        _storageProvider = storageProvider;
    }

    private async Task SelectOutputAsync()
    {
        if (_storageProvider == null) return;

        try
        {
            var file = await _storageProvider.SaveFilePickerAsync(new FilePickerSaveOptions
            {
                Title = "Save Cleaned PDF As",
                SuggestedFileName = Path.GetFileName(OutputPath),
                DefaultExtension = "pdf",
                FileTypeChoices = new[] { new FilePickerFileType("PDF Files") { Patterns = new[] { "*.pdf" } } }
            });

            if (file?.Path != null)
            {
                OutputPath = file.Path.LocalPath;
            }
        }
        catch (Exception ex)
        {
            StatusMessage = $"Error selecting output: {ex.Message}";
        }
    }

    private bool CanProcess()
    {
        return !IsProcessing && !string.IsNullOrEmpty(OutputPath) && (EnableDeskew || EnableCrop);
    }

    private async Task ProcessCleanupAsync()
    {
        IsProcessing = true;
        IsCompleted = false;
        Progress = 0;
        StatusMessage = "Processing document cleanup...";
        ProcessCommand.NotifyCanExecuteChanged();

        try
        {
            var progressReporter = new Progress<int>(p =>
            {
                Progress = p;
                StatusMessage = $"Processing... {p}%";
            });

            var success = await _cleanupService.CleanupScannedPdfAsync(
                _inputFilePath,
                OutputPath,
                EnableDeskew,
                EnableCrop,
                progressReporter
            );

            if (success)
            {
                IsCompleted = true;
                StatusMessage = "Document cleanup completed successfully!";
                
                var operations = string.Empty;
                if (EnableDeskew && EnableCrop)
                    operations = "Deskewed and cropped";
                else if (EnableDeskew)
                    operations = "Deskewed";
                else if (EnableCrop)
                    operations = "Cropped";
                
                ResultMessage = $"{operations} PDF saved to:\n{OutputPath}";
            }
            else
            {
                StatusMessage = "Document cleanup failed.";
                ResultMessage = "Processing failed. Please check the input file.";
            }
        }
        catch (Exception ex)
        {
            StatusMessage = $"Error: {ex.Message}";
            ResultMessage = $"Error during cleanup:\n{ex.Message}";
        }
        finally
        {
            IsProcessing = false;
            ProcessCommand.NotifyCanExecuteChanged();
        }
    }

    private void Cancel()
    {
        // Dialog will close
    }

    partial void OnEnableDeskewChanged(bool value)
    {
        ProcessCommand.NotifyCanExecuteChanged();
    }

    partial void OnEnableCropChanged(bool value)
    {
        ProcessCommand.NotifyCanExecuteChanged();
    }
}
