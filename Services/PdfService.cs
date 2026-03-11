using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Threading.Tasks;
using PdfSharp.Pdf;
using PdfSharp.Pdf.IO;
using PdfToolbox.Models;

namespace PdfToolbox.Services;

public class PdfService : IPdfService
{
    public async Task<DocumentInfo?> OpenDocumentAsync(string filePath)
    {
        try
        {
            return await Task.Run(() =>
            {
                var fileInfo = new FileInfo(filePath);
                if (!fileInfo.Exists)
                    return null;

                using var document = PdfReader.Open(filePath, PdfDocumentOpenMode.Import);
                
                return new DocumentInfo
                {
                    FileName = fileInfo.Name,
                    FilePath = filePath,
                    PageCount = document.PageCount,
                    FileSize = fileInfo.Length,
                    CreatedDate = fileInfo.CreationTime,
                    ModifiedDate = fileInfo.LastWriteTime,
                    Title = document.Info.Title,
                    Author = document.Info.Author,
                    IsModified = false
                };
            });
        }
        catch (PdfReaderException ex)
        {
            LogOperationError("OpenDocument", filePath, ex);
            return null;
        }
        catch (IOException ex)
        {
            LogOperationError("OpenDocument", filePath, ex);
            return null;
        }
        catch (UnauthorizedAccessException ex)
        {
            LogOperationError("OpenDocument", filePath, ex);
            return null;
        }
        catch (Exception ex)
        {
            LogOperationError("OpenDocument", filePath, ex);
            return null;
        }
    }

    public async Task<List<PageInfo>> GetPagesAsync(string filePath)
    {
        try
        {
            return await Task.Run(() =>
            {
                var pages = new List<PageInfo>();
                using var document = PdfReader.Open(filePath, PdfDocumentOpenMode.Import);

                for (int i = 0; i < document.PageCount; i++)
                {
                    var page = document.Pages[i];
                    pages.Add(new PageInfo
                    {
                        PageNumber = i + 1,
                        Width = page.Width.Point,
                        Height = page.Height.Point,
                        PageSize = GetPageSizeName(page.Width.Point, page.Height.Point),
                        Rotation = (int)page.Rotate,
                        IsSelected = false
                    });
                }

                return pages;
            });
        }
        catch (PdfReaderException ex)
        {
            LogOperationError("GetPages", filePath, ex);
            return new List<PageInfo>();
        }
        catch (IOException ex)
        {
            LogOperationError("GetPages", filePath, ex);
            return new List<PageInfo>();
        }
        catch (UnauthorizedAccessException ex)
        {
            LogOperationError("GetPages", filePath, ex);
            return new List<PageInfo>();
        }
        catch (Exception ex)
        {
            LogOperationError("GetPages", filePath, ex);
            return new List<PageInfo>();
        }
    }

    public async Task<byte[]?> RenderPageThumbnailAsync(string filePath, int pageNumber, int width, int height)
    {
        // PdfSharp doesn't have built-in rendering to images
        // For now, return null - we'll need to add SkiaSharp or another library for rendering
        await Task.CompletedTask;
        return null;
    }

    public async Task<bool> RotatePageAsync(string filePath, int pageNumber, int degrees)
    {
        try
        {
            return await Task.Run(() =>
            {
                using var document = PdfReader.Open(filePath, PdfDocumentOpenMode.Modify);
                
                if (pageNumber < 1 || pageNumber > document.PageCount)
                    return false;

                var page = document.Pages[pageNumber - 1];
                var currentRotation = (int)page.Rotate;
                var newRotation = (currentRotation + degrees) % 360;
                page.Rotate = newRotation;

                document.Save(filePath);
                return true;
            });
        }
        catch (PdfReaderException ex)
        {
            LogOperationError("RotatePage", filePath, ex);
            return false;
        }
        catch (IOException ex)
        {
            LogOperationError("RotatePage", filePath, ex);
            return false;
        }
        catch (UnauthorizedAccessException ex)
        {
            LogOperationError("RotatePage", filePath, ex);
            return false;
        }
        catch (Exception ex)
        {
            LogOperationError("RotatePage", filePath, ex);
            return false;
        }
    }

    public async Task<bool> DeletePageAsync(string filePath, int pageNumber)
    {
        try
        {
            return await Task.Run(() =>
            {
                using var document = PdfReader.Open(filePath, PdfDocumentOpenMode.Modify);
                
                if (pageNumber < 1 || pageNumber > document.PageCount)
                    return false;

                if (document.PageCount == 1)
                    return false; // Cannot delete the last page

                document.Pages.RemoveAt(pageNumber - 1);
                document.Save(filePath);
                return true;
            });
        }
        catch (PdfReaderException ex)
        {
            LogOperationError("DeletePage", filePath, ex);
            return false;
        }
        catch (IOException ex)
        {
            LogOperationError("DeletePage", filePath, ex);
            return false;
        }
        catch (UnauthorizedAccessException ex)
        {
            LogOperationError("DeletePage", filePath, ex);
            return false;
        }
        catch (Exception ex)
        {
            LogOperationError("DeletePage", filePath, ex);
            return false;
        }
    }

    public async Task<bool> SaveDocumentAsync(string filePath, string outputPath)
    {
        try
        {
            return await Task.Run(() =>
            {
                using var document = PdfReader.Open(filePath, PdfDocumentOpenMode.Import);
                document.Save(outputPath);
                return true;
            });
        }
        catch (PdfReaderException ex)
        {
            LogOperationError("SaveDocument", $"{filePath} -> {outputPath}", ex);
            return false;
        }
        catch (IOException ex)
        {
            LogOperationError("SaveDocument", $"{filePath} -> {outputPath}", ex);
            return false;
        }
        catch (UnauthorizedAccessException ex)
        {
            LogOperationError("SaveDocument", $"{filePath} -> {outputPath}", ex);
            return false;
        }
        catch (Exception ex)
        {
            LogOperationError("SaveDocument", $"{filePath} -> {outputPath}", ex);
            return false;
        }
    }

    private static void LogOperationError(string operation, string target, Exception ex)
    {
        Trace.TraceError($"PdfService {operation} failed for '{target}'. {ex.GetType().Name}: {ex.Message}");
    }

    private static string GetPageSizeName(double width, double height)
    {
        // Common page sizes in points (1 inch = 72 points)
        if (Math.Abs(width - 612) < 5 && Math.Abs(height - 792) < 5) return "Letter";
        if (Math.Abs(width - 595) < 5 && Math.Abs(height - 842) < 5) return "A4";
        if (Math.Abs(width - 612) < 5 && Math.Abs(height - 1008) < 5) return "Legal";
        if (Math.Abs(width - 420) < 5 && Math.Abs(height - 595) < 5) return "A5";
        
        return $"{width:F0} × {height:F0} pt";
    }
}
