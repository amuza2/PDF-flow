using System;
using System.Threading.Tasks;

namespace PdfToolbox.Services;

public interface IDocumentCleanupService
{
    /// <summary>
    /// Automatically detect and correct skew in scanned PDF pages
    /// </summary>
    Task<bool> DeskewPdfAsync(string inputPath, string outputPath, double angleThreshold = 0.5, IProgress<int>? progress = null);
    
    /// <summary>
    /// Detect skew angle for a specific page
    /// </summary>
    Task<double> DetectSkewAngleAsync(string pdfPath, int pageNumber);
    
    /// <summary>
    /// Auto-crop white margins from scanned PDF pages
    /// </summary>
    Task<bool> AutoCropPdfAsync(string inputPath, string outputPath, int marginPixels = 10, IProgress<int>? progress = null);
    
    /// <summary>
    /// Apply both deskew and crop operations
    /// </summary>
    Task<bool> CleanupScannedPdfAsync(string inputPath, string outputPath, bool deskew, bool crop, IProgress<int>? progress = null);
}
