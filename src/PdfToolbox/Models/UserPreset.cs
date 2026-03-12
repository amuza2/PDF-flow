using System;

namespace PdfToolbox.Models;

public enum PresetType
{
    Compression,
    Watermark,
    PageNumbers,
    HeaderFooter
}

public class UserPreset
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Name { get; set; } = string.Empty;
    public PresetType Type { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public DateTime LastUsed { get; set; } = DateTime.Now;
    public string SettingsJson { get; set; } = string.Empty;
}

public class CompressionPresetSettings
{
    public CompressionPreset Preset { get; set; } = CompressionPreset.Balanced;
    public string Description { get; set; } = string.Empty;
}

public class WatermarkPresetSettings
{
    public string Text { get; set; } = "WATERMARK";
    public double FontSize { get; set; } = 48;
    public double Opacity { get; set; } = 0.3;
    public double Rotation { get; set; } = 45;
    public string Color { get; set; } = "#808080";
}

public class PageNumberPresetSettings
{
    public string Format { get; set; } = "{n}";
    public string Position { get; set; } = "Bottom Center";
    public double FontSize { get; set; } = 12;
}

public class HeaderFooterPresetSettings
{
    public string HeaderLeft { get; set; } = string.Empty;
    public string HeaderCenter { get; set; } = string.Empty;
    public string HeaderRight { get; set; } = string.Empty;
    public string FooterLeft { get; set; } = string.Empty;
    public string FooterCenter { get; set; } = string.Empty;
    public string FooterRight { get; set; } = string.Empty;
    public double FontSize { get; set; } = 10;
}
