using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Input;
using Avalonia.Platform.Storage;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PdfToolbox.Models;
using PdfToolbox.Services;

namespace PdfToolbox.ViewModels;

public partial class ExtractViewModel : ViewModelBase
{
    private readonly IPdfService _pdfService;
    private IStorageProvider? _storageProvider;

    [ObservableProperty]
    private string _filePath = string.Empty;

    [ObservableProperty]
    private string _fileName = string.Empty;

    [ObservableProperty]
    private List<int> _selectedPages = new();

    [ObservableProperty]
    private bool _removeFromOriginal;

    [ObservableProperty]
    private string _statusMessage = "Configure extraction options";

    [ObservableProperty]
    private bool _isExtracting;

    public string SelectionSummary => SelectedPages.Count > 0
        ? $"{SelectedPages.Count} page(s) selected: {FormatPageList(SelectedPages)}"
        : "No pages selected";

    public ICommand ExtractCommand { get; }

    public event EventHandler<string>? ExtractCompleted;

    public ExtractViewModel(IPdfService pdfService, string filePath, List<int> selectedPages)
    {
        _pdfService = pdfService;
        FilePath = filePath;
        FileName = Path.GetFileName(filePath);
        SelectedPages = selectedPages;

        ExtractCommand = new AsyncRelayCommand(ExtractAsync, () => SelectedPages.Count > 0 && !IsExtracting);
    }

    public void SetStorageProvider(IStorageProvider storageProvider)
    {
        _storageProvider = storageProvider;
    }

    private async Task ExtractAsync()
    {
        if (_storageProvider == null || SelectedPages.Count == 0) return;

        var baseName = Path.GetFileNameWithoutExtension(FileName);
        var saveFile = await _storageProvider.SaveFilePickerAsync(new FilePickerSaveOptions
        {
            Title = "Save Extracted Pages",
            SuggestedFileName = $"{baseName}_extracted.pdf",
            FileTypeChoices = new[] { new FilePickerFileType("PDF Files") { Patterns = new[] { "*.pdf" } } },
            DefaultExtension = "pdf"
        });

        if (saveFile?.Path is null) return;

        IsExtracting = true;
        StatusMessage = "Extracting pages...";
        (ExtractCommand as IRelayCommand)?.NotifyCanExecuteChanged();

        try
        {
            var outputPath = saveFile.Path.LocalPath;
            var success = await _pdfService.ExtractPagesAsync(FilePath, SelectedPages, outputPath);

            if (success)
            {
                if (RemoveFromOriginal)
                {
                    foreach (var pageNum in SelectedPages.OrderByDescending(p => p))
                    {
                        await _pdfService.DeletePageAsync(FilePath, pageNum);
                    }
                }

                StatusMessage = $"Extracted {SelectedPages.Count} page(s) successfully";
                ExtractCompleted?.Invoke(this, outputPath);
            }
            else
            {
                StatusMessage = "Error: Extraction failed";
            }
        }
        catch (Exception ex)
        {
            StatusMessage = $"Error: {ex.Message}";
        }
        finally
        {
            IsExtracting = false;
            (ExtractCommand as IRelayCommand)?.NotifyCanExecuteChanged();
        }
    }

    private static string FormatPageList(List<int> pages)
    {
        if (pages.Count == 0) return string.Empty;
        var sorted = pages.OrderBy(p => p).ToList();
        var parts = new List<string>();
        int start = sorted[0], end = sorted[0];

        for (int i = 1; i < sorted.Count; i++)
        {
            if (sorted[i] == end + 1)
            {
                end = sorted[i];
            }
            else
            {
                parts.Add(start == end ? $"{start}" : $"{start}-{end}");
                start = end = sorted[i];
            }
        }
        parts.Add(start == end ? $"{start}" : $"{start}-{end}");
        return string.Join(", ", parts);
    }
}
