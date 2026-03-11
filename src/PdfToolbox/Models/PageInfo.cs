using CommunityToolkit.Mvvm.ComponentModel;

namespace PdfToolbox.Models;

public partial class PageInfo : ObservableObject
{
    [ObservableProperty]
    private int _originalPageNumber;

    [ObservableProperty]
    private int _pageNumber;
    
    [ObservableProperty]
    private double _width;
    
    [ObservableProperty]
    private double _height;
    
    [ObservableProperty]
    private string _pageSize = "A4";
    
    [ObservableProperty]
    private int _rotation;
    
    [ObservableProperty]
    private bool _isSelected;
    
    [ObservableProperty]
    private byte[]? _thumbnailData;
    
    [ObservableProperty]
    private bool _isDragOver;
    
    [ObservableProperty]
    private bool _showDropIndicatorBefore;
}
