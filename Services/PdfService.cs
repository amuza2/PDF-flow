using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Docnet.Core;
using Docnet.Core.Models;
using PdfSharp.Pdf;
using PdfSharp.Pdf.IO;
using PdfToolbox.Models;
using SkiaSharp;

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
        catch (Exception ex)
        {
            LogOperationError("GetPages", filePath, ex);
            return new List<PageInfo>();
        }
    }

    public async Task<byte[]?> RenderPageThumbnailAsync(string filePath, int pageNumber, int width, int height)
    {
        try
        {
            return await Task.Run(() =>
            {
                using var library = DocLib.Instance;
                using var docReader = library.GetDocReader(filePath, new PageDimensions(width, height));
                using var pageReader = docReader.GetPageReader(pageNumber - 1);

                var rawBytes = pageReader.GetImage();
                var pageWidth = pageReader.GetPageWidth();
                var pageHeight = pageReader.GetPageHeight();

                if (rawBytes == null || rawBytes.Length == 0)
                    return null;

                using var bitmap = new SKBitmap(pageWidth, pageHeight, SKColorType.Bgra8888, SKAlphaType.Premul);
                unsafe
                {
                    fixed (byte* ptr = rawBytes)
                    {
                        bitmap.InstallPixels(bitmap.Info, (IntPtr)ptr, bitmap.Info.RowBytes);
                        using var image = SKImage.FromBitmap(bitmap);
                        using var data = image.Encode(SKEncodedImageFormat.Png, 80);
                        return data.ToArray();
                    }
                }
            });
        }
        catch (Exception ex)
        {
            LogOperationError("RenderPageThumbnail", $"{filePath} page {pageNumber}", ex);
            return null;
        }
    }

    public async Task<bool> RotatePageAsync(string filePath, int pageNumber, int degrees)
    {
        try
        {
            return await Task.Run(() =>
            {
                var tempPath = GetTempPath(filePath);
                File.Copy(filePath, tempPath, true);

                try
                {
                    using var document = PdfReader.Open(filePath, PdfDocumentOpenMode.Modify);

                    if (pageNumber < 1 || pageNumber > document.PageCount)
                        return false;

                    var page = document.Pages[pageNumber - 1];
                    var currentRotation = (int)page.Rotate;
                    var newRotation = ((currentRotation + degrees) % 360 + 360) % 360;
                    page.Rotate = newRotation;

                    document.Save(filePath);
                    CleanupTempFile(tempPath);
                    return true;
                }
                catch
                {
                    RestoreFromTemp(tempPath, filePath);
                    throw;
                }
            });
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
                var tempPath = GetTempPath(filePath);
                File.Copy(filePath, tempPath, true);

                try
                {
                    using var document = PdfReader.Open(filePath, PdfDocumentOpenMode.Modify);

                    if (pageNumber < 1 || pageNumber > document.PageCount)
                        return false;

                    if (document.PageCount == 1)
                        return false;

                    document.Pages.RemoveAt(pageNumber - 1);
                    document.Save(filePath);
                    CleanupTempFile(tempPath);
                    return true;
                }
                catch
                {
                    RestoreFromTemp(tempPath, filePath);
                    throw;
                }
            });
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
                if (string.Equals(filePath, outputPath, StringComparison.OrdinalIgnoreCase))
                {
                    var tempPath = GetTempPath(filePath);
                    File.Copy(filePath, tempPath, true);
                    try
                    {
                        using var document = PdfReader.Open(tempPath, PdfDocumentOpenMode.Import);
                        var output = new PdfDocument();
                        foreach (var page in document.Pages)
                            output.AddPage(page);
                        output.Save(outputPath);
                        CleanupTempFile(tempPath);
                    }
                    catch
                    {
                        RestoreFromTemp(tempPath, filePath);
                        throw;
                    }
                }
                else
                {
                    using var document = PdfReader.Open(filePath, PdfDocumentOpenMode.Import);
                    var output = new PdfDocument();
                    foreach (var page in document.Pages)
                        output.AddPage(page);
                    output.Save(outputPath);
                }
                return true;
            });
        }
        catch (Exception ex)
        {
            LogOperationError("SaveDocument", $"{filePath} -> {outputPath}", ex);
            return false;
        }
    }

    public async Task<bool> MergeDocumentsAsync(IList<string> inputFiles, string outputPath)
    {
        try
        {
            return await Task.Run(() =>
            {
                var output = new PdfDocument();

                foreach (var inputFile in inputFiles)
                {
                    using var input = PdfReader.Open(inputFile, PdfDocumentOpenMode.Import);
                    foreach (var page in input.Pages)
                        output.AddPage(page);
                }

                output.Save(outputPath);
                return true;
            });
        }
        catch (Exception ex)
        {
            LogOperationError("MergeDocuments", string.Join(", ", inputFiles), ex);
            return false;
        }
    }

    public async Task<List<string>> SplitDocumentAsync(string filePath, IList<PageRange> ranges, string outputFolder, string namingPattern)
    {
        var outputFiles = new List<string>();
        try
        {
            return await Task.Run(() =>
            {
                Directory.CreateDirectory(outputFolder);

                using var source = PdfReader.Open(filePath, PdfDocumentOpenMode.Import);
                var baseName = Path.GetFileNameWithoutExtension(filePath);

                for (int i = 0; i < ranges.Count; i++)
                {
                    var range = ranges[i];
                    var output = new PdfDocument();

                    for (int p = range.Start; p <= range.End && p <= source.PageCount; p++)
                    {
                        output.AddPage(source.Pages[p - 1]);
                    }

                    var fileName = namingPattern
                        .Replace("{n}", (i + 1).ToString())
                        .Replace("{original}", baseName);

                    if (!fileName.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase))
                        fileName += ".pdf";

                    var outputPath = Path.Combine(outputFolder, fileName);
                    output.Save(outputPath);
                    outputFiles.Add(outputPath);
                }

                return outputFiles;
            });
        }
        catch (Exception ex)
        {
            LogOperationError("SplitDocument", filePath, ex);
            return outputFiles;
        }
    }

    public async Task<bool> ExtractPagesAsync(string filePath, IList<int> pageNumbers, string outputPath)
    {
        try
        {
            return await Task.Run(() =>
            {
                using var source = PdfReader.Open(filePath, PdfDocumentOpenMode.Import);
                var output = new PdfDocument();

                foreach (var pageNumber in pageNumbers.OrderBy(p => p))
                {
                    if (pageNumber >= 1 && pageNumber <= source.PageCount)
                        output.AddPage(source.Pages[pageNumber - 1]);
                }

                if (output.PageCount == 0)
                    return false;

                output.Save(outputPath);
                return true;
            });
        }
        catch (Exception ex)
        {
            LogOperationError("ExtractPages", filePath, ex);
            return false;
        }
    }

    public async Task<bool> ReorderPagesAsync(string filePath, IList<int> newPageOrder)
    {
        try
        {
            return await Task.Run(() =>
            {
                var tempPath = GetTempPath(filePath);
                File.Copy(filePath, tempPath, true);

                try
                {
                    using var source = PdfReader.Open(tempPath, PdfDocumentOpenMode.Import);
                    var output = new PdfDocument();

                    foreach (var pageIndex in newPageOrder)
                    {
                        if (pageIndex >= 1 && pageIndex <= source.PageCount)
                            output.AddPage(source.Pages[pageIndex - 1]);
                    }

                    output.Save(filePath);
                    CleanupTempFile(tempPath);
                    return true;
                }
                catch
                {
                    RestoreFromTemp(tempPath, filePath);
                    throw;
                }
            });
        }
        catch (Exception ex)
        {
            LogOperationError("ReorderPages", filePath, ex);
            return false;
        }
    }

    public async Task<bool> CompressDocumentAsync(string filePath, string outputPath, CompressionPreset preset)
    {
        try
        {
            return await Task.Run(() =>
            {
                using var source = PdfReader.Open(filePath, PdfDocumentOpenMode.Import);
                var output = new PdfDocument();

                foreach (var page in source.Pages)
                    output.AddPage(page);

                switch (preset)
                {
                    case CompressionPreset.HighQuality:
                        output.Options.FlateEncodeMode = PdfFlateEncodeMode.BestCompression;
                        output.Options.UseFlateDecoderForJpegImages = PdfUseFlateDecoderForJpegImages.Automatic;
                        break;
                    case CompressionPreset.Balanced:
                        output.Options.FlateEncodeMode = PdfFlateEncodeMode.BestCompression;
                        output.Options.UseFlateDecoderForJpegImages = PdfUseFlateDecoderForJpegImages.Always;
                        output.Options.NoCompression = false;
                        break;
                    case CompressionPreset.Maximum:
                        output.Options.FlateEncodeMode = PdfFlateEncodeMode.BestCompression;
                        output.Options.UseFlateDecoderForJpegImages = PdfUseFlateDecoderForJpegImages.Always;
                        output.Options.NoCompression = false;
                        break;
                    case CompressionPreset.Custom:
                        output.Options.FlateEncodeMode = PdfFlateEncodeMode.BestCompression;
                        break;
                }

                output.Save(outputPath);
                return true;
            });
        }
        catch (Exception ex)
        {
            LogOperationError("CompressDocument", filePath, ex);
            return false;
        }
    }

    public async Task<bool> ExportToPdfAsync(string filePath, string outputPath, IList<int>? pageNumbers = null)
    {
        try
        {
            return await Task.Run(() =>
            {
                using var source = PdfReader.Open(filePath, PdfDocumentOpenMode.Import);
                var output = new PdfDocument();

                if (pageNumbers == null || pageNumbers.Count == 0)
                {
                    foreach (var page in source.Pages)
                        output.AddPage(page);
                }
                else
                {
                    foreach (var pn in pageNumbers.OrderBy(p => p))
                    {
                        if (pn >= 1 && pn <= source.PageCount)
                            output.AddPage(source.Pages[pn - 1]);
                    }
                }

                output.Save(outputPath);
                return true;
            });
        }
        catch (Exception ex)
        {
            LogOperationError("ExportToPdf", filePath, ex);
            return false;
        }
    }

    public async Task<bool> ExportToImagesAsync(string filePath, string outputFolder, ImageExportFormat format, int dpi, IList<int>? pageNumbers = null)
    {
        try
        {
            return await Task.Run(() =>
            {
                Directory.CreateDirectory(outputFolder);

                using var library = DocLib.Instance;
                var scaleFactor = dpi / 72.0;
                using var docReader = library.GetDocReader(filePath, new PageDimensions((int)(612 * scaleFactor), (int)(792 * scaleFactor)));

                var baseName = Path.GetFileNameWithoutExtension(filePath);
                var totalPages = docReader.GetPageCount();
                var pagesToExport = pageNumbers?.ToList() ?? Enumerable.Range(1, totalPages).ToList();

                foreach (var pageNumber in pagesToExport)
                {
                    if (pageNumber < 1 || pageNumber > totalPages)
                        continue;

                    using var pageReader = docReader.GetPageReader(pageNumber - 1);
                    var rawBytes = pageReader.GetImage();
                    var pageWidth = pageReader.GetPageWidth();
                    var pageHeight = pageReader.GetPageHeight();

                    if (rawBytes == null || rawBytes.Length == 0)
                        continue;

                    using var bitmap = new SKBitmap(pageWidth, pageHeight, SKColorType.Bgra8888, SKAlphaType.Premul);
                    unsafe
                    {
                        fixed (byte* ptr = rawBytes)
                        {
                            bitmap.InstallPixels(bitmap.Info, (IntPtr)ptr, bitmap.Info.RowBytes);
                        }
                    }

                    using var image = SKImage.FromBitmap(bitmap);
                    var encFormat = format == ImageExportFormat.Png ? SKEncodedImageFormat.Png : SKEncodedImageFormat.Jpeg;
                    var quality = format == ImageExportFormat.Png ? 100 : 85;
                    using var data = image.Encode(encFormat, quality);

                    var ext = format == ImageExportFormat.Png ? "png" : "jpg";
                    var outputPath = Path.Combine(outputFolder, $"{baseName}_page{pageNumber}.{ext}");

                    using var stream = File.OpenWrite(outputPath);
                    data.SaveTo(stream);
                }

                return true;
            });
        }
        catch (Exception ex)
        {
            LogOperationError("ExportToImages", filePath, ex);
            return false;
        }
    }

    public async Task<bool> ExportToTextAsync(string filePath, string outputPath, IList<int>? pageNumbers = null)
    {
        try
        {
            return await Task.Run(() =>
            {
                using var library = DocLib.Instance;
                using var docReader = library.GetDocReader(filePath, new PageDimensions(612, 792));

                var totalPages = docReader.GetPageCount();
                var pagesToExport = pageNumbers?.ToList() ?? Enumerable.Range(1, totalPages).ToList();
                var textLines = new List<string>();

                foreach (var pageNumber in pagesToExport)
                {
                    if (pageNumber < 1 || pageNumber > totalPages)
                        continue;

                    using var pageReader = docReader.GetPageReader(pageNumber - 1);
                    var text = pageReader.GetText();

                    textLines.Add($"--- Page {pageNumber} ---");
                    textLines.Add(text ?? string.Empty);
                    textLines.Add(string.Empty);
                }

                File.WriteAllLines(outputPath, textLines);
                return true;
            });
        }
        catch (Exception ex)
        {
            LogOperationError("ExportToText", filePath, ex);
            return false;
        }
    }

    private static string GetTempPath(string filePath)
    {
        var dir = Path.GetDirectoryName(filePath) ?? Path.GetTempPath();
        return Path.Combine(dir, $".~{Path.GetFileName(filePath)}.tmp");
    }

    private static void RestoreFromTemp(string tempPath, string originalPath)
    {
        try
        {
            if (File.Exists(tempPath))
                File.Copy(tempPath, originalPath, true);
        }
        catch (Exception ex)
        {
            Trace.TraceError($"PdfService failed to restore from temp: {ex.Message}");
        }
        finally
        {
            CleanupTempFile(tempPath);
        }
    }

    private static void CleanupTempFile(string tempPath)
    {
        try
        {
            if (File.Exists(tempPath))
                File.Delete(tempPath);
        }
        catch
        {
            // Best-effort cleanup
        }
    }

    private static void LogOperationError(string operation, string target, Exception ex)
    {
        Trace.TraceError($"PdfService {operation} failed for '{target}'. {ex.GetType().Name}: {ex.Message}");
    }

    private static string GetPageSizeName(double width, double height)
    {
        if (Math.Abs(width - 612) < 5 && Math.Abs(height - 792) < 5) return "Letter";
        if (Math.Abs(width - 595) < 5 && Math.Abs(height - 842) < 5) return "A4";
        if (Math.Abs(width - 612) < 5 && Math.Abs(height - 1008) < 5) return "Legal";
        if (Math.Abs(width - 420) < 5 && Math.Abs(height - 595) < 5) return "A5";

        return $"{width:F0} × {height:F0} pt";
    }
}
