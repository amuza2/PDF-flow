using PdfSharp.Fonts;
using System;
using System.IO;

namespace PdfToolbox.Services;

public class SimpleFontResolver : IFontResolver
{
    public byte[]? GetFont(string faceName)
    {
        // Map common font names to Liberation fonts (commonly available on Linux)
        var fontPath = faceName.ToLowerInvariant() switch
        {
            "helvetica" or "arial" or "sans-serif" => FindFont("LiberationSans-Regular.ttf", "DejaVuSans.ttf", "FreeSans.ttf"),
            "helvetica-bold" or "arial-bold" => FindFont("LiberationSans-Bold.ttf", "DejaVuSans-Bold.ttf", "FreeSans-Bold.ttf"),
            "times" or "times new roman" or "serif" => FindFont("LiberationSerif-Regular.ttf", "DejaVuSerif.ttf", "FreeSerif.ttf"),
            "courier" or "courier new" or "monospace" => FindFont("LiberationMono-Regular.ttf", "DejaVuSansMono.ttf", "FreeMono.ttf"),
            _ => FindFont("LiberationSans-Regular.ttf", "DejaVuSans.ttf", "FreeSans.ttf")
        };

        if (fontPath != null && File.Exists(fontPath))
        {
            return File.ReadAllBytes(fontPath);
        }

        // If no font found, return null and let PdfSharp handle it
        return null;
    }

    public FontResolverInfo? ResolveTypeface(string familyName, bool bold, bool italic)
    {
        // Normalize family name
        var normalizedName = familyName.ToLowerInvariant();
        
        // Map to actual font face name
        var faceName = normalizedName switch
        {
            "helvetica" or "arial" or "sans-serif" => bold ? "helvetica-bold" : "helvetica",
            "times" or "times new roman" or "serif" => "times",
            "courier" or "courier new" or "monospace" => "courier",
            _ => "helvetica"
        };

        return new FontResolverInfo(faceName);
    }

    private static string? FindFont(params string[] fontNames)
    {
        // Common font directories on Linux
        var fontDirs = new[]
        {
            "/usr/share/fonts/truetype/liberation",
            "/usr/share/fonts/truetype/liberation2",
            "/usr/share/fonts/truetype/dejavu",
            "/usr/share/fonts/gnu-free",
            "/usr/share/fonts/truetype",
            "/usr/share/fonts",
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Fonts))
        };

        foreach (var fontName in fontNames)
        {
            foreach (var dir in fontDirs)
            {
                if (!Directory.Exists(dir)) continue;

                // Try direct path
                var directPath = Path.Combine(dir, fontName);
                if (File.Exists(directPath))
                    return directPath;

                // Search recursively
                try
                {
                    var files = Directory.GetFiles(dir, fontName, SearchOption.AllDirectories);
                    if (files.Length > 0)
                        return files[0];
                }
                catch
                {
                    // Ignore permission errors
                }
            }
        }

        return null;
    }
}
