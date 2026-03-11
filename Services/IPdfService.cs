using System.Collections.Generic;
using System.Threading.Tasks;
using PdfToolbox.Models;

namespace PdfToolbox.Services;

public interface IPdfService
{
    Task<DocumentInfo?> OpenDocumentAsync(string filePath);
    Task<List<PageInfo>> GetPagesAsync(string filePath);
    Task<byte[]?> RenderPageThumbnailAsync(string filePath, int pageNumber, int width, int height);
    Task<bool> RotatePageAsync(string filePath, int pageNumber, int degrees);
    Task<bool> DeletePageAsync(string filePath, int pageNumber);
    Task<bool> SaveDocumentAsync(string filePath, string outputPath);
}
