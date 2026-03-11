using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Input;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Platform.Storage;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PdfToolbox.Models;
using PdfToolbox.Services;

namespace PdfToolbox.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    private readonly IPdfService _pdfService;
    private IStorageProvider? _storageProvider;
    private int? _lastSelectedPageNumber;

    [ObservableProperty]
    private DocumentInfo? _currentDocument;

    [ObservableProperty]
    private ObservableCollection<PageInfo> _pages = new();

    [ObservableProperty]
    private ObservableCollection<string> _recentFiles = new();

    [ObservableProperty]
    private string _statusMessage = "Ready";

    [ObservableProperty]
    private bool _isDocumentLoaded;

    [ObservableProperty]
    private bool _hasSelection;

    [ObservableProperty]
    private int _selectedPageCount;

    [ObservableProperty]
    private double _zoomLevel = 100.0;

    public bool IsHomeVisible => !IsDocumentLoaded;
    public bool IsWorkspaceVisible => IsDocumentLoaded;
    public bool HasRecentFiles => RecentFiles.Count > 0;
    public bool IsDocumentModified => CurrentDocument?.IsModified == true;
    public string WorkspaceDocumentStatus => IsDocumentModified ? "Unsaved changes" : "All changes saved";
    public string WorkspaceDocumentTitle => string.IsNullOrWhiteSpace(CurrentDocument?.Title) ? "Untitled document" : CurrentDocument.Title!;
    public string WorkspaceDocumentAuthor => string.IsNullOrWhiteSpace(CurrentDocument?.Author) ? "Unknown" : CurrentDocument.Author!;
    public string WorkspaceSubtitle => CurrentDocument == null
        ? "Open or drop a PDF to begin organizing pages."
        : HasSelection
            ? $"{SelectedPageCount} selected of {Pages.Count} page(s)"
            : $"{Pages.Count} page(s) loaded and ready for editing";

    public string WorkspaceHint => CurrentDocument == null
        ? "Use Open PDF, click a recent file, or drop a document into the workspace."
        : HasSelection
            ? "Use Rotate, Delete, or Extract on the current selection. Ctrl+Click adds or removes pages from the selection."
            : "Click a page to select it. Ctrl+Click toggles multi-select.";

    public string HomeRecentFilesSubtitle => HasRecentFiles
        ? "Reopen your latest PDF documents and continue where you left off."
        : "Open a document to start building your recent-files history.";

    public string HomeDropHint => HasRecentFiles
        ? "Open a new PDF, drop one into the workspace, or continue from the list on the right."
        : "Drop a PDF here, use Open PDF, or start with one of the planned workflows.";

    public bool ShowRecentFilesEmptyState => !HasRecentFiles;

    public string HomeRecentFilesSummary => HasRecentFiles
        ? $"{RecentFiles.Count} recent file(s) available"
        : "No recent files yet";

    public ICommand OpenFileCommand { get; }
    public ICommand OpenMultipleFilesCommand { get; }
    public ICommand SaveFileCommand { get; }
    public ICommand SaveAsFileCommand { get; }
    public ICommand ExportFileCommand { get; }
    public ICommand CloseDocumentCommand { get; }
    public ICommand ExitApplicationCommand { get; }
    public ICommand MergePdfsCommand { get; }
    public ICommand SplitPdfCommand { get; }
    public ICommand CompressPdfCommand { get; }
    public ICommand RotatePageCommand { get; }
    public ICommand DeletePageCommand { get; }
    public ICommand ExtractPageCommand { get; }
    public ICommand SelectAllPagesCommand { get; }
    public ICommand ClearSelectionCommand { get; }

    public MainWindowViewModel() : this(new PdfService())
    {
    }

    private async Task OpenMultipleFilesAsync()
    {
        if (_storageProvider == null)
        {
            StatusMessage = "Error: Storage provider not initialized";
            return;
        }

        try
        {
            var fileTypes = new FilePickerFileType[]
            {
                new("PDF Files") { Patterns = new[] { "*.pdf" } },
                new("All Files") { Patterns = new[] { "*" } }
            };

            var files = await _storageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
            {
                Title = "Open Multiple PDF Files",
                AllowMultiple = true,
                FileTypeFilter = fileTypes
            });

            var validPaths = files
                .Select(file => file.Path.LocalPath)
                .Where(path => !string.IsNullOrWhiteSpace(path) && File.Exists(path) && string.Equals(Path.GetExtension(path), ".pdf", StringComparison.OrdinalIgnoreCase))
                .ToList();

            if (validPaths.Count == 0)
            {
                StatusMessage = "No supported PDF files were selected";
                return;
            }

            await OpenFilePathAsync(validPaths[0]);

            foreach (var path in validPaths.Skip(1))
            {
                AddRecentFile(path);
            }

            if (validPaths.Count > 1)
            {
                StatusMessage = $"Loaded 1 of {validPaths.Count} selected PDFs";
            }
        }
        catch (Exception ex)
        {
            StatusMessage = $"Error opening multiple files: {ex.Message}";
        }
    }

    private bool CanOpenMultipleFiles() => _storageProvider != null;

    public MainWindowViewModel(IPdfService pdfService)
    {
        _pdfService = pdfService;
        
        OpenFileCommand = new AsyncRelayCommand(OpenFileAsync);
        OpenMultipleFilesCommand = new AsyncRelayCommand(OpenMultipleFilesAsync, CanOpenMultipleFiles);
        SaveFileCommand = new AsyncRelayCommand(SaveFileAsync, CanSaveFile);
        SaveAsFileCommand = new AsyncRelayCommand(SaveAsFileAsync, CanSaveAsFile);
        ExportFileCommand = new RelayCommand(ExportFile, CanExportFile);
        CloseDocumentCommand = new RelayCommand(CloseDocument, CanCloseDocument);
        ExitApplicationCommand = new RelayCommand(ExitApplication);
        MergePdfsCommand = new RelayCommand(MergePdfs);
        SplitPdfCommand = new RelayCommand(SplitPdf, CanSplitPdf);
        CompressPdfCommand = new RelayCommand(CompressPdf, CanCompressPdf);
        RotatePageCommand = new AsyncRelayCommand(RotatePageAsync, CanRotatePage);
        DeletePageCommand = new AsyncRelayCommand(DeletePageAsync, CanDeletePage);
        ExtractPageCommand = new RelayCommand(ExtractPage, CanExtractPage);
        SelectAllPagesCommand = new RelayCommand(SelectAllPages, CanSelectAllPages);
        ClearSelectionCommand = new RelayCommand(ClearSelection, CanClearSelection);
    }

    public void SetStorageProvider(IStorageProvider storageProvider)
    {
        _storageProvider = storageProvider;
        RefreshCommandStates();
    }

    private async Task OpenFileAsync()
    {
        if (_storageProvider == null)
        {
            StatusMessage = "Error: Storage provider not initialized";
            return;
        }

        try
        {
            var fileTypes = new FilePickerFileType[]
            {
                new("PDF Files") { Patterns = new[] { "*.pdf" } },
                new("All Files") { Patterns = new[] { "*" } }
            };

            var files = await _storageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
            {
                Title = "Open PDF File",
                AllowMultiple = false,
                FileTypeFilter = fileTypes
            });

            if (files.Count > 0)
            {
                var file = files[0];
                var filePath = file.Path.LocalPath;
                
                StatusMessage = "Opening document...";
                
                var document = await _pdfService.OpenDocumentAsync(filePath);
                if (document != null)
                {
                    await LoadDocumentAsync(document, filePath);
                }
                else
                {
                    StatusMessage = "Error: Could not open PDF file";
                }
            }
        }
        catch (Exception ex)
        {
            StatusMessage = $"Error: {ex.Message}";
        }
    }

    private async Task SaveFileAsync()
    {
        if (CurrentDocument == null) return;

        try
        {
            StatusMessage = "Saving document...";
            var success = await _pdfService.SaveDocumentAsync(CurrentDocument.FilePath, CurrentDocument.FilePath);
            
            if (success)
            {
                if (CurrentDocument != null)
                {
                    CurrentDocument.IsModified = false;
                }
                OnPropertyChanged(nameof(IsDocumentModified));
                OnPropertyChanged(nameof(WorkspaceDocumentStatus));
                StatusMessage = "Document saved successfully";
            }
            else
            {
                StatusMessage = "Error: Could not save document";
            }
        }
        catch (Exception ex)
        {
            StatusMessage = $"Error saving: {ex.Message}";
        }
    }

    private bool CanSaveFile() => IsDocumentLoaded && CurrentDocument?.IsModified == true;

    private async Task SaveAsFileAsync()
    {
        if (_storageProvider == null)
        {
            StatusMessage = "Error: Storage provider not initialized";
            return;
        }

        if (CurrentDocument == null)
        {
            return;
        }

        try
        {
            var file = await _storageProvider.SaveFilePickerAsync(new FilePickerSaveOptions
            {
                Title = "Save PDF As",
                SuggestedFileName = CurrentDocument.FileName,
                FileTypeChoices = new[]
                {
                    new FilePickerFileType("PDF Files") { Patterns = new[] { "*.pdf" } }
                },
                DefaultExtension = "pdf"
            });

            if (file?.Path is null)
            {
                return;
            }

            var savePath = file.Path.LocalPath;
            var success = await _pdfService.SaveDocumentAsync(CurrentDocument.FilePath, savePath);
            if (!success)
            {
                StatusMessage = "Error: Could not save document";
                return;
            }

            CurrentDocument.FilePath = savePath;
            CurrentDocument.FileName = Path.GetFileName(savePath);
            CurrentDocument.ModifiedDate = DateTime.Now;
            CurrentDocument.IsModified = false;
            AddRecentFile(savePath);

            OnPropertyChanged(nameof(IsDocumentModified));
            OnPropertyChanged(nameof(WorkspaceDocumentStatus));
            OnPropertyChanged(nameof(WorkspaceDocumentTitle));
            RefreshCommandStates();
            StatusMessage = $"Saved as: {CurrentDocument.FileName}";
        }
        catch (Exception ex)
        {
            StatusMessage = $"Error saving as: {ex.Message}";
        }
    }

    private bool CanSaveAsFile() => IsDocumentLoaded;

    private void ExportFile()
    {
        StatusMessage = "Export functionality coming soon...";
    }

    private bool CanExportFile() => IsDocumentLoaded;

    private void CloseDocument()
    {
        CurrentDocument = null;
        Pages.Clear();
        IsDocumentLoaded = false;
        _lastSelectedPageNumber = null;
        HasSelection = false;
        SelectedPageCount = 0;
        OnPropertyChanged(nameof(IsHomeVisible));
        OnPropertyChanged(nameof(IsWorkspaceVisible));
        OnPropertyChanged(nameof(HasRecentFiles));
        OnPropertyChanged(nameof(HomeRecentFilesSubtitle));
        OnPropertyChanged(nameof(HomeDropHint));
        OnPropertyChanged(nameof(ShowRecentFilesEmptyState));
        OnPropertyChanged(nameof(HomeRecentFilesSummary));
        OnPropertyChanged(nameof(WorkspaceSubtitle));
        OnPropertyChanged(nameof(WorkspaceHint));
        OnPropertyChanged(nameof(IsDocumentModified));
        OnPropertyChanged(nameof(WorkspaceDocumentStatus));
        OnPropertyChanged(nameof(WorkspaceDocumentTitle));
        OnPropertyChanged(nameof(WorkspaceDocumentAuthor));
        RefreshCommandStates();
        StatusMessage = "Ready";
    }

    private bool CanCloseDocument() => IsDocumentLoaded;

    private void ExitApplication()
    {
        if (Application.Current?.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime lifetime)
        {
            lifetime.Shutdown();
        }
    }

    private void MergePdfs()
    {
        StatusMessage = "Merge functionality coming soon...";
    }

    private void SplitPdf()
    {
        StatusMessage = "Split functionality coming soon...";
    }

    private bool CanSplitPdf() => IsDocumentLoaded;

    private void CompressPdf()
    {
        StatusMessage = "Compress functionality coming soon...";
    }

    private bool CanCompressPdf() => IsDocumentLoaded;

    private async Task RotatePageAsync()
    {
        if (CurrentDocument == null) return;

        try
        {
            var selectedPages = Pages.Where(p => p.IsSelected).ToList();
            if (selectedPages.Count == 0) return;

            StatusMessage = $"Rotating {selectedPages.Count} page(s)...";

            foreach (var page in selectedPages)
            {
                await _pdfService.RotatePageAsync(CurrentDocument.FilePath, page.PageNumber, 90);
                page.Rotation = (page.Rotation + 90) % 360;
            }

            if (CurrentDocument != null)
            {
                CurrentDocument.IsModified = true;
            }
            OnPropertyChanged(nameof(IsDocumentModified));
            OnPropertyChanged(nameof(WorkspaceDocumentStatus));
            StatusMessage = $"Rotated {selectedPages.Count} page(s)";
        }
        catch (Exception ex)
        {
            StatusMessage = $"Error rotating: {ex.Message}";
        }
    }

    private bool CanRotatePage() => HasSelection;

    private async Task DeletePageAsync()
    {
        if (CurrentDocument == null) return;

        try
        {
            var selectedPages = Pages.Where(p => p.IsSelected).OrderByDescending(p => p.PageNumber).ToList();
            if (selectedPages.Count == 0) return;

            if (Pages.Count - selectedPages.Count < 1)
            {
                StatusMessage = "Error: Cannot delete all pages";
                return;
            }

            StatusMessage = $"Deleting {selectedPages.Count} page(s)...";

            foreach (var page in selectedPages)
            {
                await _pdfService.DeletePageAsync(CurrentDocument.FilePath, page.PageNumber);
                Pages.Remove(page);
            }

            for (int i = 0; i < Pages.Count; i++)
            {
                Pages[i].PageNumber = i + 1;
            }

            if (CurrentDocument != null)
            {
                CurrentDocument.PageCount = Pages.Count;
                CurrentDocument.IsModified = true;
            }
            OnPropertyChanged(nameof(IsDocumentModified));
            OnPropertyChanged(nameof(WorkspaceDocumentStatus));

            HasSelection = false;
            SelectedPageCount = 0;
            StatusMessage = $"Deleted {selectedPages.Count} page(s)";
        }
        catch (Exception ex)
        {
            StatusMessage = $"Error deleting: {ex.Message}";
        }
    }

    private bool CanDeletePage() => HasSelection;

    private void ExtractPage()
    {
        StatusMessage = "Extract functionality coming soon...";
    }

    private bool CanExtractPage() => HasSelection;

    public async Task OpenRecentFileAsync(string filePath)
    {
        if (string.IsNullOrWhiteSpace(filePath) || !File.Exists(filePath))
        {
            StatusMessage = "Recent file not found";
            RemoveRecentFile(filePath);
            return;
        }

        var document = await _pdfService.OpenDocumentAsync(filePath);
        if (document == null)
        {
            StatusMessage = "Error: Could not open recent PDF file";
            return;
        }

        await LoadDocumentAsync(document, filePath);
    }

    public async Task OpenFilePathAsync(string filePath)
    {
        if (string.IsNullOrWhiteSpace(filePath) || !File.Exists(filePath))
        {
            StatusMessage = "Dropped file not found";
            return;
        }

        if (!string.Equals(Path.GetExtension(filePath), ".pdf", StringComparison.OrdinalIgnoreCase))
        {
            StatusMessage = "Only PDF files are supported";
            return;
        }

        StatusMessage = "Opening dropped document...";

        var document = await _pdfService.OpenDocumentAsync(filePath);
        if (document == null)
        {
            StatusMessage = "Error: Could not open dropped PDF file";
            return;
        }

        await LoadDocumentAsync(document, filePath);
    }

    public void ClearRecentFiles()
    {
        RecentFiles.Clear();
        OnPropertyChanged(nameof(HasRecentFiles));
        OnPropertyChanged(nameof(HomeRecentFilesSubtitle));
        OnPropertyChanged(nameof(HomeDropHint));
        OnPropertyChanged(nameof(ShowRecentFilesEmptyState));
        OnPropertyChanged(nameof(HomeRecentFilesSummary));
        OnPropertyChanged(nameof(WorkspaceSubtitle));
        OnPropertyChanged(nameof(WorkspaceHint));
        RefreshCommandStates();
        StatusMessage = "Recent files cleared";
    }

    public void TogglePageSelection(PageInfo? page)
    {
        if (page == null)
        {
            return;
        }

        page.IsSelected = !page.IsSelected;
        _lastSelectedPageNumber = page.PageNumber;
        UpdateSelectionState();
    }

    public void SelectAllPages()
    {
        if (Pages.Count == 0)
        {
            return;
        }

        foreach (var page in Pages)
        {
            page.IsSelected = true;
        }

        _lastSelectedPageNumber = Pages.LastOrDefault()?.PageNumber;
        UpdateSelectionState();
    }

    public void ClearSelection()
    {
        if (Pages.Count == 0)
        {
            return;
        }

        foreach (var page in Pages)
        {
            page.IsSelected = false;
        }

        _lastSelectedPageNumber = null;
        UpdateSelectionState();
    }

    public void SelectPage(PageInfo? page)
    {
        if (page == null)
        {
            return;
        }

        foreach (var p in Pages)
        {
            p.IsSelected = false;
        }
        page.IsSelected = true;
        _lastSelectedPageNumber = page.PageNumber;
        UpdateSelectionState();
    }

    private void UpdateSelectionState()
    {
        SelectedPageCount = Pages.Count(p => p.IsSelected);
        HasSelection = SelectedPageCount > 0;
        OnPropertyChanged(nameof(WorkspaceSubtitle));
        OnPropertyChanged(nameof(WorkspaceHint));
        RefreshCommandStates();
        StatusMessage = HasSelection ? $"{SelectedPageCount} page(s) selected" : "Ready";
    }

    private bool CanSelectAllPages() => IsDocumentLoaded && Pages.Count > 0 && SelectedPageCount < Pages.Count;

    private bool CanClearSelection() => HasSelection;

    private async Task LoadDocumentAsync(DocumentInfo document, string filePath)
    {
        CurrentDocument = document;

        var pages = await _pdfService.GetPagesAsync(filePath);
        Pages.Clear();
        foreach (var page in pages)
        {
            Pages.Add(page);
        }

        AddRecentFile(filePath);
        IsDocumentLoaded = true;
        HasSelection = false;
        SelectedPageCount = 0;
        _lastSelectedPageNumber = null;
        OnPropertyChanged(nameof(IsHomeVisible));
        OnPropertyChanged(nameof(IsWorkspaceVisible));
        OnPropertyChanged(nameof(HasRecentFiles));
        OnPropertyChanged(nameof(HomeRecentFilesSubtitle));
        OnPropertyChanged(nameof(HomeDropHint));
        OnPropertyChanged(nameof(ShowRecentFilesEmptyState));
        OnPropertyChanged(nameof(HomeRecentFilesSummary));
        OnPropertyChanged(nameof(WorkspaceSubtitle));
        OnPropertyChanged(nameof(WorkspaceHint));
        OnPropertyChanged(nameof(IsDocumentModified));
        OnPropertyChanged(nameof(WorkspaceDocumentStatus));
        OnPropertyChanged(nameof(WorkspaceDocumentTitle));
        OnPropertyChanged(nameof(WorkspaceDocumentAuthor));
        RefreshCommandStates();
        StatusMessage = $"Loaded: {document.FileName} ({document.PageCount} pages)";
    }

    private void RefreshCommandStates()
    {
        (OpenMultipleFilesCommand as IRelayCommand)?.NotifyCanExecuteChanged();
        (SaveFileCommand as IRelayCommand)?.NotifyCanExecuteChanged();
        (SaveAsFileCommand as IRelayCommand)?.NotifyCanExecuteChanged();
        (ExportFileCommand as IRelayCommand)?.NotifyCanExecuteChanged();
        (CloseDocumentCommand as IRelayCommand)?.NotifyCanExecuteChanged();
        (SplitPdfCommand as IRelayCommand)?.NotifyCanExecuteChanged();
        (CompressPdfCommand as IRelayCommand)?.NotifyCanExecuteChanged();
        (RotatePageCommand as IRelayCommand)?.NotifyCanExecuteChanged();
        (DeletePageCommand as IRelayCommand)?.NotifyCanExecuteChanged();
        (ExtractPageCommand as IRelayCommand)?.NotifyCanExecuteChanged();
        (SelectAllPagesCommand as IRelayCommand)?.NotifyCanExecuteChanged();
        (ClearSelectionCommand as IRelayCommand)?.NotifyCanExecuteChanged();
    }

    private void AddRecentFile(string filePath)
    {
        RemoveRecentFile(filePath);
        RecentFiles.Insert(0, filePath);

        while (RecentFiles.Count > 8)
        {
            RecentFiles.RemoveAt(RecentFiles.Count - 1);
        }

        OnPropertyChanged(nameof(HasRecentFiles));
        OnPropertyChanged(nameof(HomeRecentFilesSubtitle));
        OnPropertyChanged(nameof(HomeDropHint));
        OnPropertyChanged(nameof(ShowRecentFilesEmptyState));
        OnPropertyChanged(nameof(HomeRecentFilesSummary));
    }

    private void RemoveRecentFile(string? filePath)
    {
        if (string.IsNullOrWhiteSpace(filePath))
        {
            return;
        }

        var existing = RecentFiles.FirstOrDefault(path => string.Equals(path, filePath, StringComparison.OrdinalIgnoreCase));
        if (existing != null)
        {
            RecentFiles.Remove(existing);
            OnPropertyChanged(nameof(HasRecentFiles));
            OnPropertyChanged(nameof(HomeRecentFilesSubtitle));
            OnPropertyChanged(nameof(HomeDropHint));
            OnPropertyChanged(nameof(ShowRecentFilesEmptyState));
            OnPropertyChanged(nameof(HomeRecentFilesSummary));
        }
    }
}
