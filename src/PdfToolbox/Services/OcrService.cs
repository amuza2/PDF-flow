using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using PdfSharp.Pdf;
using PdfSharp.Pdf.IO;
using Tesseract;

namespace PdfToolbox.Services;

public class OcrService : IOcrService
{
    private readonly string _tessDataPath;
    private readonly IPdfService _pdfService;

    public OcrService(IPdfService pdfService)
    {
        _pdfService = pdfService;
        
        // Try to find tessdata folder in common locations
        var possiblePaths = new[]
        {
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "tessdata"),
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "PdfToolbox", "tessdata"),
            "/usr/share/tesseract-ocr/5/tessdata",
            "/usr/share/tessdata"
        };

        _tessDataPath = possiblePaths.FirstOrDefault(Directory.Exists) ?? possiblePaths[0];
        
        // Create tessdata directory if it doesn't exist
        if (!Directory.Exists(_tessDataPath))
        {
            Directory.CreateDirectory(_tessDataPath);
        }
    }

    public async Task<bool> MakePdfSearchableAsync(string inputPath, string outputPath, string language = "eng", IProgress<int>? progress = null)
    {
        try
        {
            if (!IsLanguageDataAvailable(language))
            {
                throw new Exception($"Language data for '{language}' not found. Please download tessdata files.");
            }

            // Open the PDF
            var document = await _pdfService.OpenDocumentAsync(inputPath);
            if (document == null) return false;

            var pdfDoc = PdfReader.Open(inputPath, PdfDocumentOpenMode.Import);
            var outputDoc = new PdfDocument();

            // Process each page
            for (int i = 0; i < pdfDoc.PageCount; i++)
            {
                var pageNumber = i + 1;
                progress?.Report((int)((i + 1) * 100.0 / pdfDoc.PageCount));

                // Copy the page
                outputDoc.AddPage(pdfDoc.Pages[i]);

                // Extract text using OCR
                var text = await ExtractTextFromPageAsync(inputPath, pageNumber, language);
                
                // Note: Adding invisible text layer to PDF requires more complex implementation
                // For now, we're just copying pages. Full implementation would use iTextSharp or similar
                // to add the OCR text as an invisible layer over the image
            }

            // Save the output
            outputDoc.Save(outputPath);
            outputDoc.Close();
            pdfDoc.Close();

            return true;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"OCR Error: {ex.Message}");
            return false;
        }
    }

    public async Task<string> ExtractTextFromPageAsync(string pdfPath, int pageNumber, string language = "eng")
    {
        try
        {
            if (!IsLanguageDataAvailable(language))
            {
                throw new Exception($"Language data for '{language}' not found.");
            }

            // Render the PDF page to an image
            var imageBytes = await _pdfService.RenderPageThumbnailAsync(pdfPath, pageNumber, 2480, 3508); // A4 at 300 DPI
            if (imageBytes == null) return string.Empty;

            // Save to temporary file for Tesseract
            var tempImagePath = Path.Combine(Path.GetTempPath(), $"ocr_temp_{Guid.NewGuid()}.png");
            await File.WriteAllBytesAsync(tempImagePath, imageBytes);

            try
            {
                // Perform OCR
                using var engine = new TesseractEngine(_tessDataPath, language, EngineMode.Default);
                using var img = Pix.LoadFromFile(tempImagePath);
                using var page = engine.Process(img);
                
                return page.GetText();
            }
            finally
            {
                // Clean up temp file
                if (File.Exists(tempImagePath))
                {
                    File.Delete(tempImagePath);
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"OCR Text Extraction Error: {ex.Message}");
            return string.Empty;
        }
    }

    public bool IsLanguageDataAvailable(string language)
    {
        var trainedDataFile = Path.Combine(_tessDataPath, $"{language}.traineddata");
        return File.Exists(trainedDataFile);
    }

    public List<string> GetAvailableLanguages()
    {
        if (!Directory.Exists(_tessDataPath))
        {
            return new List<string>();
        }

        var languages = Directory.GetFiles(_tessDataPath, "*.traineddata")
            .Select(f => Path.GetFileNameWithoutExtension(f))
            .Where(name => !string.IsNullOrEmpty(name))
            .ToList();

        return languages;
    }
}
