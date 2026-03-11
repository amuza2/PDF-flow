namespace PdfToolbox.Models;

public class HeaderFooterOptions
{
    public string LeftText { get; set; } = string.Empty;
    public string CenterText { get; set; } = string.Empty;
    public string RightText { get; set; } = string.Empty;
    public bool IsHeader { get; set; } = false;
    public double FontSize { get; set; } = 10;
    public string Color { get; set; } = "#000000";
}
