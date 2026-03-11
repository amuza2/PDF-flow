using System;
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using PdfToolbox.Services;

namespace PdfToolbox.Models;

public partial class DocumentTab : ObservableObject
{
    [ObservableProperty]
    private string _id = Guid.NewGuid().ToString();

    [ObservableProperty]
    private DocumentInfo? _document;

    [ObservableProperty]
    private ObservableCollection<PageInfo> _pages = new();

    [ObservableProperty]
    private LayerService _layerService = new();

    [ObservableProperty]
    private HistoryService _historyService = new();

    [ObservableProperty]
    private bool _hasSelection;

    [ObservableProperty]
    private int _selectedPageCount;

    [ObservableProperty]
    private int? _lastSelectedPageNumber;

    [ObservableProperty]
    private bool _isLoadingThumbnails;

    public string Title => Document?.FileName ?? "Untitled";
    public string FilePath => Document?.FilePath ?? string.Empty;
    public string ShortTitle
    {
        get
        {
            var title = Title;
            if (title.Length > 20)
                return title.Substring(0, 17) + "...";
            return title;
        }
    }

    partial void OnDocumentChanged(DocumentInfo? value)
    {
        OnPropertyChanged(nameof(Title));
        OnPropertyChanged(nameof(FilePath));
        OnPropertyChanged(nameof(ShortTitle));
    }
}
