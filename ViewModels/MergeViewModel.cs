using System;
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

public partial class MergeViewModel : ViewModelBase
{
    private readonly IPdfService _pdfService;
    private IStorageProvider? _storageProvider;

    [ObservableProperty]
    private ObservableCollection<MergeFileInfo> _files = new();

    [ObservableProperty]
    private string _statusMessage = "Add PDF files to merge";

    [ObservableProperty]
    private string _outputFileName = "merged_output.pdf";

    [ObservableProperty]
    private bool _isMerging;

    public int TotalPages => Files.Sum(f => f.PageCount);
    public long TotalSize => Files.Sum(f => f.FileSize);
    public string TotalSizeFormatted => FormatFileSize(TotalSize);
    public bool HasFiles => Files.Count > 0;
    public bool CanMerge => Files.Count >= 2 && !IsMerging;

    public ICommand AddFilesCommand { get; }
    public ICommand RemoveSelectedCommand { get; }
    public ICommand ClearAllCommand { get; }
    public ICommand MergeCommand { get; }
    public ICommand MoveUpCommand { get; }
    public ICommand MoveDownCommand { get; }

    public event EventHandler<string>? MergeCompleted;

    public MergeViewModel(IPdfService pdfService)
    {
        _pdfService = pdfService;

        AddFilesCommand = new AsyncRelayCommand(AddFilesAsync);
        RemoveSelectedCommand = new RelayCommand(RemoveSelected, () => Files.Any(f => f.IsSelected));
        ClearAllCommand = new RelayCommand(ClearAll, () => HasFiles);
        MergeCommand = new AsyncRelayCommand(MergeAsync, () => CanMerge);
        MoveUpCommand = new RelayCommand(MoveUp, CanMoveUp);
        MoveDownCommand = new RelayCommand(MoveDown, CanMoveDown);
    }

    public void SetStorageProvider(IStorageProvider storageProvider)
    {
        _storageProvider = storageProvider;
    }

    private async Task AddFilesAsync()
    {
        if (_storageProvider == null) return;

        var files = await _storageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
        {
            Title = "Add PDF Files to Merge",
            AllowMultiple = true,
            FileTypeFilter = new[] { new FilePickerFileType("PDF Files") { Patterns = new[] { "*.pdf" } } }
        });

        foreach (var file in files)
        {
            var path = file.Path.LocalPath;
            if (!File.Exists(path)) continue;
            if (!string.Equals(Path.GetExtension(path), ".pdf", StringComparison.OrdinalIgnoreCase)) continue;
            if (Files.Any(f => string.Equals(f.FilePath, path, StringComparison.OrdinalIgnoreCase))) continue;

            var doc = await _pdfService.OpenDocumentAsync(path);
            if (doc == null) continue;

            Files.Add(new MergeFileInfo
            {
                FilePath = path,
                FileName = doc.FileName,
                PageCount = doc.PageCount,
                FileSize = doc.FileSize
            });
        }

        RefreshState();
        StatusMessage = $"{Files.Count} file(s) added, {TotalPages} total pages";
    }

    private void RemoveSelected()
    {
        var selected = Files.Where(f => f.IsSelected).ToList();
        foreach (var file in selected)
            Files.Remove(file);
        RefreshState();
    }

    private void ClearAll()
    {
        Files.Clear();
        RefreshState();
        StatusMessage = "All files removed";
    }

    private async Task MergeAsync()
    {
        if (_storageProvider == null || Files.Count < 2) return;

        var saveFile = await _storageProvider.SaveFilePickerAsync(new FilePickerSaveOptions
        {
            Title = "Save Merged PDF",
            SuggestedFileName = OutputFileName,
            FileTypeChoices = new[] { new FilePickerFileType("PDF Files") { Patterns = new[] { "*.pdf" } } },
            DefaultExtension = "pdf"
        });

        if (saveFile?.Path is null) return;

        IsMerging = true;
        StatusMessage = "Merging documents...";
        RefreshState();

        try
        {
            var inputPaths = Files.Select(f => f.FilePath).ToList();
            var outputPath = saveFile.Path.LocalPath;
            var success = await _pdfService.MergeDocumentsAsync(inputPaths, outputPath);

            if (success)
            {
                StatusMessage = $"Merged {Files.Count} files ({TotalPages} pages) successfully";
                MergeCompleted?.Invoke(this, outputPath);
            }
            else
            {
                StatusMessage = "Error: Merge operation failed";
            }
        }
        catch (Exception ex)
        {
            StatusMessage = $"Error: {ex.Message}";
        }
        finally
        {
            IsMerging = false;
            RefreshState();
        }
    }

    private void MoveUp()
    {
        var selected = Files.FirstOrDefault(f => f.IsSelected);
        if (selected == null) return;
        var index = Files.IndexOf(selected);
        if (index <= 0) return;
        Files.Move(index, index - 1);
        RefreshState();
    }

    private bool CanMoveUp()
    {
        var selected = Files.FirstOrDefault(f => f.IsSelected);
        return selected != null && Files.IndexOf(selected) > 0;
    }

    private void MoveDown()
    {
        var selected = Files.FirstOrDefault(f => f.IsSelected);
        if (selected == null) return;
        var index = Files.IndexOf(selected);
        if (index >= Files.Count - 1) return;
        Files.Move(index, index + 1);
        RefreshState();
    }

    private bool CanMoveDown()
    {
        var selected = Files.FirstOrDefault(f => f.IsSelected);
        return selected != null && Files.IndexOf(selected) < Files.Count - 1;
    }

    private void RefreshState()
    {
        OnPropertyChanged(nameof(TotalPages));
        OnPropertyChanged(nameof(TotalSize));
        OnPropertyChanged(nameof(TotalSizeFormatted));
        OnPropertyChanged(nameof(HasFiles));
        OnPropertyChanged(nameof(CanMerge));
        (RemoveSelectedCommand as IRelayCommand)?.NotifyCanExecuteChanged();
        (ClearAllCommand as IRelayCommand)?.NotifyCanExecuteChanged();
        (MergeCommand as IRelayCommand)?.NotifyCanExecuteChanged();
        (MoveUpCommand as IRelayCommand)?.NotifyCanExecuteChanged();
        (MoveDownCommand as IRelayCommand)?.NotifyCanExecuteChanged();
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
