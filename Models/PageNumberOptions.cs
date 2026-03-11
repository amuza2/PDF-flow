namespace PdfToolbox.Models;

public enum PageNumberPosition
{
    BottomCenter,
    BottomLeft,
    BottomRight,
    TopCenter,
    TopLeft,
    TopRight
}

public class PageNumberOptions
{
    public PageNumberPosition Position { get; set; } = PageNumberPosition.BottomCenter;
    public double FontSize { get; set; } = 12;
    public string Format { get; set; } = "{n}";
    public int StartNumber { get; set; } = 1;
    public string Color { get; set; } = "#000000";
}
