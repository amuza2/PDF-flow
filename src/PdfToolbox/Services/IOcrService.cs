using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PdfToolbox.Services;

public interface IOcrService
{
    /// <summary>
    /// Perform OCR on a PDF file and create a searchable PDF with text layer
    /// </summary>
    Task<bool> MakePdfSearchableAsync(string inputPath, string outputPath, string language = "eng", IProgress<int>? progress = null);
    
    /// <summary>
    /// Extract text from a PDF page using OCR
    /// </summary>
    Task<string> ExtractTextFromPageAsync(string pdfPath, int pageNumber, string language = "eng");
    
    /// <summary>
    /// Check if Tesseract data files are available for the specified language
    /// </summary>
    bool IsLanguageDataAvailable(string language);
    
    /// <summary>
    /// Get list of available OCR languages
    /// </summary>
    List<string> GetAvailableLanguages();
}
