using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace PdfToolbox.Models;

public enum LayerType
{
    Watermark,
    PageNumbers,
    Stamp,
    HeaderFooter
}

public abstract class DocumentLayer : INotifyPropertyChanged
{
    private bool _isVisible = true;
    private string _name = string.Empty;

    public string Id { get; set; } = Guid.NewGuid().ToString();

    public string Name
    {
        get => _name;
        set { _name = value; OnPropertyChanged(); }
    }

    public abstract LayerType Type { get; }

    public bool IsVisible
    {
        get => _isVisible;
        set { _isVisible = value; OnPropertyChanged(); }
    }

    public DateTime CreatedAt { get; set; } = DateTime.Now;

    /// <summary>
    /// Target page numbers (1-based). Null or empty means all pages.
    /// </summary>
    public IList<int>? TargetPages { get; set; }

    public event PropertyChangedEventHandler? PropertyChanged;

    protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}

public class WatermarkLayer : DocumentLayer
{
    public override LayerType Type => LayerType.Watermark;
    public WatermarkOptions Options { get; set; } = new();

    public WatermarkLayer()
    {
        Name = "Watermark";
    }
}

public class PageNumbersLayer : DocumentLayer
{
    public override LayerType Type => LayerType.PageNumbers;
    public PageNumberOptions Options { get; set; } = new();

    public PageNumbersLayer()
    {
        Name = "Page Numbers";
    }
}

public class StampLayer : DocumentLayer
{
    public override LayerType Type => LayerType.Stamp;
    public StampType StampType { get; set; } = StampType.Approved;
    public double Opacity { get; set; } = 0.5;

    public StampLayer()
    {
        Name = "Stamp";
    }
}

public class HeaderFooterLayer : DocumentLayer
{
    public override LayerType Type => LayerType.HeaderFooter;
    public HeaderFooterOptions Options { get; set; } = new();

    public HeaderFooterLayer()
    {
        Name = "Header/Footer";
    }
}
