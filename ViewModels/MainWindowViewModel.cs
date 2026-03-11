using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Input;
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

    [ObservableProperty]
    private DocumentInfo? _currentDocument;

    [ObservableProperty]
    private ObservableCollection<PageInfo> _pages = new();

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

    public ICommand OpenFileCommand { get; }
    public ICommand SaveFileCommand { get; }
    public ICommand ExportFileCommand { get; }
    public ICommand CloseDocumentCommand { get; }
    public ICommand MergePdfsCommand { get; }
    public ICommand SplitPdfCommand { get; }
    public ICommand CompressPdfCommand { get; }
    public ICommand RotatePageCommand { get; }
    public ICommand DeletePageCommand { get; }
    public ICommand ExtractPageCommand { get; }

    public MainWindowViewModel() : this(new PdfService())
    {
    }

    public MainWindowViewModel(IPdfService pdfService)
    {
        _pdfService = pdfService;
        
        OpenFileCommand = new RelayCommand(async () => await OpenFileAsync());
        SaveFileCommand = new RelayCommand(async () => await SaveFileAsync(), CanSaveFile);
        ExportFileCommand = new RelayCommand(ExportFile, CanExportFile);
        CloseDocumentCommand = new RelayCommand(CloseDocument, CanCloseDocument);
        MergePdfsCommand = new RelayCommand(MergePdfs);
        SplitPdfCommand = new RelayCommand(SplitPdf, CanSplitPdf);
        CompressPdfCommand = new RelayCommand(CompressPdf, CanCompressPdf);
        RotatePageCommand = new RelayCommand(async () => await RotatePageAsync(), CanRotatePage);
        DeletePageCommand = new RelayCommand(async () => await DeletePageAsync(), CanDeletePage);
        ExtractPageCommand = new RelayCommand(ExtractPage, CanExtractPage);
    }

    public void SetStorageProvider(IStorageProvider storageProvider)
    {
        _storageProvider = storageProvider;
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
                    CurrentDocument = document;
                    
                    var pages = await _pdfService.GetPagesAsync(filePath);
                    Pages.Clear();
                    foreach (var page in pages)
                    {
                        Pages.Add(page);
                    }
                    
                    IsDocumentLoaded = true;
                    StatusMessage = $"Loaded: {document.FileName} ({document.PageCount} pages)";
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
        HasSelection = false;
        SelectedPageCount = 0;
        StatusMessage = "Ready";
    }

    private bool CanCloseDocument() => IsDocumentLoaded;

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

    public void TogglePageSelection(PageInfo page)
    {
        page.IsSelected = !page.IsSelected;
        UpdateSelectionState();
    }

    public void SelectPage(PageInfo page)
    {
        foreach (var p in Pages)
        {
            p.IsSelected = false;
        }
        page.IsSelected = true;
        UpdateSelectionState();
    }

    private void UpdateSelectionState()
    {
        SelectedPageCount = Pages.Count(p => p.IsSelected);
        HasSelection = SelectedPageCount > 0;
        StatusMessage = HasSelection ? $"{SelectedPageCount} page(s) selected" : "Ready";
    }
}
