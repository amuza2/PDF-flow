using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Input;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Media.Imaging;
using Avalonia.Platform.Storage;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PdfToolbox.Models;
using PdfToolbox.Services;
using PdfToolbox.Views;

namespace PdfToolbox.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    private readonly IPdfService _pdfService;
    private readonly LayerService _layerService = new();
    private readonly HistoryService _historyService = new();
    private IStorageProvider? _storageProvider;
    private Window? _ownerWindow;
    private int? _lastSelectedPageNumber;

    public LayerService LayerService => _layerService;
    public HistoryService HistoryService => _historyService;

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

    [ObservableProperty]
    private bool _isLoadingThumbnails;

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
            : "Click a page to select it. Ctrl+Click toggles multi-select. Shift+Click selects a range.";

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
    public ICommand BatchProcessingCommand { get; }
    public ICommand RotatePageCwCommand { get; }
    public ICommand RotatePageCcwCommand { get; }
    public ICommand RotatePage180Command { get; }
    public ICommand DeletePageCommand { get; }
    public ICommand ExtractPageCommand { get; }
    public ICommand SelectAllPagesCommand { get; }
    public ICommand ClearSelectionCommand { get; }
    public ICommand MovePageUpCommand { get; }
    public ICommand MovePageDownCommand { get; }
    public ICommand ZoomInCommand { get; }
    public ICommand ZoomOutCommand { get; }
    public ICommand EditMetadataCommand { get; }
    public ICommand AddWatermarkCommand { get; }
    public ICommand AddPageNumbersCommand { get; }
    public ICommand PasswordProtectCommand { get; }
    public ICommand ShowAboutCommand { get; }
    public ICommand ShowKeyboardShortcutsCommand { get; }
    public ICommand ImagesToPdfCommand { get; }
    public ICommand UnlockPdfCommand { get; }
    public ICommand StampPagesCommand { get; }
    public ICommand AddHeaderFooterCommand { get; }
    public ICommand SplitAllPagesCommand { get; }
    public ICommand OcrCommand { get; }
    public ICommand BookmarkEditorCommand { get; }
    public ICommand DocumentCleanupCommand { get; }
    public ICommand UndoCommand { get; }
    public ICommand RedoCommand { get; }
    public ICommand ToggleLayerVisibilityCommand { get; }
    public ICommand RemoveLayerCommand { get; }
    public ICommand MoveLayerUpCommand { get; }
    public ICommand MoveLayerDownCommand { get; }
    public ICommand PreviewPageCommand { get; }

    // Keep old name for backward compatibility in XAML bindings
    public ICommand RotatePageCommand => RotatePageCwCommand;

    public MainWindowViewModel() : this(new PdfService())
    {
    }

    public MainWindowViewModel(IPdfService pdfService)
    {
        _pdfService = pdfService;

        OpenFileCommand = new AsyncRelayCommand(OpenFileAsync);
        OpenMultipleFilesCommand = new AsyncRelayCommand(OpenMultipleFilesAsync, CanOpenMultipleFiles);
        SaveFileCommand = new AsyncRelayCommand(SaveFileAsync, CanSaveFile);
        SaveAsFileCommand = new AsyncRelayCommand(SaveAsFileAsync, CanSaveAsFile);
        ExportFileCommand = new AsyncRelayCommand(ExportFileAsync, CanExportFile);
        CloseDocumentCommand = new AsyncRelayCommand(CloseDocumentAsync, CanCloseDocument);
        ExitApplicationCommand = new RelayCommand(ExitApplication);
        MergePdfsCommand = new AsyncRelayCommand(MergePdfsAsync);
        SplitPdfCommand = new AsyncRelayCommand(SplitPdfAsync, CanSplitPdf);
        CompressPdfCommand = new AsyncRelayCommand(CompressPdfAsync, CanCompressPdf);
        BatchProcessingCommand = new AsyncRelayCommand(BatchProcessingAsync);
        RotatePageCwCommand = new AsyncRelayCommand(() => RotateSelectedAsync(90), CanRotatePage);
        RotatePageCcwCommand = new AsyncRelayCommand(() => RotateSelectedAsync(-90), CanRotatePage);
        RotatePage180Command = new AsyncRelayCommand(() => RotateSelectedAsync(180), CanRotatePage);
        DeletePageCommand = new AsyncRelayCommand(DeletePageAsync, CanDeletePage);
        ExtractPageCommand = new AsyncRelayCommand(ExtractPageAsync, CanExtractPage);
        SelectAllPagesCommand = new RelayCommand(SelectAllPages, CanSelectAllPages);
        ClearSelectionCommand = new RelayCommand(ClearSelection, CanClearSelection);
        MovePageUpCommand = new AsyncRelayCommand(MovePageUpAsync, CanMovePageUp);
        MovePageDownCommand = new AsyncRelayCommand(MovePageDownAsync, CanMovePageDown);
        ZoomInCommand = new RelayCommand(ZoomIn);
        ZoomOutCommand = new RelayCommand(ZoomOut);
        EditMetadataCommand = new AsyncRelayCommand(EditMetadataAsync, CanEditMetadata);
        AddWatermarkCommand = new AsyncRelayCommand(AddWatermarkAsync, CanAddWatermark);
        AddPageNumbersCommand = new AsyncRelayCommand(AddPageNumbersAsync, CanAddPageNumbers);
        PasswordProtectCommand = new AsyncRelayCommand(PasswordProtectAsync, CanPasswordProtect);
        ShowAboutCommand = new AsyncRelayCommand(ShowAboutAsync);
        ShowKeyboardShortcutsCommand = new AsyncRelayCommand(ShowKeyboardShortcutsAsync);
        ImagesToPdfCommand = new AsyncRelayCommand(ImagesToPdfAsync);
        UnlockPdfCommand = new AsyncRelayCommand(UnlockPdfAsync, CanUnlockPdf);
        StampPagesCommand = new AsyncRelayCommand(StampPagesAsync, CanStampPages);
        AddHeaderFooterCommand = new AsyncRelayCommand(AddHeaderFooterAsync, CanAddHeaderFooter);
        SplitAllPagesCommand = new AsyncRelayCommand(SplitAllPagesAsync, CanSplitAllPages);
        OcrCommand = new AsyncRelayCommand(OcrAsync, CanOcr);
        BookmarkEditorCommand = new AsyncRelayCommand(BookmarkEditorAsync, CanBookmarkEditor);
        DocumentCleanupCommand = new AsyncRelayCommand(DocumentCleanupAsync, CanDocumentCleanup);
        UndoCommand = new AsyncRelayCommand(UndoAsync, () => _historyService.CanUndo);
        RedoCommand = new AsyncRelayCommand(RedoAsync, () => _historyService.CanRedo);
        ToggleLayerVisibilityCommand = new RelayCommand<string>(ToggleLayerVisibility);
        RemoveLayerCommand = new AsyncRelayCommand<string>(RemoveLayerAsync);
        MoveLayerUpCommand = new RelayCommand<string>(id => _layerService.MoveLayerUp(id!));
        MoveLayerDownCommand = new RelayCommand<string>(id => _layerService.MoveLayerDown(id!));
        PreviewPageCommand = new AsyncRelayCommand<PageInfo>(PreviewPageAsync);

        _historyService.PropertyChanged += (_, e) =>
        {
            if (e.PropertyName is nameof(HistoryService.CanUndo) or nameof(HistoryService.CanRedo))
                RefreshCommandStates();
        };
        _layerService.LayersChanged += async (_, _) => await RefreshThumbnailsWithLayersAsync();
    }

    public void SetStorageProvider(IStorageProvider storageProvider)
    {
        _storageProvider = storageProvider;
        RefreshCommandStates();
    }

    public void SetOwnerWindow(Window window)
    {
        _ownerWindow = window;
    }

    // ── Zoom ─────────────────────────────────────────────────

    private void ZoomIn()
    {
        if (ZoomLevel < 400) ZoomLevel = Math.Min(ZoomLevel + 25, 400);
    }

    private void ZoomOut()
    {
        if (ZoomLevel > 25) ZoomLevel = Math.Max(ZoomLevel - 25, 25);
    }

    // ── File Operations ──────────────────────────────────────

    private async Task OpenFileAsync()
    {
        if (_storageProvider == null) { StatusMessage = "Error: Storage provider not initialized"; return; }

        // Check for unsaved changes before opening new document
        if (!await PromptSaveChangesAsync())
            return; // User cancelled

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
                StatusMessage = "Opening document...";
                var document = await _pdfService.OpenDocumentAsync(files[0].Path.LocalPath);
                if (document != null)
                    await LoadDocumentAsync(document, files[0].Path.LocalPath);
                else
                    StatusMessage = "Error: Could not open PDF file";
            }
        }
        catch (Exception ex) { StatusMessage = $"Error: {ex.Message}"; }
    }

    private async Task OpenMultipleFilesAsync()
    {
        if (_storageProvider == null) { StatusMessage = "Error: Storage provider not initialized"; return; }

        try
        {
            var files = await _storageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
            {
                Title = "Open Multiple PDF Files",
                AllowMultiple = true,
                FileTypeFilter = new[] { new FilePickerFileType("PDF Files") { Patterns = new[] { "*.pdf" } } }
            });

            var validPaths = files
                .Select(f => f.Path.LocalPath)
                .Where(p => !string.IsNullOrWhiteSpace(p) && File.Exists(p) && string.Equals(Path.GetExtension(p), ".pdf", StringComparison.OrdinalIgnoreCase))
                .ToList();

            if (validPaths.Count == 0) { StatusMessage = "No supported PDF files were selected"; return; }

            await OpenFilePathAsync(validPaths[0]);
            foreach (var path in validPaths.Skip(1))
                AddRecentFile(path);

            if (validPaths.Count > 1)
                StatusMessage = $"Loaded 1 of {validPaths.Count} selected PDFs";
        }
        catch (Exception ex) { StatusMessage = $"Error opening multiple files: {ex.Message}"; }
    }

    private bool CanOpenMultipleFiles() => _storageProvider != null;

    private async Task SaveFileAsync()
    {
        // Save always prompts for a new file location to protect the original
        await SaveAsFileAsync();
    }

    private bool CanSaveFile() => IsDocumentLoaded && CurrentDocument?.IsModified == true;

    private async Task SaveAsFileAsync()
    {
        if (_storageProvider == null || CurrentDocument == null) return;
        try
        {
            var file = await _storageProvider.SaveFilePickerAsync(new FilePickerSaveOptions
            {
                Title = "Save PDF As",
                SuggestedFileName = CurrentDocument.FileName,
                FileTypeChoices = new[] { new FilePickerFileType("PDF Files") { Patterns = new[] { "*.pdf" } } },
                DefaultExtension = "pdf"
            });
            if (file?.Path is null) return;

            var savePath = file.Path.LocalPath;

            // Apply visible layers to the output
            var visibleLayers = _layerService.Layers.Where(l => l.IsVisible).ToList();
            bool success;
            if (visibleLayers.Count > 0)
            {
                success = await _pdfService.ApplyLayersAsync(CurrentDocument.WorkingFilePath, savePath, visibleLayers);
            }
            else
            {
                success = await _pdfService.SaveDocumentAsync(CurrentDocument.WorkingFilePath, savePath);
            }

            if (!success) { StatusMessage = "Error: Could not save document"; return; }

            // Update both FilePath (original) and WorkingFilePath (temp copy)
            CurrentDocument.FilePath = savePath;
            CurrentDocument.FileName = Path.GetFileName(savePath);
            CurrentDocument.ModifiedDate = DateTime.Now;
            CurrentDocument.IsModified = false;

            // Create new working copy from saved file
            var oldWorkingFile = CurrentDocument.WorkingFilePath;
            var tempFileName = $"pdftoolbox_{Guid.NewGuid():N}.pdf";
            var newWorkingPath = Path.Combine(Path.GetTempPath(), tempFileName);
            File.Copy(savePath, newWorkingPath, overwrite: true);
            CurrentDocument.WorkingFilePath = newWorkingPath;

            // Clean up old working file
            try { if (File.Exists(oldWorkingFile)) File.Delete(oldWorkingFile); } catch { }

            OnPropertyChanged(nameof(IsDocumentModified));
            OnPropertyChanged(nameof(WorkspaceDocumentStatus));
            RefreshCommandStates();
            AddRecentFile(savePath);
            StatusMessage = $"Saved: {CurrentDocument.FileName}";
        }
        catch (Exception ex) { StatusMessage = $"Error: {ex.Message}"; }
    }

    private bool CanSaveAsFile() => IsDocumentLoaded;

    private async Task CloseDocumentAsync()
    {
        if (CurrentDocument?.IsModified == true && _ownerWindow != null)
        {
            var dialog = new ConfirmationDialog(
                "Unsaved Changes",
                "This document has unsaved changes. Are you sure you want to close it?",
                "Close Without Saving");
            var confirmed = await dialog.ShowDialog<bool?>(_ownerWindow);
            if (confirmed != true) return;
        }

        // Clean up temporary working file
        if (CurrentDocument != null && !string.IsNullOrEmpty(CurrentDocument.WorkingFilePath))
        {
            try
            {
                if (File.Exists(CurrentDocument.WorkingFilePath))
                    File.Delete(CurrentDocument.WorkingFilePath);
            }
            catch { /* Ignore cleanup errors */ }
        }

        CurrentDocument = null;
        Pages.Clear();
        IsDocumentLoaded = false;
        _lastSelectedPageNumber = null;
        HasSelection = false;
        SelectedPageCount = 0;
        NotifyAllStateProperties();
        RefreshCommandStates();
        StatusMessage = "Ready";
    }

    private bool CanCloseDocument() => IsDocumentLoaded;

    private void ExitApplication()
    {
        if (Application.Current?.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime lifetime)
            lifetime.Shutdown();
    }

    public async Task<bool> CanCloseWindowAsync()
    {
        if (CurrentDocument?.IsModified != true || _ownerWindow == null) return true;

        var dialog = new ConfirmationDialog(
            "Unsaved Changes",
            "This document has unsaved changes. Are you sure you want to exit?",
            "Exit Without Saving");
        var confirmed = await dialog.ShowDialog<bool?>(_ownerWindow);
        return confirmed == true;
    }

    private async Task ShowAboutAsync()
    {
        if (_ownerWindow == null) return;
        var dialog = new AboutDialog();
        await dialog.ShowDialog(_ownerWindow);
    }

    private async Task ShowKeyboardShortcutsAsync()
    {
        if (_ownerWindow == null) return;
        var dialog = new KeyboardShortcutsDialog();
        await dialog.ShowDialog(_ownerWindow);
    }

    // ── Dialog Launchers ─────────────────────────────────────

    private async Task BatchProcessingAsync()
    {
        if (_ownerWindow == null) return;

        var vm = new BatchProcessingViewModel(_pdfService);
        var dialog = new BatchProcessingDialog(vm);
        await dialog.ShowDialog(_ownerWindow);
    }

    private async Task MergePdfsAsync()
    {
        if (_ownerWindow == null) return;

        var vm = new MergeViewModel(_pdfService);
        var dialog = new MergeWindow(vm);
        var result = await dialog.ShowDialog<string?>(_ownerWindow);

        if (!string.IsNullOrEmpty(result))
        {
            StatusMessage = "Opening merged document...";
            await OpenFilePathAsync(result);
        }
    }

    private async Task SplitPdfAsync()
    {
        if (_ownerWindow == null || CurrentDocument == null) return;

        var vm = new SplitViewModel(_pdfService, CurrentDocument.FilePath, CurrentDocument.PageCount);
        var dialog = new SplitDialog(vm);
        var result = await dialog.ShowDialog<List<string>?>(_ownerWindow);

        if (result != null && result.Count > 0)
            StatusMessage = $"Split into {result.Count} file(s) successfully";
    }

    private bool CanSplitPdf() => IsDocumentLoaded;

    private async Task CompressPdfAsync()
    {
        if (_ownerWindow == null || CurrentDocument == null) return;

        var vm = new CompressViewModel(_pdfService, CurrentDocument.FilePath, CurrentDocument.FileSize);
        var dialog = new CompressDialog(vm);
        var result = await dialog.ShowDialog<string?>(_ownerWindow);

        if (!string.IsNullOrEmpty(result))
            StatusMessage = "Compression completed successfully";
    }

    private bool CanCompressPdf() => IsDocumentLoaded;

    private async Task ExportFileAsync()
    {
        if (_ownerWindow == null || CurrentDocument == null) return;

        string exportSourcePath = CurrentDocument.FilePath;
        string? tempLayeredPath = null;

        try
        {
            // Apply visible layers to a temp file for export
            var visibleLayers = _layerService.Layers.Where(l => l.IsVisible).ToList();
            if (visibleLayers.Count > 0)
            {
                tempLayeredPath = Path.Combine(Path.GetTempPath(), $"pdftoolbox_export_{Guid.NewGuid():N}.pdf");
                var layerSuccess = await _pdfService.ApplyLayersAsync(CurrentDocument.FilePath, tempLayeredPath, visibleLayers);
                if (layerSuccess)
                {
                    exportSourcePath = tempLayeredPath;
                    StatusMessage = "Layers applied for export...";
                }
            }

            var selectedPages = Pages.Where(p => p.IsSelected).Select(p => p.OriginalPageNumber).ToList();
            var vm = new ExportViewModel(_pdfService, exportSourcePath, CurrentDocument.PageCount, selectedPages);
            var dialog = new ExportDialog(vm);
            var result = await dialog.ShowDialog<string?>(_ownerWindow);

            if (!string.IsNullOrEmpty(result))
                StatusMessage = "Export completed successfully";
        }
        finally
        {
            // Cleanup temp file
            if (tempLayeredPath != null && File.Exists(tempLayeredPath))
            {
                try { File.Delete(tempLayeredPath); } catch { }
            }
        }
    }

    private bool CanExportFile() => IsDocumentLoaded;

    private async Task EditMetadataAsync()
    {
        if (_ownerWindow == null || CurrentDocument == null) return;

        var vm = new MetadataViewModel(_pdfService, CurrentDocument.FilePath,
            CurrentDocument.Title, CurrentDocument.Author, CurrentDocument.Subject, CurrentDocument.Keywords);
        var dialog = new MetadataDialog(vm);
        var result = await dialog.ShowDialog<bool?>(_ownerWindow);

        if (result == true)
        {
            CurrentDocument.Title = vm.Title;
            CurrentDocument.Author = vm.Author;
            CurrentDocument.Subject = vm.Subject;
            CurrentDocument.Keywords = vm.Keywords;
            CurrentDocument.IsModified = true;
            NotifyDocumentPropertiesChanged();
            RefreshCommandStates();
            StatusMessage = "Metadata updated successfully";
        }
    }

    private bool CanEditMetadata() => IsDocumentLoaded;

    private async Task AddWatermarkAsync()
    {
        if (_ownerWindow == null || CurrentDocument == null) return;

        var filePath = CurrentDocument.FilePath;
        var selectedPages = Pages.Where(p => p.IsSelected).Select(p => p.PageNumber).ToList();
        var vm = new WatermarkViewModel(_pdfService, filePath, selectedPages);
        var dialog = new WatermarkDialog(vm);
        var result = await dialog.ShowDialog<string?>(_ownerWindow);

        if (!string.IsNullOrEmpty(result) && vm.ResultLayer != null)
        {
            _layerService.AddLayer(vm.ResultLayer);
            StatusMessage = $"Watermark layer added: {vm.ResultLayer.Name}";
        }
    }

    private bool CanAddWatermark() => IsDocumentLoaded;

    private async Task AddPageNumbersAsync()
    {
        if (_ownerWindow == null || CurrentDocument == null) return;

        var vm = new PageNumbersViewModel(_pdfService, CurrentDocument.FilePath);
        var dialog = new PageNumbersDialog(vm);
        var result = await dialog.ShowDialog<string?>(_ownerWindow);

        if (!string.IsNullOrEmpty(result) && vm.ResultLayer != null)
        {
            _layerService.AddLayer(vm.ResultLayer);
            StatusMessage = $"Page numbers layer added: {vm.ResultLayer.Name}";
        }
    }

    private bool CanAddPageNumbers() => IsDocumentLoaded;

    private async Task PasswordProtectAsync()
    {
        if (_ownerWindow == null || CurrentDocument == null) return;

        var vm = new PasswordViewModel(_pdfService, CurrentDocument.FilePath);
        var dialog = new PasswordDialog(vm);
        var result = await dialog.ShowDialog<string?>(_ownerWindow);

        if (!string.IsNullOrEmpty(result))
            StatusMessage = "Password protection applied successfully";
    }

    private bool CanPasswordProtect() => IsDocumentLoaded;

    private async Task ImagesToPdfAsync()
    {
        if (_ownerWindow == null) return;

        var vm = new ImagesToPdfViewModel(_pdfService);
        var dialog = new ImagesToPdfDialog(vm);
        var result = await dialog.ShowDialog<string?>(_ownerWindow);

        if (!string.IsNullOrEmpty(result))
        {
            StatusMessage = "Opening created PDF...";
            await OpenFilePathAsync(result);
        }
    }

    private async Task UnlockPdfAsync()
    {
        if (_ownerWindow == null || CurrentDocument == null) return;

        var vm = new UnlockPdfViewModel(_pdfService, CurrentDocument.FilePath);
        var dialog = new UnlockPdfDialog(vm);
        var result = await dialog.ShowDialog<string?>(_ownerWindow);

        if (!string.IsNullOrEmpty(result))
            StatusMessage = "PDF unlocked successfully";
    }

    private bool CanUnlockPdf() => IsDocumentLoaded;

    private async Task StampPagesAsync()
    {
        if (_ownerWindow == null || CurrentDocument == null) return;

        var vm = new StampViewModel(_pdfService, CurrentDocument.FilePath);
        var dialog = new StampDialog(vm);
        var result = await dialog.ShowDialog<string?>(_ownerWindow);

        if (!string.IsNullOrEmpty(result) && vm.ResultLayer != null)
        {
            _layerService.AddLayer(vm.ResultLayer);
            StatusMessage = $"Stamp layer added: {vm.ResultLayer.Name}";
        }
    }

    private bool CanStampPages() => IsDocumentLoaded;

    private async Task AddHeaderFooterAsync()
    {
        if (_ownerWindow == null || CurrentDocument == null) return;

        var vm = new HeaderFooterViewModel(_pdfService, CurrentDocument.FilePath);
        var dialog = new HeaderFooterDialog(vm);
        var result = await dialog.ShowDialog<string?>(_ownerWindow);

        if (!string.IsNullOrEmpty(result) && vm.ResultLayer != null)
        {
            _layerService.AddLayer(vm.ResultLayer);
            StatusMessage = $"Layer added: {vm.ResultLayer.Name}";
        }
    }

    private bool CanAddHeaderFooter() => IsDocumentLoaded;

    private async Task OcrAsync()
    {
        if (_ownerWindow == null || CurrentDocument == null) return;

        var ocrService = new OcrService(_pdfService);
        var vm = new OcrViewModel(ocrService, CurrentDocument.FilePath);
        var dialog = new OcrDialog(vm);
        await dialog.ShowDialog(_ownerWindow);
    }

    private bool CanOcr() => IsDocumentLoaded;

    private async Task BookmarkEditorAsync()
    {
        if (_ownerWindow == null || CurrentDocument == null) return;

        var vm = new BookmarkEditorViewModel(_pdfService, CurrentDocument.FilePath, CurrentDocument.PageCount);
        var dialog = new BookmarkEditorDialog(vm);
        await dialog.ShowDialog(_ownerWindow);
    }

    private bool CanBookmarkEditor() => IsDocumentLoaded;

    private async Task DocumentCleanupAsync()
    {
        if (_ownerWindow == null || CurrentDocument == null) return;

        var cleanupService = new DocumentCleanupService(_pdfService);
        var vm = new DocumentCleanupViewModel(cleanupService, CurrentDocument.FilePath);
        var dialog = new DocumentCleanupDialog(vm);
        await dialog.ShowDialog(_ownerWindow);
    }

    private bool CanDocumentCleanup() => IsDocumentLoaded;

    private async Task SplitAllPagesAsync()
    {
        if (_ownerWindow == null || CurrentDocument == null) return;

        var folderResult = await _ownerWindow.StorageProvider.OpenFolderPickerAsync(
            new FolderPickerOpenOptions { Title = "Select Output Folder" });

        if (folderResult.Count == 0) return;

        var outputFolder = folderResult[0].Path.LocalPath;
        StatusMessage = "Splitting all pages...";

        var results = await _pdfService.SplitAllPagesAsync(
            CurrentDocument.FilePath, outputFolder, "{original}_page_{n}");

        if (results.Count > 0)
            StatusMessage = $"Split into {results.Count} file(s) successfully";
        else
            StatusMessage = "Error: Split failed";
    }

    private bool CanSplitAllPages() => IsDocumentLoaded;

    private async Task ExtractPageAsync()
    {
        if (_ownerWindow == null || CurrentDocument == null || !HasSelection) return;

        var selectedPages = Pages.Where(p => p.IsSelected).Select(p => p.PageNumber).ToList();
        var vm = new ExtractViewModel(_pdfService, CurrentDocument.FilePath, selectedPages);
        var dialog = new ExtractDialog(vm);
        var result = await dialog.ShowDialog<string?>(_ownerWindow);

        if (!string.IsNullOrEmpty(result))
        {
            if (vm.RemoveFromOriginal)
            {
                var pages = await _pdfService.GetPagesAsync(CurrentDocument.FilePath);
                Pages.Clear();
                foreach (var page in pages)
                {
                    page.OriginalPageNumber = page.PageNumber;
                    Pages.Add(page);
                }
                CurrentDocument.PageCount = Pages.Count;
                CurrentDocument.IsModified = true;
                NotifyDocumentPropertiesChanged();
                await LoadThumbnailsAsync();
            }
            StatusMessage = $"Extracted {selectedPages.Count} page(s) successfully";
        }
    }

    private bool CanExtractPage() => HasSelection;

    // ── Page Operations ──────────────────────────────────────

    private async Task RotateSelectedAsync(int degrees)
    {
        if (CurrentDocument == null) return;

        try
        {
            var selectedPages = Pages.Where(p => p.IsSelected).ToList();
            if (selectedPages.Count == 0) return;

            PushHistorySnapshot(HistoryActionType.PageRotated, $"Rotate {selectedPages.Count} page(s) {degrees}°");
            StatusMessage = $"Rotating {selectedPages.Count} page(s)...";

            foreach (var page in selectedPages)
            {
                await _pdfService.RotatePageAsync(CurrentDocument.WorkingFilePath, page.PageNumber, degrees);
                page.Rotation = ((page.Rotation + degrees) % 360 + 360) % 360;
            }

            CurrentDocument.IsModified = true;
            OnPropertyChanged(nameof(IsDocumentModified));
            OnPropertyChanged(nameof(WorkspaceDocumentStatus));
            RefreshCommandStates();

            await LoadThumbnailsForPagesAsync(selectedPages.Select(p => p.PageNumber).ToList());
            StatusMessage = $"Rotated {selectedPages.Count} page(s) by {degrees}°";
        }
        catch (Exception ex) { StatusMessage = $"Error rotating: {ex.Message}"; }
    }

    private bool CanRotatePage() => HasSelection;

    private async Task DeletePageAsync()
    {
        if (CurrentDocument == null) return;

        var selectedPages = Pages.Where(p => p.IsSelected).OrderByDescending(p => p.PageNumber).ToList();
        if (selectedPages.Count == 0) return;

        if (Pages.Count - selectedPages.Count < 1)
        {
            StatusMessage = "Error: Cannot delete all pages";
            return;
        }

        if (_ownerWindow != null)
        {
            var dialog = new ConfirmationDialog(
                $"Delete {selectedPages.Count} page(s)?",
                "This action cannot be undone. The pages will be permanently removed from the document.",
                "Delete");
            var confirmed = await dialog.ShowDialog<bool?>(_ownerWindow);
            if (confirmed != true) return;
        }

        try
        {
            PushHistorySnapshot(HistoryActionType.PageDeleted, $"Delete {selectedPages.Count} page(s)");
            StatusMessage = $"Deleting {selectedPages.Count} page(s)...";

            foreach (var page in selectedPages)
            {
                await _pdfService.DeletePageAsync(CurrentDocument.WorkingFilePath, page.PageNumber);
                Pages.Remove(page);
            }

            for (int i = 0; i < Pages.Count; i++)
                Pages[i].PageNumber = i + 1;

            CurrentDocument.PageCount = Pages.Count;
            CurrentDocument.IsModified = true;
            OnPropertyChanged(nameof(IsDocumentModified));
            OnPropertyChanged(nameof(WorkspaceDocumentStatus));

            HasSelection = false;
            SelectedPageCount = 0;
            RefreshCommandStates();
            StatusMessage = $"Deleted {selectedPages.Count} page(s)";
        }
        catch (Exception ex) { StatusMessage = $"Error deleting: {ex.Message}"; }
    }

    private bool CanDeletePage() => HasSelection;

    // ── Page Reorder ─────────────────────────────────────────

    public async Task MovePageUpAsync()
    {
        var selected = Pages.FirstOrDefault(p => p.IsSelected);
        if (selected == null) return;
        var index = Pages.IndexOf(selected);
        if (index <= 0) return;

        PushHistorySnapshot(HistoryActionType.PagesReordered, "Move page up");
        Pages.Move(index, index - 1);
        RenumberAndMarkModified();
        await ApplyReorderAsync();
    }

    private bool CanMovePageUp()
    {
        var selected = Pages.FirstOrDefault(p => p.IsSelected);
        return selected != null && Pages.IndexOf(selected) > 0;
    }

    public async Task MovePageDownAsync()
    {
        var selected = Pages.FirstOrDefault(p => p.IsSelected);
        if (selected == null) return;
        var index = Pages.IndexOf(selected);
        if (index >= Pages.Count - 1) return;

        PushHistorySnapshot(HistoryActionType.PagesReordered, "Move page down");
        Pages.Move(index, index + 1);
        RenumberAndMarkModified();
        await ApplyReorderAsync();
    }

    private bool CanMovePageDown()
    {
        var selected = Pages.FirstOrDefault(p => p.IsSelected);
        return selected != null && Pages.IndexOf(selected) < Pages.Count - 1;
    }

    public async Task ApplyReorderAsync()
    {
        if (CurrentDocument == null) return;

        var newOrder = Pages.Select(p => p.OriginalPageNumber).ToList();
        var success = await _pdfService.ReorderPagesAsync(CurrentDocument.WorkingFilePath, newOrder);
        if (success)
        {
            for (int i = 0; i < Pages.Count; i++)
            {
                Pages[i].OriginalPageNumber = i + 1;
                Pages[i].PageNumber = i + 1;
            }
            StatusMessage = "Pages reordered";
        }
    }

    private void RenumberAndMarkModified()
    {
        for (int i = 0; i < Pages.Count; i++)
            Pages[i].PageNumber = i + 1;

        if (CurrentDocument != null)
            CurrentDocument.IsModified = true;

        OnPropertyChanged(nameof(IsDocumentModified));
        OnPropertyChanged(nameof(WorkspaceDocumentStatus));
        RefreshCommandStates();
        StatusMessage = "Page order changed (unsaved)";
    }

    public async Task MovePageByDragAsync(int fromIndex, int toIndex)
    {
        if (fromIndex < 0 || fromIndex >= Pages.Count || toIndex < 0 || toIndex >= Pages.Count || fromIndex == toIndex)
            return;

        PushHistorySnapshot(HistoryActionType.PagesReordered, $"Move page {fromIndex + 1} to position {toIndex + 1}");
        Pages.Move(fromIndex, toIndex);
        RenumberAndMarkModified();
        await ApplyReorderAsync();
    }

    // ── Preview ──────────────────────────────────────────────

    private async Task PreviewPageAsync(PageInfo? page)
    {
        if (_ownerWindow == null || CurrentDocument == null || page == null) return;

        try
        {
            // Get visible layers for preview
            var visibleLayers = _layerService.Layers.Where(l => l.IsVisible).ToList();

            var vm = new PreviewViewModel(_pdfService, CurrentDocument.WorkingFilePath, page.PageNumber, CurrentDocument.PageCount, visibleLayers);
            var dialog = new PreviewDialog(vm);
            await dialog.ShowDialog(_ownerWindow);
        }
        catch (Exception ex)
        {
            StatusMessage = $"Preview error: {ex.Message}";
        }
    }

    // ── Selection ────────────────────────────────────────────

    public void TogglePageSelection(PageInfo? page)
    {
        if (page == null) return;
        page.IsSelected = !page.IsSelected;
        _lastSelectedPageNumber = page.PageNumber;
        UpdateSelectionState();
    }

    public void SelectPageRange(PageInfo? page)
    {
        if (page == null) return;

        if (_lastSelectedPageNumber == null)
        {
            SelectPage(page);
            return;
        }

        var fromIndex = _lastSelectedPageNumber.Value - 1;
        var toIndex = page.PageNumber - 1;
        var start = Math.Min(fromIndex, toIndex);
        var end = Math.Max(fromIndex, toIndex);

        for (int i = 0; i < Pages.Count; i++)
            Pages[i].IsSelected = i >= start && i <= end;

        _lastSelectedPageNumber = page.PageNumber;
        UpdateSelectionState();
    }

    public void SelectAllPages()
    {
        if (Pages.Count == 0) return;
        foreach (var page in Pages)
            page.IsSelected = true;
        _lastSelectedPageNumber = Pages.LastOrDefault()?.PageNumber;
        UpdateSelectionState();
    }

    public void ClearSelection()
    {
        if (Pages.Count == 0) return;
        foreach (var page in Pages)
            page.IsSelected = false;
        _lastSelectedPageNumber = null;
        UpdateSelectionState();
    }

    public void SelectPage(PageInfo? page)
    {
        if (page == null) return;
        foreach (var p in Pages)
            p.IsSelected = false;
        page.IsSelected = true;
        _lastSelectedPageNumber = page.PageNumber;
        UpdateSelectionState();
    }

    public void DeselectAllPages()
    {
        foreach (var p in Pages)
            p.IsSelected = false;
        _lastSelectedPageNumber = null;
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

    // ── Document Loading ─────────────────────────────────────

    private async Task<bool> PromptSaveChangesAsync()
    {
        if (CurrentDocument == null || !CurrentDocument.IsModified)
            return true; // No unsaved changes, proceed

        if (_ownerWindow == null)
            return true; // Can't show dialog, proceed anyway

        var dialog = new Views.MessageBoxView
        {
            Title = "Unsaved Changes",
            Message = $"Do you want to save changes to '{CurrentDocument.FileName}'?",
            Buttons = Views.MessageBoxButtons.SaveDontSaveCancel
        };

        var result = await dialog.ShowDialog<Views.MessageBoxResult>(_ownerWindow);

        switch (result)
        {
            case Views.MessageBoxResult.Save:
                await SaveFileAsync();
                return !CurrentDocument.IsModified; // Only proceed if save succeeded
            case Views.MessageBoxResult.DontSave:
                return true; // Discard changes and proceed
            case Views.MessageBoxResult.Cancel:
            default:
                return false; // Cancel operation
        }
    }

    public async Task OpenRecentFileAsync(string filePath)
    {
        // Check for unsaved changes before opening new document
        if (!await PromptSaveChangesAsync())
            return; // User cancelled

        if (string.IsNullOrWhiteSpace(filePath) || !File.Exists(filePath))
        {
            StatusMessage = "Recent file not found";
            RemoveRecentFile(filePath);
            return;
        }

        var document = await _pdfService.OpenDocumentAsync(filePath);
        if (document == null) { StatusMessage = "Error: Could not open recent PDF file"; return; }
        await LoadDocumentAsync(document, filePath);
    }

    public async Task OpenFilePathAsync(string filePath)
    {
        // Check for unsaved changes before opening new document
        if (!await PromptSaveChangesAsync())
            return; // User cancelled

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

        StatusMessage = "Opening document...";
        var document = await _pdfService.OpenDocumentAsync(filePath);
        if (document == null) { StatusMessage = "Error: Could not open dropped PDF file"; return; }
        await LoadDocumentAsync(document, filePath);
    }

    private async Task LoadDocumentAsync(DocumentInfo document, string filePath)
    {
        // Clean up previous working file if exists
        if (CurrentDocument != null && !string.IsNullOrEmpty(CurrentDocument.WorkingFilePath))
        {
            try
            {
                if (File.Exists(CurrentDocument.WorkingFilePath))
                    File.Delete(CurrentDocument.WorkingFilePath);
            }
            catch { /* Ignore cleanup errors */ }
        }

        // Create a temporary working copy to avoid modifying the original file
        var tempFileName = $"pdftoolbox_{Guid.NewGuid():N}.pdf";
        var tempFilePath = Path.Combine(Path.GetTempPath(), tempFileName);
        
        try
        {
            File.Copy(filePath, tempFilePath, overwrite: true);
            document.WorkingFilePath = tempFilePath;
        }
        catch (Exception ex)
        {
            StatusMessage = $"Error creating working copy: {ex.Message}";
            return;
        }

        CurrentDocument = document;

        var pages = await _pdfService.GetPagesAsync(tempFilePath);
        
        // Clear Pages collection BEFORE clearing layers to prevent RefreshThumbnailsWithLayersAsync
        // from trying to render thumbnails with mismatched document/pages
        Pages.Clear();

        // Clear layers and history for the new document
        _layerService.Clear();
        _historyService.Clear();

        foreach (var page in pages)
        {
            page.OriginalPageNumber = page.PageNumber;
            Pages.Add(page);
        }

        // Save initial state as first history entry
        PushHistorySnapshot(HistoryActionType.DocumentOpened, "Document opened");

        AddRecentFile(filePath);
        IsDocumentLoaded = true;
        HasSelection = false;
        SelectedPageCount = 0;
        _lastSelectedPageNumber = null;
        NotifyAllStateProperties();
        RefreshCommandStates();
        StatusMessage = $"Loaded: {document.FileName} ({document.PageCount} pages)";

        await LoadThumbnailsAsync();
    }

    // ── Thumbnails ───────────────────────────────────────────

    private async Task LoadThumbnailsAsync()
    {
        if (CurrentDocument == null) return;

        IsLoadingThumbnails = true;
        try
        {
            for (int i = 0; i < Pages.Count; i++)
            {
                var thumbBytes = await _pdfService.RenderPageThumbnailAsync(CurrentDocument.WorkingFilePath, i + 1, 200, 280);
                if (thumbBytes != null)
                {
                    Pages[i].ThumbnailData = thumbBytes;
                }
            }
        }
        catch (Exception ex)
        {
            StatusMessage = $"Thumbnail loading failed: {ex.Message}";
        }
        finally
        {
            IsLoadingThumbnails = false;
        }
    }

    private async Task LoadThumbnailsForPagesAsync(List<int> pageNumbers)
    {
        if (CurrentDocument == null) return;
        try
        {
            foreach (var pn in pageNumbers)
            {
                var page = Pages.FirstOrDefault(p => p.PageNumber == pn);
                if (page == null) continue;
                var thumbBytes = await _pdfService.RenderPageThumbnailAsync(CurrentDocument.WorkingFilePath, pn, 200, 280);
                if (thumbBytes != null)
                    page.ThumbnailData = thumbBytes;
            }
        }
        catch (Exception ex)
        {
            StatusMessage = $"Thumbnail refresh failed: {ex.Message}";
        }
    }

    // ── Recent Files ─────────────────────────────────────────

    public void ClearRecentFiles()
    {
        RecentFiles.Clear();
        NotifyRecentFilesProperties();
        OnPropertyChanged(nameof(WorkspaceSubtitle));
        OnPropertyChanged(nameof(WorkspaceHint));
        RefreshCommandStates();
        StatusMessage = "Recent files cleared";
    }

    private void AddRecentFile(string filePath)
    {
        RemoveRecentFile(filePath);
        RecentFiles.Insert(0, filePath);
        while (RecentFiles.Count > 8)
            RecentFiles.RemoveAt(RecentFiles.Count - 1);
        NotifyRecentFilesProperties();
    }

    private void RemoveRecentFile(string? filePath)
    {
        if (string.IsNullOrWhiteSpace(filePath)) return;
        var existing = RecentFiles.FirstOrDefault(path => string.Equals(path, filePath, StringComparison.OrdinalIgnoreCase));
        if (existing != null)
        {
            RecentFiles.Remove(existing);
            NotifyRecentFilesProperties();
        }
    }

    // ── Undo / Redo ───────────────────────────────────────────

    private async Task UndoAsync()
    {
        if (CurrentDocument == null) return;
        try
        {
            StatusMessage = "Undoing...";
            if (_historyService.Undo(CurrentDocument.FilePath))
            {
                await ReloadDocumentAfterHistoryChange();
                StatusMessage = "Undo successful";
            }
        }
        catch (Exception ex) { StatusMessage = $"Undo failed: {ex.Message}"; }
    }

    private async Task RedoAsync()
    {
        if (CurrentDocument == null) return;
        try
        {
            StatusMessage = "Redoing...";
            if (_historyService.Redo(CurrentDocument.FilePath))
            {
                await ReloadDocumentAfterHistoryChange();
                StatusMessage = "Redo successful";
            }
        }
        catch (Exception ex) { StatusMessage = $"Redo failed: {ex.Message}"; }
    }

    public async Task JumpToHistoryAsync(int index)
    {
        if (CurrentDocument == null) return;
        try
        {
            if (_historyService.JumpTo(index, CurrentDocument.FilePath))
            {
                await ReloadDocumentAfterHistoryChange();
                StatusMessage = $"Restored to: {_historyService.Entries[index].Description}";
            }
        }
        catch (Exception ex) { StatusMessage = $"History jump failed: {ex.Message}"; }
    }

    private async Task ReloadDocumentAfterHistoryChange()
    {
        if (CurrentDocument == null) return;
        var filePath = CurrentDocument.FilePath;
        var pages = await _pdfService.GetPagesAsync(filePath);
        Pages.Clear();
        foreach (var p in pages) Pages.Add(p);
        CurrentDocument.PageCount = Pages.Count;
        CurrentDocument.IsModified = true;
        NotifyDocumentPropertiesChanged();
        RefreshCommandStates();
        await LoadThumbnailsAsync();
    }

    private void PushHistorySnapshot(HistoryActionType actionType, string description)
    {
        if (CurrentDocument == null) return;
        _historyService.PushSnapshot(CurrentDocument.FilePath, actionType, description);
    }

    // ── Layer Management ────────────────────────────────────

    private void ToggleLayerVisibility(string? id)
    {
        if (string.IsNullOrEmpty(id)) return;
        _layerService.ToggleVisibility(id);
    }

    private async Task RemoveLayerAsync(string? id)
    {
        if (string.IsNullOrEmpty(id)) return;
        _layerService.RemoveLayer(id);
        StatusMessage = "Layer removed";
        await Task.CompletedTask;
    }

    private async Task RefreshThumbnailsWithLayersAsync()
    {
        if (CurrentDocument == null || Pages.Count == 0) return;

        var visibleLayers = _layerService.Layers.Where(l => l.IsVisible).ToList();
        
        IsLoadingThumbnails = true;
        try
        {
            // Render each thumbnail with layers applied
            for (int i = 0; i < Pages.Count; i++)
            {
                var thumbBytes = await _pdfService.RenderPageThumbnailWithLayersAsync(
                    CurrentDocument.WorkingFilePath, 
                    i + 1, 
                    200, 
                    280, 
                    visibleLayers);
                    
                if (thumbBytes != null)
                    Pages[i].ThumbnailData = thumbBytes;
            }
        }
        catch (Exception ex)
        {
            StatusMessage = $"Layer preview failed: {ex.Message}";
            // Fallback to base thumbnails
            await LoadThumbnailsAsync();
        }
        finally
        {
            IsLoadingThumbnails = false;
        }
    }

    // ── Property Notification Helpers ────────────────────────

    private void NotifyDocumentPropertiesChanged()
    {
        OnPropertyChanged(nameof(IsDocumentModified));
        OnPropertyChanged(nameof(WorkspaceDocumentStatus));
        OnPropertyChanged(nameof(WorkspaceDocumentTitle));
        OnPropertyChanged(nameof(WorkspaceDocumentAuthor));
    }

    private void NotifyRecentFilesProperties()
    {
        OnPropertyChanged(nameof(HasRecentFiles));
        OnPropertyChanged(nameof(HomeRecentFilesSubtitle));
        OnPropertyChanged(nameof(HomeDropHint));
        OnPropertyChanged(nameof(ShowRecentFilesEmptyState));
        OnPropertyChanged(nameof(HomeRecentFilesSummary));
    }

    private void NotifyAllStateProperties()
    {
        OnPropertyChanged(nameof(IsHomeVisible));
        OnPropertyChanged(nameof(IsWorkspaceVisible));
        NotifyRecentFilesProperties();
        OnPropertyChanged(nameof(WorkspaceSubtitle));
        OnPropertyChanged(nameof(WorkspaceHint));
        NotifyDocumentPropertiesChanged();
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
        (RotatePageCwCommand as IRelayCommand)?.NotifyCanExecuteChanged();
        (RotatePageCcwCommand as IRelayCommand)?.NotifyCanExecuteChanged();
        (RotatePage180Command as IRelayCommand)?.NotifyCanExecuteChanged();
        (DeletePageCommand as IRelayCommand)?.NotifyCanExecuteChanged();
        (ExtractPageCommand as IRelayCommand)?.NotifyCanExecuteChanged();
        (SelectAllPagesCommand as IRelayCommand)?.NotifyCanExecuteChanged();
        (ClearSelectionCommand as IRelayCommand)?.NotifyCanExecuteChanged();
        (MovePageUpCommand as IRelayCommand)?.NotifyCanExecuteChanged();
        (MovePageDownCommand as IRelayCommand)?.NotifyCanExecuteChanged();
        (EditMetadataCommand as IRelayCommand)?.NotifyCanExecuteChanged();
        (AddWatermarkCommand as IRelayCommand)?.NotifyCanExecuteChanged();
        (AddPageNumbersCommand as IRelayCommand)?.NotifyCanExecuteChanged();
        (PasswordProtectCommand as IRelayCommand)?.NotifyCanExecuteChanged();
        (UnlockPdfCommand as IRelayCommand)?.NotifyCanExecuteChanged();
        (StampPagesCommand as IRelayCommand)?.NotifyCanExecuteChanged();
        (AddHeaderFooterCommand as IRelayCommand)?.NotifyCanExecuteChanged();
        (SplitAllPagesCommand as IRelayCommand)?.NotifyCanExecuteChanged();
        (UndoCommand as IRelayCommand)?.NotifyCanExecuteChanged();
        (RedoCommand as IRelayCommand)?.NotifyCanExecuteChanged();
    }
}
