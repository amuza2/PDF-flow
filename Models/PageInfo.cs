namespace PdfToolbox.Models;

public class PageInfo
{
    public int PageNumber { get; set; }
    public double Width { get; set; }
    public double Height { get; set; }
    public string PageSize { get; set; } = "A4";
    public int Rotation { get; set; }
    public bool IsSelected { get; set; }
    public byte[]? ThumbnailData { get; set; }
}
