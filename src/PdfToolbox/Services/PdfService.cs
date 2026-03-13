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
                    Subject = document.Info.Subject,
                    Keywords = document.Info.Keywords,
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
                // First, get the rotation from the PDF
                int rotation = 0;
                using (var doc = PdfReader.Open(filePath, PdfDocumentOpenMode.Import))
                {
                    if (pageNumber >= 1 && pageNumber <= doc.PageCount)
                    {
                        rotation = (int)doc.Pages[pageNumber - 1].Rotate;
                    }
                }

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
                        
                        // Determine output dimensions based on rotation
                        var outputWidth = (rotation == 90 || rotation == 270) ? pageHeight : pageWidth;
                        var outputHeight = (rotation == 90 || rotation == 270) ? pageWidth : pageHeight;
                        
                        using var flattened = new SKBitmap(outputWidth, outputHeight, SKColorType.Bgra8888, SKAlphaType.Opaque);
                        using (var canvas = new SKCanvas(flattened))
                        {
                            canvas.Clear(SKColors.White);
                            
                            // Apply rotation if needed
                            if (rotation != 0)
                            {
                                canvas.Translate(outputWidth / 2f, outputHeight / 2f);
                                canvas.RotateDegrees(-rotation); // Negative because Skia rotates clockwise
                                canvas.Translate(-pageWidth / 2f, -pageHeight / 2f);
                            }
                            
                            canvas.DrawBitmap(bitmap, 0, 0);
                        }

                        using var image = SKImage.FromBitmap(flattened);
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

    public async Task<byte[]?> RenderPageThumbnailWithLayersAsync(string filePath, int pageNumber, int width, int height, IList<DocumentLayer> layers)
    {
        try
        {
            // If no visible layers, use regular thumbnail rendering
            var visibleLayers = layers.Where(l => l.IsVisible).ToList();
            if (visibleLayers.Count == 0)
            {
                return await RenderPageThumbnailAsync(filePath, pageNumber, width, height);
            }

            // Create a temporary file with layers applied
            var tempFile = Path.Combine(Path.GetTempPath(), $"preview_{Guid.NewGuid()}.pdf");
            try
            {
                // Apply layers to a temporary PDF
                await ApplyLayersAsync(filePath, tempFile, visibleLayers);
                
                // Render the thumbnail from the temporary PDF
                var thumbnail = await RenderPageThumbnailAsync(tempFile, pageNumber, width, height);
                return thumbnail;
            }
            finally
            {
                // Clean up temporary file
                if (File.Exists(tempFile))
                {
                    try { File.Delete(tempFile); } 
                    catch { /* Ignore cleanup errors */ }
                }
            }
        }
        catch (Exception ex)
        {
            LogOperationError("RenderPageThumbnailWithLayers", $"{filePath} page {pageNumber}", ex);
            // Fallback to regular thumbnail if layer rendering fails
            return await RenderPageThumbnailAsync(filePath, pageNumber, width, height);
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

    public async Task<bool> UpdateMetadataAsync(string filePath, string? title, string? author, string? subject, string? keywords)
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
                    document.Info.Title = title ?? string.Empty;
                    document.Info.Author = author ?? string.Empty;
                    document.Info.Subject = subject ?? string.Empty;
                    document.Info.Keywords = keywords ?? string.Empty;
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
            LogOperationError("UpdateMetadata", filePath, ex);
            return false;
        }
    }

    public async Task<bool> AddWatermarkAsync(string filePath, string outputPath, WatermarkOptions options, IList<int>? pageNumbers = null)
    {
        try
        {
            return await Task.Run(() =>
            {
                var processingPath = GetTempPath(filePath);
                File.Copy(filePath, processingPath, true);

                try
                {
                    using var document = PdfReader.Open(processingPath, PdfDocumentOpenMode.Modify);

                    var pagesToWatermark = pageNumbers?.Count > 0
                        ? pageNumbers.Distinct().Where(p => p >= 1 && p <= document.PageCount).ToHashSet()
                        : null;

                    for (int i = 0; i < document.PageCount; i++)
                    {
                        if (pagesToWatermark != null && !pagesToWatermark.Contains(i + 1))
                        {
                            continue;
                        }

                        var page = document.Pages[i];
                        var gfx = PdfSharp.Drawing.XGraphics.FromPdfPage(page, PdfSharp.Drawing.XGraphicsPdfPageOptions.Prepend);
                        var fontOptions = new PdfSharp.Drawing.XPdfFontOptions(PdfSharp.Pdf.PdfFontEncoding.Unicode);
                        var font = new PdfSharp.Drawing.XFont("Helvetica", options.FontSize, PdfSharp.Drawing.XFontStyleEx.Regular, fontOptions);

                        var r = Convert.ToInt32(options.Color.Substring(1, 2), 16);
                        var g = Convert.ToInt32(options.Color.Substring(3, 2), 16);
                        var b = Convert.ToInt32(options.Color.Substring(5, 2), 16);
                        var opacity = Math.Clamp(options.Opacity, 0.0, 1.0);
                        var blendedR = (int)Math.Round((r * opacity) + (255 * (1.0 - opacity)));
                        var blendedG = (int)Math.Round((g * opacity) + (255 * (1.0 - opacity)));
                        var blendedB = (int)Math.Round((b * opacity) + (255 * (1.0 - opacity)));
                        var color = PdfSharp.Drawing.XColor.FromArgb(255, blendedR, blendedG, blendedB);
                        var brush = new PdfSharp.Drawing.XSolidBrush(color);

                        var state = gfx.Save();
                        var cx = page.Width.Point / 2;
                        var cy = page.Height.Point / 2;
                        gfx.TranslateTransform(cx, cy);
                        gfx.RotateTransform(options.Rotation);

                        var size = gfx.MeasureString(options.Text, font);
                        gfx.DrawString(options.Text, font, brush,
                            new PdfSharp.Drawing.XPoint(-size.Width / 2, size.Height / 4));

                        gfx.Restore(state);
                        gfx.Dispose();
                    }

                    document.Save(outputPath);
                    CleanupTempFile(processingPath);
                    return true;
                }
                catch
                {
                    CleanupTempFile(processingPath);
                    throw;
                }
            });
        }
        catch (Exception ex)
        {
            LogOperationError("AddWatermark", filePath, ex);
            return false;
        }
    }

    public async Task<bool> AddPageNumbersAsync(string filePath, string outputPath, PageNumberOptions options)
    {
        try
        {
            return await Task.Run(() =>
            {
                using var source = PdfReader.Open(filePath, PdfDocumentOpenMode.Import);
                var output = new PdfDocument();

                foreach (var sourcePage in source.Pages)
                    output.AddPage(sourcePage);

                var font = new PdfSharp.Drawing.XFont("Helvetica", options.FontSize, PdfSharp.Drawing.XFontStyleEx.Regular, PdfSharp.Drawing.XPdfFontOptions.UnicodeDefault);
                var r = Convert.ToInt32(options.Color.Substring(1, 2), 16);
                var g = Convert.ToInt32(options.Color.Substring(3, 2), 16);
                var b = Convert.ToInt32(options.Color.Substring(5, 2), 16);
                var brush = new PdfSharp.Drawing.XSolidBrush(PdfSharp.Drawing.XColor.FromArgb(255, r, g, b));

                for (int i = 0; i < output.PageCount; i++)
                {
                    var page = output.Pages[i];
                    var gfx = PdfSharp.Drawing.XGraphics.FromPdfPage(page, PdfSharp.Drawing.XGraphicsPdfPageOptions.Append);

                    var pageNum = options.StartNumber + i;
                    var text = options.Format.Replace("{n}", pageNum.ToString()).Replace("{total}", output.PageCount.ToString());
                    var size = gfx.MeasureString(text, font);
                    var margin = 36.0; // 0.5 inch

                    double x, y;
                    var format = new PdfSharp.Drawing.XStringFormat();

                    switch (options.Position)
                    {
                        case PageNumberPosition.BottomLeft:
                            x = margin; y = page.Height.Point - margin;
                            format.Alignment = PdfSharp.Drawing.XStringAlignment.Near;
                            break;
                        case PageNumberPosition.BottomRight:
                            x = page.Width.Point - margin; y = page.Height.Point - margin;
                            format.Alignment = PdfSharp.Drawing.XStringAlignment.Far;
                            break;
                        case PageNumberPosition.TopCenter:
                            x = page.Width.Point / 2; y = margin;
                            format.Alignment = PdfSharp.Drawing.XStringAlignment.Center;
                            break;
                        case PageNumberPosition.TopLeft:
                            x = margin; y = margin;
                            format.Alignment = PdfSharp.Drawing.XStringAlignment.Near;
                            break;
                        case PageNumberPosition.TopRight:
                            x = page.Width.Point - margin; y = margin;
                            format.Alignment = PdfSharp.Drawing.XStringAlignment.Far;
                            break;
                        default: // BottomCenter
                            x = page.Width.Point / 2; y = page.Height.Point - margin;
                            format.Alignment = PdfSharp.Drawing.XStringAlignment.Center;
                            break;
                    }

                    gfx.DrawString(text, font, brush, new PdfSharp.Drawing.XPoint(x, y), format);
                    gfx.Dispose();
                }

                output.Save(outputPath);
                return true;
            });
        }
        catch (Exception ex)
        {
            LogOperationError("AddPageNumbers", filePath, ex);
            return false;
        }
    }

    public async Task<bool> SetPasswordAsync(string filePath, string outputPath, string? userPassword, string? ownerPassword)
    {
        try
        {
            return await Task.Run(() =>
            {
                using var source = PdfReader.Open(filePath, PdfDocumentOpenMode.Import);
                var output = new PdfDocument();

                foreach (var page in source.Pages)
                    output.AddPage(page);

                var securitySettings = output.SecuritySettings;

                if (!string.IsNullOrEmpty(userPassword))
                    securitySettings.UserPassword = userPassword;

                if (!string.IsNullOrEmpty(ownerPassword))
                    securitySettings.OwnerPassword = ownerPassword;

                securitySettings.PermitPrint = true;
                securitySettings.PermitExtractContent = false;
                securitySettings.PermitModifyDocument = false;
                securitySettings.PermitAnnotations = false;

                output.Save(outputPath);
                return true;
            });
        }
        catch (Exception ex)
        {
            LogOperationError("SetPassword", filePath, ex);
            return false;
        }
    }

    public async Task<bool> RemovePasswordAsync(string filePath, string outputPath, string password)
    {
        try
        {
            return await Task.Run(() =>
            {
                using var source = PdfReader.Open(filePath, password, PdfDocumentOpenMode.Import);
                var output = new PdfDocument();

                foreach (var page in source.Pages)
                    output.AddPage(page);

                output.Save(outputPath);
                return true;
            });
        }
        catch (Exception ex)
        {
            LogOperationError("RemovePassword", filePath, ex);
            return false;
        }
    }

    public async Task<bool> ImagesToPdfAsync(IList<string> imagePaths, string outputPath)
    {
        try
        {
            return await Task.Run(() =>
            {
                var document = new PdfDocument();

                foreach (var imagePath in imagePaths)
                {
                    var page = document.AddPage();
                    var img = PdfSharp.Drawing.XImage.FromFile(imagePath);

                    page.Width = new PdfSharp.Drawing.XUnit(img.PixelWidth * 72.0 / img.HorizontalResolution);
                    page.Height = new PdfSharp.Drawing.XUnit(img.PixelHeight * 72.0 / img.VerticalResolution);

                    var gfx = PdfSharp.Drawing.XGraphics.FromPdfPage(page);
                    gfx.DrawImage(img, 0, 0, page.Width.Point, page.Height.Point);
                    gfx.Dispose();
                }

                document.Save(outputPath);
                return true;
            });
        }
        catch (Exception ex)
        {
            LogOperationError("ImagesToPdf", outputPath, ex);
            return false;
        }
    }

    public async Task<bool> AddStampAsync(string filePath, string outputPath, StampType stampType, double opacity)
    {
        try
        {
            return await Task.Run(() =>
            {
                using var source = PdfReader.Open(filePath, PdfDocumentOpenMode.Import);
                var output = new PdfDocument();

                foreach (var sourcePage in source.Pages)
                    output.AddPage(sourcePage);

                var stampText = stampType switch
                {
                    StampType.Approved => "APPROVED",
                    StampType.Draft => "DRAFT",
                    StampType.Confidential => "CONFIDENTIAL",
                    StampType.Paid => "PAID",
                    _ => "DRAFT"
                };

                var stampColor = stampType switch
                {
                    StampType.Approved => PdfSharp.Drawing.XColor.FromArgb((int)(opacity * 255), 0, 128, 0),
                    StampType.Draft => PdfSharp.Drawing.XColor.FromArgb((int)(opacity * 255), 128, 128, 128),
                    StampType.Confidential => PdfSharp.Drawing.XColor.FromArgb((int)(opacity * 255), 200, 0, 0),
                    StampType.Paid => PdfSharp.Drawing.XColor.FromArgb((int)(opacity * 255), 0, 0, 200),
                    _ => PdfSharp.Drawing.XColor.FromArgb((int)(opacity * 255), 128, 128, 128)
                };

                foreach (var page in output.Pages)
                {
                    var gfx = PdfSharp.Drawing.XGraphics.FromPdfPage(page, PdfSharp.Drawing.XGraphicsPdfPageOptions.Append);
                    var font = new PdfSharp.Drawing.XFont("Helvetica", 60, PdfSharp.Drawing.XFontStyleEx.Bold, PdfSharp.Drawing.XPdfFontOptions.UnicodeDefault);
                    var brush = new PdfSharp.Drawing.XSolidBrush(stampColor);
                    var pen = new PdfSharp.Drawing.XPen(stampColor, 3);

                    var state = gfx.Save();
                    var cx = page.Width.Point / 2;
                    var cy = page.Height.Point / 2;
                    gfx.TranslateTransform(cx, cy);
                    gfx.RotateTransform(-30);

                    var size = gfx.MeasureString(stampText, font);
                    var rect = new PdfSharp.Drawing.XRect(-size.Width / 2 - 20, -size.Height / 2 - 10, size.Width + 40, size.Height + 20);
                    gfx.DrawRectangle(pen, rect);
                    gfx.DrawString(stampText, font, brush, new PdfSharp.Drawing.XPoint(-size.Width / 2, size.Height / 4));

                    gfx.Restore(state);
                    gfx.Dispose();
                }

                output.Save(outputPath);
                return true;
            });
        }
        catch (Exception ex)
        {
            LogOperationError("AddStamp", filePath, ex);
            return false;
        }
    }

    public async Task<bool> AddHeaderFooterAsync(string filePath, string outputPath, HeaderFooterOptions options)
    {
        try
        {
            return await Task.Run(() =>
            {
                using var source = PdfReader.Open(filePath, PdfDocumentOpenMode.Import);
                var output = new PdfDocument();

                foreach (var sourcePage in source.Pages)
                    output.AddPage(sourcePage);

                var font = new PdfSharp.Drawing.XFont("Helvetica", options.FontSize, PdfSharp.Drawing.XFontStyleEx.Regular, PdfSharp.Drawing.XPdfFontOptions.UnicodeDefault);
                var r = Convert.ToInt32(options.Color.Substring(1, 2), 16);
                var g = Convert.ToInt32(options.Color.Substring(3, 2), 16);
                var b = Convert.ToInt32(options.Color.Substring(5, 2), 16);
                var brush = new PdfSharp.Drawing.XSolidBrush(PdfSharp.Drawing.XColor.FromArgb(255, r, g, b));
                var margin = 36.0;

                for (int i = 0; i < output.PageCount; i++)
                {
                    var page = output.Pages[i];
                    var gfx = PdfSharp.Drawing.XGraphics.FromPdfPage(page, PdfSharp.Drawing.XGraphicsPdfPageOptions.Append);

                    var y = options.IsHeader ? margin : page.Height.Point - margin;

                    var leftText = ResolveHeaderFooterTokens(options.LeftText, i + 1, output.PageCount);
                    var centerText = ResolveHeaderFooterTokens(options.CenterText, i + 1, output.PageCount);
                    var rightText = ResolveHeaderFooterTokens(options.RightText, i + 1, output.PageCount);

                    if (!string.IsNullOrEmpty(leftText))
                    {
                        var fmt = new PdfSharp.Drawing.XStringFormat { Alignment = PdfSharp.Drawing.XStringAlignment.Near };
                        gfx.DrawString(leftText, font, brush, new PdfSharp.Drawing.XPoint(margin, y), fmt);
                    }

                    if (!string.IsNullOrEmpty(centerText))
                    {
                        var fmt = new PdfSharp.Drawing.XStringFormat { Alignment = PdfSharp.Drawing.XStringAlignment.Center };
                        gfx.DrawString(centerText, font, brush, new PdfSharp.Drawing.XPoint(page.Width.Point / 2, y), fmt);
                    }

                    if (!string.IsNullOrEmpty(rightText))
                    {
                        var fmt = new PdfSharp.Drawing.XStringFormat { Alignment = PdfSharp.Drawing.XStringAlignment.Far };
                        gfx.DrawString(rightText, font, brush, new PdfSharp.Drawing.XPoint(page.Width.Point - margin, y), fmt);
                    }

                    gfx.Dispose();
                }

                output.Save(outputPath);
                return true;
            });
        }
        catch (Exception ex)
        {
            LogOperationError("AddHeaderFooter", filePath, ex);
            return false;
        }
    }

    public async Task<List<string>> SplitAllPagesAsync(string filePath, string outputFolder, string namingPattern)
    {
        var results = new List<string>();
        try
        {
            return await Task.Run(() =>
            {
                using var source = PdfReader.Open(filePath, PdfDocumentOpenMode.Import);
                var baseName = Path.GetFileNameWithoutExtension(filePath);

                for (int i = 0; i < source.PageCount; i++)
                {
                    var outputDoc = new PdfDocument();
                    outputDoc.AddPage(source.Pages[i]);

                    var fileName = namingPattern
                        .Replace("{original}", baseName)
                        .Replace("{n}", (i + 1).ToString());
                    if (!fileName.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase))
                        fileName += ".pdf";

                    var outputPath = Path.Combine(outputFolder, fileName);
                    outputDoc.Save(outputPath);
                    results.Add(outputPath);
                }

                return results;
            });
        }
        catch (Exception ex)
        {
            LogOperationError("SplitAllPages", filePath, ex);
            return results;
        }
    }

    private static string ResolveHeaderFooterTokens(string text, int pageNumber, int totalPages)
    {
        return text
            .Replace("{n}", pageNumber.ToString())
            .Replace("{total}", totalPages.ToString())
            .Replace("{date}", DateTime.Now.ToString("yyyy-MM-dd"));
    }

    public async Task<bool> ApplyLayersAsync(string filePath, string outputPath, IList<DocumentLayer> layers)
    {
        try
        {
            return await Task.Run(() =>
            {
                var processingPath = GetTempPath(filePath);
                File.Copy(filePath, processingPath, true);
                try
                {
                    using var document = PdfReader.Open(processingPath, PdfDocumentOpenMode.Modify);
                    var fo = new PdfSharp.Drawing.XPdfFontOptions(PdfSharp.Pdf.PdfFontEncoding.Unicode);
                    foreach (var layer in layers)
                    {
                        if (!layer.IsVisible) continue;
                        var tp = layer.TargetPages?.Count > 0
                            ? layer.TargetPages.Distinct().Where(p => p >= 1 && p <= document.PageCount).ToHashSet()
                            : null;
                        switch (layer)
                        {
                            case WatermarkLayer wl: ApplyWatermarkToDoc(document, wl.Options, tp, fo); break;
                            case PageNumbersLayer pnl: ApplyPageNumbersToDoc(document, pnl.Options, fo); break;
                            case StampLayer sl: ApplyStampToDoc(document, sl.StampType, sl.Opacity, tp, fo); break;
                            case HeaderFooterLayer hfl: ApplyHeaderFooterToDoc(document, hfl.Options, fo); break;
                        }
                    }
                    document.Save(outputPath);
                    CleanupTempFile(processingPath);
                    return true;
                }
                catch { CleanupTempFile(processingPath); throw; }
            });
        }
        catch (Exception ex) { LogOperationError("ApplyLayers", filePath, ex); return false; }
    }

    private static void ApplyWatermarkToDoc(PdfDocument doc, WatermarkOptions opt, HashSet<int>? tp, PdfSharp.Drawing.XPdfFontOptions fo)
    {
        var font = new PdfSharp.Drawing.XFont("Helvetica", opt.FontSize, PdfSharp.Drawing.XFontStyleEx.Regular, fo);
        var r = Convert.ToInt32(opt.Color.Substring(1, 2), 16);
        var g = Convert.ToInt32(opt.Color.Substring(3, 2), 16);
        var b = Convert.ToInt32(opt.Color.Substring(5, 2), 16);
        var opacity = Math.Clamp(opt.Opacity, 0.0, 1.0);
        var bR = (int)Math.Round((r * opacity) + (255 * (1.0 - opacity)));
        var bG = (int)Math.Round((g * opacity) + (255 * (1.0 - opacity)));
        var bB = (int)Math.Round((b * opacity) + (255 * (1.0 - opacity)));
        var brush = new PdfSharp.Drawing.XSolidBrush(PdfSharp.Drawing.XColor.FromArgb(255, bR, bG, bB));
        for (int i = 0; i < doc.PageCount; i++)
        {
            if (tp != null && !tp.Contains(i + 1)) continue;
            var page = doc.Pages[i];
            var gfx = PdfSharp.Drawing.XGraphics.FromPdfPage(page, PdfSharp.Drawing.XGraphicsPdfPageOptions.Prepend);
            var state = gfx.Save();
            gfx.TranslateTransform(page.Width.Point / 2, page.Height.Point / 2);
            gfx.RotateTransform(opt.Rotation);
            var size = gfx.MeasureString(opt.Text, font);
            gfx.DrawString(opt.Text, font, brush, new PdfSharp.Drawing.XPoint(-size.Width / 2, size.Height / 4));
            gfx.Restore(state);
            gfx.Dispose();
        }
    }

    private static void ApplyPageNumbersToDoc(PdfDocument doc, PageNumberOptions opt, PdfSharp.Drawing.XPdfFontOptions fo)
    {
        var font = new PdfSharp.Drawing.XFont("Helvetica", opt.FontSize, PdfSharp.Drawing.XFontStyleEx.Regular, fo);
        var r = Convert.ToInt32(opt.Color.Substring(1, 2), 16);
        var g = Convert.ToInt32(opt.Color.Substring(3, 2), 16);
        var b = Convert.ToInt32(opt.Color.Substring(5, 2), 16);
        var brush = new PdfSharp.Drawing.XSolidBrush(PdfSharp.Drawing.XColor.FromArgb(255, r, g, b));
        var margin = 36.0;
        for (int i = 0; i < doc.PageCount; i++)
        {
            var page = doc.Pages[i];
            var gfx = PdfSharp.Drawing.XGraphics.FromPdfPage(page, PdfSharp.Drawing.XGraphicsPdfPageOptions.Append);
            var pageNum = opt.StartNumber + i;
            var text = opt.Format.Replace("{n}", pageNum.ToString()).Replace("{total}", doc.PageCount.ToString());
            double x, y;
            var fmt = new PdfSharp.Drawing.XStringFormat();
            switch (opt.Position)
            {
                case PageNumberPosition.BottomLeft: x = margin; y = page.Height.Point - margin; fmt.Alignment = PdfSharp.Drawing.XStringAlignment.Near; break;
                case PageNumberPosition.BottomRight: x = page.Width.Point - margin; y = page.Height.Point - margin; fmt.Alignment = PdfSharp.Drawing.XStringAlignment.Far; break;
                case PageNumberPosition.TopCenter: x = page.Width.Point / 2; y = margin; fmt.Alignment = PdfSharp.Drawing.XStringAlignment.Center; break;
                case PageNumberPosition.TopLeft: x = margin; y = margin; fmt.Alignment = PdfSharp.Drawing.XStringAlignment.Near; break;
                case PageNumberPosition.TopRight: x = page.Width.Point - margin; y = margin; fmt.Alignment = PdfSharp.Drawing.XStringAlignment.Far; break;
                default: x = page.Width.Point / 2; y = page.Height.Point - margin; fmt.Alignment = PdfSharp.Drawing.XStringAlignment.Center; break;
            }
            gfx.DrawString(text, font, brush, new PdfSharp.Drawing.XPoint(x, y), fmt);
            gfx.Dispose();
        }
    }

    private static void ApplyStampToDoc(PdfDocument doc, StampType stampType, double opacity, HashSet<int>? tp, PdfSharp.Drawing.XPdfFontOptions fo)
    {
        var stampText = stampType switch { StampType.Approved => "APPROVED", StampType.Draft => "DRAFT", StampType.Confidential => "CONFIDENTIAL", StampType.Paid => "PAID", _ => "DRAFT" };
        var o = (int)(Math.Clamp(opacity, 0.0, 1.0) * 255);
        var stampColor = stampType switch
        {
            StampType.Approved => PdfSharp.Drawing.XColor.FromArgb(o, 0, 128, 0),
            StampType.Draft => PdfSharp.Drawing.XColor.FromArgb(o, 128, 128, 128),
            StampType.Confidential => PdfSharp.Drawing.XColor.FromArgb(o, 200, 0, 0),
            StampType.Paid => PdfSharp.Drawing.XColor.FromArgb(o, 0, 0, 200),
            _ => PdfSharp.Drawing.XColor.FromArgb(o, 128, 128, 128)
        };
        var font = new PdfSharp.Drawing.XFont("Helvetica", 60, PdfSharp.Drawing.XFontStyleEx.Bold, fo);
        var brush = new PdfSharp.Drawing.XSolidBrush(stampColor);
        var pen = new PdfSharp.Drawing.XPen(stampColor, 3);
        for (int i = 0; i < doc.PageCount; i++)
        {
            if (tp != null && !tp.Contains(i + 1)) continue;
            var page = doc.Pages[i];
            var gfx = PdfSharp.Drawing.XGraphics.FromPdfPage(page, PdfSharp.Drawing.XGraphicsPdfPageOptions.Append);
            var state = gfx.Save();
            gfx.TranslateTransform(page.Width.Point / 2, page.Height.Point / 2);
            gfx.RotateTransform(-30);
            var size = gfx.MeasureString(stampText, font);
            gfx.DrawRectangle(pen, new PdfSharp.Drawing.XRect(-size.Width / 2 - 20, -size.Height / 2 - 10, size.Width + 40, size.Height + 20));
            gfx.DrawString(stampText, font, brush, new PdfSharp.Drawing.XPoint(-size.Width / 2, size.Height / 4));
            gfx.Restore(state);
            gfx.Dispose();
        }
    }

    private static void ApplyHeaderFooterToDoc(PdfDocument doc, HeaderFooterOptions opt, PdfSharp.Drawing.XPdfFontOptions fo)
    {
        var font = new PdfSharp.Drawing.XFont("Helvetica", opt.FontSize, PdfSharp.Drawing.XFontStyleEx.Regular, fo);
        var r = Convert.ToInt32(opt.Color.Substring(1, 2), 16);
        var g = Convert.ToInt32(opt.Color.Substring(3, 2), 16);
        var b = Convert.ToInt32(opt.Color.Substring(5, 2), 16);
        var brush = new PdfSharp.Drawing.XSolidBrush(PdfSharp.Drawing.XColor.FromArgb(255, r, g, b));
        var margin = 36.0;
        for (int i = 0; i < doc.PageCount; i++)
        {
            var page = doc.Pages[i];
            var gfx = PdfSharp.Drawing.XGraphics.FromPdfPage(page, PdfSharp.Drawing.XGraphicsPdfPageOptions.Append);
            var y = opt.IsHeader ? margin : page.Height.Point - margin;
            var left = ResolveHeaderFooterTokens(opt.LeftText, i + 1, doc.PageCount);
            var center = ResolveHeaderFooterTokens(opt.CenterText, i + 1, doc.PageCount);
            var right = ResolveHeaderFooterTokens(opt.RightText, i + 1, doc.PageCount);
            if (!string.IsNullOrEmpty(left))
                gfx.DrawString(left, font, brush, new PdfSharp.Drawing.XPoint(margin, y), new PdfSharp.Drawing.XStringFormat { Alignment = PdfSharp.Drawing.XStringAlignment.Near });
            if (!string.IsNullOrEmpty(center))
                gfx.DrawString(center, font, brush, new PdfSharp.Drawing.XPoint(page.Width.Point / 2, y), new PdfSharp.Drawing.XStringFormat { Alignment = PdfSharp.Drawing.XStringAlignment.Center });
            if (!string.IsNullOrEmpty(right))
                gfx.DrawString(right, font, brush, new PdfSharp.Drawing.XPoint(page.Width.Point - margin, y), new PdfSharp.Drawing.XStringFormat { Alignment = PdfSharp.Drawing.XStringAlignment.Far });
            gfx.Dispose();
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

    public async Task<List<PdfBookmark>> GetBookmarksAsync(string filePath)
    {
        try
        {
            return await Task.Run(() =>
            {
                var bookmarks = new List<PdfBookmark>();
                using var document = PdfReader.Open(filePath, PdfDocumentOpenMode.Import);

                if (document.Outlines == null || document.Outlines.Count == 0)
                    return bookmarks;

                foreach (var outline in document.Outlines)
                {
                    var bookmark = ConvertOutlineToBookmark(outline, document, null, 0);
                    if (bookmark != null)
                        bookmarks.Add(bookmark);
                }

                return bookmarks;
            });
        }
        catch (Exception ex)
        {
            LogOperationError("GetBookmarks", filePath, ex);
            return new List<PdfBookmark>();
        }
    }

    private PdfBookmark? ConvertOutlineToBookmark(PdfOutline outline, PdfDocument document, PdfBookmark? parent, int level)
    {
        try
        {
            var bookmark = new PdfBookmark
            {
                Title = outline.Title ?? "Untitled",
                Level = level,
                Parent = parent
            };

            // Try to get page number from destination
            if (outline.DestinationPage != null)
            {
                var pageIndex = -1;
                for (int i = 0; i < document.Pages.Count; i++)
                {
                    if (document.Pages[i] == outline.DestinationPage)
                    {
                        pageIndex = i;
                        break;
                    }
                }
                bookmark.PageNumber = pageIndex >= 0 ? pageIndex + 1 : 1;
            }

            // Process children
            if (outline.Outlines != null && outline.Outlines.Count > 0)
            {
                foreach (var childOutline in outline.Outlines)
                {
                    var childBookmark = ConvertOutlineToBookmark(childOutline, document, bookmark, level + 1);
                    if (childBookmark != null)
                        bookmark.Children.Add(childBookmark);
                }
            }

            return bookmark;
        }
        catch
        {
            return null;
        }
    }

    public async Task<bool> SaveBookmarksAsync(string filePath, string outputPath, IList<PdfBookmark> bookmarks)
    {
        try
        {
            return await Task.Run(() =>
            {
                using var document = PdfReader.Open(filePath, PdfDocumentOpenMode.Modify);

                // Clear existing outlines
                document.Outlines.Clear();

                // Add new bookmarks
                foreach (var bookmark in bookmarks)
                {
                    AddBookmarkToDocument(document, bookmark, document.Outlines);
                }

                document.Save(outputPath);
                return true;
            });
        }
        catch (Exception ex)
        {
            LogOperationError("SaveBookmarks", filePath, ex);
            return false;
        }
    }

    private void AddBookmarkToDocument(PdfDocument document, PdfBookmark bookmark, PdfOutlineCollection outlines)
    {
        try
        {
            var outline = outlines.Add(bookmark.Title, document.Pages[bookmark.PageNumber - 1]);

            // Add children recursively
            foreach (var child in bookmark.Children)
            {
                AddBookmarkToDocument(document, child, outline.Outlines);
            }
        }
        catch (Exception ex)
        {
            Trace.TraceError($"Failed to add bookmark '{bookmark.Title}': {ex.Message}");
        }
    }
}
