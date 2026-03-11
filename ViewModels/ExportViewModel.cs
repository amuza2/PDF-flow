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

public partial class ExportViewModel : ViewModelBase
{
    private readonly IPdfService _pdfService;
    private IStorageProvider? _storageProvider;

    [ObservableProperty]
    private string _filePath = string.Empty;

    [ObservableProperty]
    private string _fileName = string.Empty;

    [ObservableProperty]
    private int _totalPages;

    [ObservableProperty]
    private int _exportFormat; // 0=PDF, 1=PNG, 2=JPEG, 3=Text

    [ObservableProperty]
    private int _pageRangeOption; // 0=All, 1=Selection, 2=Custom

    [ObservableProperty]
    private string _customRange = string.Empty;

    [ObservableProperty]
    private List<int> _selectedPages = new();

    [ObservableProperty]
    private int _imageDpi = 150;

    [ObservableProperty]
    private string _statusMessage = "Configure export options";

    [ObservableProperty]
    private bool _isExporting;

    public string PageRangeDescription => PageRangeOption switch
    {
        0 => $"All pages ({TotalPages})",
        1 => $"Selected pages ({SelectedPages.Count})",
        2 => $"Custom: {CustomRange}",
        _ => "All pages"
    };

    public string FormatDescription => ExportFormat switch
    {
        0 => "PDF Document",
        1 => "PNG Images",
        2 => "JPEG Images",
        3 => "Plain Text",
        _ => "PDF Document"
    };

    public bool IsImageFormat => ExportFormat == 1 || ExportFormat == 2;

    public ICommand ExportCommand { get; }

    public event EventHandler<string>? ExportCompleted;

    public ExportViewModel(IPdfService pdfService, string filePath, int totalPages, List<int> selectedPages)
    {
        _pdfService = pdfService;
        FilePath = filePath;
        FileName = Path.GetFileName(filePath);
        TotalPages = totalPages;
        SelectedPages = selectedPages;

        ExportCommand = new AsyncRelayCommand(ExportAsync, () => !IsExporting);
    }

    public void SetStorageProvider(IStorageProvider storageProvider)
    {
        _storageProvider = storageProvider;
    }

    partial void OnExportFormatChanged(int value)
    {
        OnPropertyChanged(nameof(FormatDescription));
        OnPropertyChanged(nameof(IsImageFormat));
    }

    partial void OnPageRangeOptionChanged(int value)
    {
        OnPropertyChanged(nameof(PageRangeDescription));
    }

    private List<int>? GetPageNumbers()
    {
        return PageRangeOption switch
        {
            0 => null, // all pages
            1 => SelectedPages.Count > 0 ? SelectedPages : null,
            2 => ParseCustomRange(),
            _ => null
        };
    }

    private List<int>? ParseCustomRange()
    {
        var ranges = PageRange.ParseMultiple(CustomRange);
        if (ranges.Count == 0) return null;
        return ranges.SelectMany(r => r.ToPageNumbers()).Distinct().OrderBy(p => p).ToList();
    }

    private async Task ExportAsync()
    {
        if (_storageProvider == null) return;

        IsExporting = true;
        StatusMessage = "Exporting...";
        (ExportCommand as IRelayCommand)?.NotifyCanExecuteChanged();

        try
        {
            var pageNumbers = GetPageNumbers();
            bool success;

            switch (ExportFormat)
            {
                case 0: // PDF
                    var pdfFile = await _storageProvider.SaveFilePickerAsync(new FilePickerSaveOptions
                    {
                        Title = "Export as PDF",
                        SuggestedFileName = $"{Path.GetFileNameWithoutExtension(FileName)}_export.pdf",
                        FileTypeChoices = new[] { new FilePickerFileType("PDF") { Patterns = new[] { "*.pdf" } } },
                        DefaultExtension = "pdf"
                    });
                    if (pdfFile?.Path is null) { StatusMessage = "Export cancelled"; break; }
                    success = await _pdfService.ExportToPdfAsync(FilePath, pdfFile.Path.LocalPath, pageNumbers);
                    StatusMessage = success ? "PDF exported successfully" : "Export failed";
                    if (success) ExportCompleted?.Invoke(this, pdfFile.Path.LocalPath);
                    break;

                case 1: // PNG
                case 2: // JPEG
                    var folders = await _storageProvider.OpenFolderPickerAsync(new FolderPickerOpenOptions
                    {
                        Title = "Select Output Folder for Images",
                        AllowMultiple = false
                    });
                    if (folders.Count == 0) { StatusMessage = "Export cancelled"; break; }
                    var format = ExportFormat == 1 ? ImageExportFormat.Png : ImageExportFormat.Jpeg;
                    success = await _pdfService.ExportToImagesAsync(FilePath, folders[0].Path.LocalPath, format, ImageDpi, pageNumbers);
                    StatusMessage = success ? "Images exported successfully" : "Export failed";
                    if (success) ExportCompleted?.Invoke(this, folders[0].Path.LocalPath);
                    break;

                case 3: // Text
                    var textFile = await _storageProvider.SaveFilePickerAsync(new FilePickerSaveOptions
                    {
                        Title = "Export as Text",
                        SuggestedFileName = $"{Path.GetFileNameWithoutExtension(FileName)}.txt",
                        FileTypeChoices = new[] { new FilePickerFileType("Text") { Patterns = new[] { "*.txt" } } },
                        DefaultExtension = "txt"
                    });
                    if (textFile?.Path is null) { StatusMessage = "Export cancelled"; break; }
                    success = await _pdfService.ExportToTextAsync(FilePath, textFile.Path.LocalPath, pageNumbers);
                    StatusMessage = success ? "Text exported successfully" : "Export failed";
                    if (success) ExportCompleted?.Invoke(this, textFile.Path.LocalPath);
                    break;
            }
        }
        catch (Exception ex)
        {
            StatusMessage = $"Error: {ex.Message}";
        }
        finally
        {
            IsExporting = false;
            (ExportCommand as IRelayCommand)?.NotifyCanExecuteChanged();
        }
    }
}
