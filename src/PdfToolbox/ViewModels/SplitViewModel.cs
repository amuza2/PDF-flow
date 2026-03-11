using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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

public partial class SplitViewModel : ViewModelBase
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
    private int _splitMethod; // 0=Range, 1=EveryN, 2=Bookmarks

    [ObservableProperty]
    private string _rangeInput = string.Empty;

    [ObservableProperty]
    private int _splitEveryN = 5;

    [ObservableProperty]
    private string _namingPattern = "{original}_part_{n}";

    [ObservableProperty]
    private string _statusMessage = "Configure split options";

    [ObservableProperty]
    private bool _isSplitting;

    [ObservableProperty]
    private ObservableCollection<string> _previewFiles = new();

    public ICommand SplitCommand { get; }
    public ICommand UpdatePreviewCommand { get; }

    public event EventHandler<List<string>>? SplitCompleted;

    public SplitViewModel(IPdfService pdfService, string filePath, int totalPages)
    {
        _pdfService = pdfService;
        FilePath = filePath;
        FileName = Path.GetFileName(filePath);
        TotalPages = totalPages;

        SplitCommand = new AsyncRelayCommand(SplitAsync, () => !IsSplitting && TotalPages > 0);
        UpdatePreviewCommand = new RelayCommand(UpdatePreview);

        UpdatePreview();
    }

    public void SetStorageProvider(IStorageProvider storageProvider)
    {
        _storageProvider = storageProvider;
    }

    private List<PageRange> GetRanges()
    {
        var ranges = new List<PageRange>();

        switch (SplitMethod)
        {
            case 0: // By Range
                ranges = PageRange.ParseMultiple(RangeInput);
                break;

            case 1: // Every N pages
                if (SplitEveryN < 1) SplitEveryN = 1;
                for (int start = 1; start <= TotalPages; start += SplitEveryN)
                {
                    var end = Math.Min(start + SplitEveryN - 1, TotalPages);
                    ranges.Add(new PageRange(start, end));
                }
                break;

            case 2: // Single pages (bookmark placeholder)
                for (int i = 1; i <= TotalPages; i++)
                    ranges.Add(new PageRange(i, i));
                break;
        }

        return ranges;
    }

    private void UpdatePreview()
    {
        PreviewFiles.Clear();
        var ranges = GetRanges();
        var baseName = Path.GetFileNameWithoutExtension(FileName);

        for (int i = 0; i < ranges.Count; i++)
        {
            var r = ranges[i];
            var name = NamingPattern
                .Replace("{n}", (i + 1).ToString())
                .Replace("{original}", baseName);
            PreviewFiles.Add($"{name}.pdf — Pages {r.Start}–{r.End} ({r.PageCount} page{(r.PageCount > 1 ? "s" : "")})");
        }

        StatusMessage = ranges.Count > 0
            ? $"Will create {ranges.Count} file(s)"
            : "No valid ranges defined";
    }

    private async Task SplitAsync()
    {
        if (_storageProvider == null) return;

        var folders = await _storageProvider.OpenFolderPickerAsync(new FolderPickerOpenOptions
        {
            Title = "Select Output Folder",
            AllowMultiple = false
        });

        if (folders.Count == 0 || folders[0].Path is null) return;

        var outputFolder = folders[0].Path.LocalPath;
        var ranges = GetRanges();

        if (ranges.Count == 0)
        {
            StatusMessage = "Error: No valid ranges to split";
            return;
        }

        IsSplitting = true;
        StatusMessage = "Splitting document...";
        (SplitCommand as IRelayCommand)?.NotifyCanExecuteChanged();

        try
        {
            var outputFiles = await _pdfService.SplitDocumentAsync(FilePath, ranges, outputFolder, NamingPattern);

            if (outputFiles.Count > 0)
            {
                StatusMessage = $"Split into {outputFiles.Count} file(s) successfully";
                SplitCompleted?.Invoke(this, outputFiles);
            }
            else
            {
                StatusMessage = "Error: Split operation produced no output";
            }
        }
        catch (Exception ex)
        {
            StatusMessage = $"Error: {ex.Message}";
        }
        finally
        {
            IsSplitting = false;
            (SplitCommand as IRelayCommand)?.NotifyCanExecuteChanged();
        }
    }
}
