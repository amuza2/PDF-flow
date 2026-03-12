using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace PdfToolbox.Models;

public class PdfBookmark : INotifyPropertyChanged
{
    private string _title = string.Empty;
    private int _pageNumber = 1;
    private bool _isExpanded = true;
    private bool _isSelected;

    public string Id { get; set; } = System.Guid.NewGuid().ToString();
    
    public string Title
    {
        get => _title;
        set { _title = value; OnPropertyChanged(); }
    }

    public int PageNumber
    {
        get => _pageNumber;
        set { _pageNumber = value; OnPropertyChanged(); }
    }

    public bool IsExpanded
    {
        get => _isExpanded;
        set { _isExpanded = value; OnPropertyChanged(); }
    }

    public bool IsSelected
    {
        get => _isSelected;
        set { _isSelected = value; OnPropertyChanged(); }
    }

    public int Level { get; set; }
    
    public PdfBookmark? Parent { get; set; }
    
    public ObservableCollection<PdfBookmark> Children { get; set; } = new();

    public event PropertyChangedEventHandler? PropertyChanged;

    protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
