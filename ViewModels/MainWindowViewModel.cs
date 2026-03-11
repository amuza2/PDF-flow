using System.Collections.ObjectModel;
using System.Windows.Input;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PdfToolbox.Models;

namespace PdfToolbox.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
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

    public MainWindowViewModel()
    {
        OpenFileCommand = new RelayCommand(OpenFile);
        SaveFileCommand = new RelayCommand(SaveFile, CanSaveFile);
        ExportFileCommand = new RelayCommand(ExportFile, CanExportFile);
        CloseDocumentCommand = new RelayCommand(CloseDocument, CanCloseDocument);
        MergePdfsCommand = new RelayCommand(MergePdfs);
        SplitPdfCommand = new RelayCommand(SplitPdf, CanSplitPdf);
        CompressPdfCommand = new RelayCommand(CompressPdf, CanCompressPdf);
        RotatePageCommand = new RelayCommand(RotatePage, CanRotatePage);
        DeletePageCommand = new RelayCommand(DeletePage, CanDeletePage);
        ExtractPageCommand = new RelayCommand(ExtractPage, CanExtractPage);
    }

    private void OpenFile()
    {
        StatusMessage = "Opening file...";
    }

    private void SaveFile()
    {
        StatusMessage = "Saving file...";
    }

    private bool CanSaveFile() => IsDocumentLoaded && CurrentDocument?.IsModified == true;

    private void ExportFile()
    {
        StatusMessage = "Exporting file...";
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
        StatusMessage = "Opening merge tool...";
    }

    private void SplitPdf()
    {
        StatusMessage = "Opening split tool...";
    }

    private bool CanSplitPdf() => IsDocumentLoaded;

    private void CompressPdf()
    {
        StatusMessage = "Opening compress tool...";
    }

    private bool CanCompressPdf() => IsDocumentLoaded;

    private void RotatePage()
    {
        StatusMessage = "Rotating page(s)...";
    }

    private bool CanRotatePage() => HasSelection;

    private void DeletePage()
    {
        StatusMessage = "Deleting page(s)...";
    }

    private bool CanDeletePage() => HasSelection;

    private void ExtractPage()
    {
        StatusMessage = "Extracting page(s)...";
    }

    private bool CanExtractPage() => HasSelection;
}
