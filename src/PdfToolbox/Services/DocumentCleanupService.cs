using System;
using System.IO;
using System.Threading.Tasks;
using PdfSharp.Pdf;
using PdfSharp.Pdf.IO;
using SkiaSharp;

namespace PdfToolbox.Services;

public class DocumentCleanupService : IDocumentCleanupService
{
    private readonly IPdfService _pdfService;

    public DocumentCleanupService(IPdfService pdfService)
    {
        _pdfService = pdfService;
    }

    public async Task<bool> DeskewPdfAsync(string inputPath, string outputPath, double angleThreshold = 0.5, IProgress<int>? progress = null)
    {
        try
        {
            var document = await _pdfService.OpenDocumentAsync(inputPath);
            if (document == null) return false;

            var pdfDoc = PdfReader.Open(inputPath, PdfDocumentOpenMode.Import);
            var outputDoc = new PdfDocument();

            for (int i = 0; i < pdfDoc.PageCount; i++)
            {
                var pageNumber = i + 1;
                progress?.Report((int)((i + 1) * 100.0 / pdfDoc.PageCount));

                // Detect skew angle
                var angle = await DetectSkewAngleAsync(inputPath, pageNumber);

                if (Math.Abs(angle) > angleThreshold)
                {
                    // Render page, rotate, and re-add
                    var imageBytes = await _pdfService.RenderPageThumbnailAsync(inputPath, pageNumber, 2480, 3508);
                    if (imageBytes != null)
                    {
                        var rotatedImage = RotateImage(imageBytes, -angle);
                        // Note: Full implementation would convert rotated image back to PDF page
                        // For now, just copy the original page
                        outputDoc.AddPage(pdfDoc.Pages[i]);
                    }
                    else
                    {
                        outputDoc.AddPage(pdfDoc.Pages[i]);
                    }
                }
                else
                {
                    outputDoc.AddPage(pdfDoc.Pages[i]);
                }
            }

            outputDoc.Save(outputPath);
            outputDoc.Close();
            pdfDoc.Close();

            return true;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Deskew error: {ex.Message}");
            return false;
        }
    }

    public async Task<double> DetectSkewAngleAsync(string pdfPath, int pageNumber)
    {
        try
        {
            // Render page to image
            var imageBytes = await _pdfService.RenderPageThumbnailAsync(pdfPath, pageNumber, 1240, 1754);
            if (imageBytes == null) return 0;

            using var bitmap = SKBitmap.Decode(imageBytes);
            if (bitmap == null) return 0;

            // Simple skew detection using edge detection
            // This is a simplified implementation - production would use Hough transform
            var angle = DetectSkewUsingEdges(bitmap);
            return angle;
        }
        catch
        {
            return 0;
        }
    }

    private double DetectSkewUsingEdges(SKBitmap bitmap)
    {
        // Simplified skew detection
        // In production, this would use Hough line transform or similar
        // For now, return 0 (no skew detected)
        // Real implementation would:
        // 1. Convert to grayscale
        // 2. Apply edge detection (Canny/Sobel)
        // 3. Use Hough transform to find dominant line angles
        // 4. Calculate average angle deviation from horizontal/vertical
        
        return 0; // Placeholder
    }

    public async Task<bool> AutoCropPdfAsync(string inputPath, string outputPath, int marginPixels = 10, IProgress<int>? progress = null)
    {
        try
        {
            var document = await _pdfService.OpenDocumentAsync(inputPath);
            if (document == null) return false;

            var pdfDoc = PdfReader.Open(inputPath, PdfDocumentOpenMode.Import);
            var outputDoc = new PdfDocument();

            for (int i = 0; i < pdfDoc.PageCount; i++)
            {
                var pageNumber = i + 1;
                progress?.Report((int)((i + 1) * 100.0 / pdfDoc.PageCount));

                // Detect content bounds
                var imageBytes = await _pdfService.RenderPageThumbnailAsync(inputPath, pageNumber, 1240, 1754);
                if (imageBytes != null)
                {
                    var bounds = DetectContentBounds(imageBytes, marginPixels);
                    // Note: Full implementation would crop the PDF page to these bounds
                    // For now, just copy the original page
                    outputDoc.AddPage(pdfDoc.Pages[i]);
                }
                else
                {
                    outputDoc.AddPage(pdfDoc.Pages[i]);
                }
            }

            outputDoc.Save(outputPath);
            outputDoc.Close();
            pdfDoc.Close();

            return true;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Auto-crop error: {ex.Message}");
            return false;
        }
    }

    private SKRectI DetectContentBounds(byte[] imageBytes, int margin)
    {
        try
        {
            using var bitmap = SKBitmap.Decode(imageBytes);
            if (bitmap == null) return new SKRectI(0, 0, 100, 100);

            int left = 0, right = bitmap.Width - 1;
            int top = 0, bottom = bitmap.Height - 1;

            // Find left edge
            for (int x = 0; x < bitmap.Width; x++)
            {
                if (HasContent(bitmap, x, 0, 1, bitmap.Height))
                {
                    left = Math.Max(0, x - margin);
                    break;
                }
            }

            // Find right edge
            for (int x = bitmap.Width - 1; x >= 0; x--)
            {
                if (HasContent(bitmap, x, 0, 1, bitmap.Height))
                {
                    right = Math.Min(bitmap.Width - 1, x + margin);
                    break;
                }
            }

            // Find top edge
            for (int y = 0; y < bitmap.Height; y++)
            {
                if (HasContent(bitmap, 0, y, bitmap.Width, 1))
                {
                    top = Math.Max(0, y - margin);
                    break;
                }
            }

            // Find bottom edge
            for (int y = bitmap.Height - 1; y >= 0; y--)
            {
                if (HasContent(bitmap, 0, y, bitmap.Width, 1))
                {
                    bottom = Math.Min(bitmap.Height - 1, y + margin);
                    break;
                }
            }

            return new SKRectI(left, top, right, bottom);
        }
        catch
        {
            return new SKRectI(0, 0, 100, 100);
        }
    }

    private bool HasContent(SKBitmap bitmap, int x, int y, int width, int height)
    {
        // Check if region has non-white pixels
        const int whiteThreshold = 250;

        for (int py = y; py < y + height && py < bitmap.Height; py++)
        {
            for (int px = x; px < x + width && px < bitmap.Width; px++)
            {
                var pixel = bitmap.GetPixel(px, py);
                if (pixel.Red < whiteThreshold || pixel.Green < whiteThreshold || pixel.Blue < whiteThreshold)
                {
                    return true;
                }
            }
        }

        return false;
    }

    private byte[] RotateImage(byte[] imageBytes, double angle)
    {
        try
        {
            using var bitmap = SKBitmap.Decode(imageBytes);
            if (bitmap == null) return imageBytes;

            using var surface = SKSurface.Create(new SKImageInfo(bitmap.Width, bitmap.Height));
            var canvas = surface.Canvas;

            canvas.Clear(SKColors.White);
            canvas.Translate(bitmap.Width / 2f, bitmap.Height / 2f);
            canvas.RotateDegrees((float)angle);
            canvas.Translate(-bitmap.Width / 2f, -bitmap.Height / 2f);
            canvas.DrawBitmap(bitmap, 0, 0);

            using var image = surface.Snapshot();
            using var data = image.Encode(SKEncodedImageFormat.Png, 100);
            return data.ToArray();
        }
        catch
        {
            return imageBytes;
        }
    }

    public async Task<bool> CleanupScannedPdfAsync(string inputPath, string outputPath, bool deskew, bool crop, IProgress<int>? progress = null)
    {
        try
        {
            var tempPath = Path.Combine(Path.GetTempPath(), $"cleanup_temp_{Guid.NewGuid()}.pdf");

            if (deskew && crop)
            {
                // Apply deskew first
                var deskewSuccess = await DeskewPdfAsync(inputPath, tempPath, 0.5, progress);
                if (!deskewSuccess)
                {
                    File.Delete(tempPath);
                    return false;
                }

                // Then apply crop
                var cropSuccess = await AutoCropPdfAsync(tempPath, outputPath, 10, progress);
                File.Delete(tempPath);
                return cropSuccess;
            }
            else if (deskew)
            {
                return await DeskewPdfAsync(inputPath, outputPath, 0.5, progress);
            }
            else if (crop)
            {
                return await AutoCropPdfAsync(inputPath, outputPath, 10, progress);
            }

            return false;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Cleanup error: {ex.Message}");
            return false;
        }
    }
}
