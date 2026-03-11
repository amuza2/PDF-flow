namespace PdfToolbox.Models;

public class WatermarkOptions
{
    public string Text { get; set; } = "WATERMARK";
    public double FontSize { get; set; } = 48;
    public double Opacity { get; set; } = 0.3;
    public double Rotation { get; set; } = -45;
    public string Color { get; set; } = "#808080";
}
