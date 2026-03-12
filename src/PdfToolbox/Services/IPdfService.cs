using System.Collections.Generic;
using System.Threading.Tasks;
using PdfToolbox.Models;

namespace PdfToolbox.Services;

public interface IPdfService
{
    Task<DocumentInfo?> OpenDocumentAsync(string filePath);
    Task<List<PageInfo>> GetPagesAsync(string filePath);
    Task<byte[]?> RenderPageThumbnailAsync(string filePath, int pageNumber, int width, int height);
    Task<byte[]?> RenderPageThumbnailWithLayersAsync(string filePath, int pageNumber, int width, int height, IList<DocumentLayer> layers);
    Task<bool> RotatePageAsync(string filePath, int pageNumber, int degrees);
    Task<bool> DeletePageAsync(string filePath, int pageNumber);
    Task<bool> SaveDocumentAsync(string filePath, string outputPath);
    Task<bool> MergeDocumentsAsync(IList<string> inputFiles, string outputPath);
    Task<List<string>> SplitDocumentAsync(string filePath, IList<PageRange> ranges, string outputFolder, string namingPattern);
    Task<bool> ExtractPagesAsync(string filePath, IList<int> pageNumbers, string outputPath);
    Task<bool> ReorderPagesAsync(string filePath, IList<int> newPageOrder);
    Task<bool> CompressDocumentAsync(string filePath, string outputPath, CompressionPreset preset);
    Task<bool> ExportToPdfAsync(string filePath, string outputPath, IList<int>? pageNumbers = null);
    Task<bool> ExportToImagesAsync(string filePath, string outputFolder, ImageExportFormat format, int dpi, IList<int>? pageNumbers = null);
    Task<bool> ExportToTextAsync(string filePath, string outputPath, IList<int>? pageNumbers = null);
    Task<bool> UpdateMetadataAsync(string filePath, string? title, string? author, string? subject, string? keywords);
    Task<bool> AddWatermarkAsync(string filePath, string outputPath, WatermarkOptions options, IList<int>? pageNumbers = null);
    Task<bool> AddPageNumbersAsync(string filePath, string outputPath, PageNumberOptions options);
    Task<bool> SetPasswordAsync(string filePath, string outputPath, string? userPassword, string? ownerPassword);
    Task<bool> RemovePasswordAsync(string filePath, string outputPath, string password);
    Task<bool> ImagesToPdfAsync(IList<string> imagePaths, string outputPath);
    Task<bool> AddStampAsync(string filePath, string outputPath, StampType stampType, double opacity);
    Task<bool> AddHeaderFooterAsync(string filePath, string outputPath, HeaderFooterOptions options);
    Task<List<string>> SplitAllPagesAsync(string filePath, string outputFolder, string namingPattern);
    
    /// <summary>
    /// Apply all visible layers to a PDF, writing the result to outputPath.
    /// Used for preview rendering and export with non-destructive layers.
    /// </summary>
    Task<bool> ApplyLayersAsync(string filePath, string outputPath, IList<DocumentLayer> layers);
    
    /// <summary>
    /// Get all bookmarks from a PDF file
    /// </summary>
    Task<List<PdfBookmark>> GetBookmarksAsync(string filePath);
    
    /// <summary>
    /// Save bookmarks to a PDF file
    /// </summary>
    Task<bool> SaveBookmarksAsync(string filePath, string outputPath, IList<PdfBookmark> bookmarks);
}
