using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using Avalonia.Platform.Storage;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PdfToolbox.Services;

namespace PdfToolbox.ViewModels;

public partial class OcrViewModel : ObservableObject
{
    private readonly IOcrService _ocrService;
    private readonly string _inputFilePath;
    private IStorageProvider? _storageProvider;

    [ObservableProperty]
    private string _inputFileName;

    [ObservableProperty]
    private List<string> _availableLanguages = new();

    [ObservableProperty]
    private string _selectedLanguage = "eng";

    [ObservableProperty]
    private string _outputPath = string.Empty;

    [ObservableProperty]
    private bool _isProcessing;

    [ObservableProperty]
    private int _progress;

    [ObservableProperty]
    private string _statusMessage = "Ready to process";

    [ObservableProperty]
    private bool _isCompleted;

    [ObservableProperty]
    private string _resultMessage = string.Empty;

    public IAsyncRelayCommand SelectOutputCommand { get; }
    public IAsyncRelayCommand ProcessCommand { get; }
    public IRelayCommand CancelCommand { get; }

    public OcrViewModel(IOcrService ocrService, string inputFilePath)
    {
        _ocrService = ocrService;
        _inputFilePath = inputFilePath;
        _inputFileName = Path.GetFileName(inputFilePath);

        // Get available languages
        AvailableLanguages = _ocrService.GetAvailableLanguages();
        if (AvailableLanguages.Count == 0)
        {
            AvailableLanguages = new List<string> { "eng" };
            StatusMessage = "Warning: No Tesseract language data found. OCR may not work.";
        }

        // Set default output path
        var directory = Path.GetDirectoryName(inputFilePath) ?? string.Empty;
        var fileNameWithoutExt = Path.GetFileNameWithoutExtension(inputFilePath);
        OutputPath = Path.Combine(directory, $"{fileNameWithoutExt}_searchable.pdf");

        SelectOutputCommand = new AsyncRelayCommand(SelectOutputAsync);
        ProcessCommand = new AsyncRelayCommand(ProcessOcrAsync, CanProcess);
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
                Title = "Save Searchable PDF As",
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
        return !IsProcessing && !string.IsNullOrEmpty(OutputPath) && !string.IsNullOrEmpty(SelectedLanguage);
    }

    private async Task ProcessOcrAsync()
    {
        IsProcessing = true;
        IsCompleted = false;
        Progress = 0;
        StatusMessage = "Processing OCR...";
        ProcessCommand.NotifyCanExecuteChanged();

        try
        {
            var progressReporter = new Progress<int>(p =>
            {
                Progress = p;
                StatusMessage = $"Processing... {p}%";
            });

            var success = await _ocrService.MakePdfSearchableAsync(
                _inputFilePath,
                OutputPath,
                SelectedLanguage,
                progressReporter
            );

            if (success)
            {
                IsCompleted = true;
                StatusMessage = "OCR completed successfully!";
                ResultMessage = $"Searchable PDF saved to:\n{OutputPath}";
            }
            else
            {
                StatusMessage = "OCR processing failed. Check that Tesseract language data is installed.";
                ResultMessage = "Processing failed. Please ensure Tesseract language data files are available.";
            }
        }
        catch (Exception ex)
        {
            StatusMessage = $"Error: {ex.Message}";
            ResultMessage = $"Error during OCR processing:\n{ex.Message}";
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
}
