using System;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Platform.Storage;
using CommunityToolkit.Mvvm.ComponentModel;
using PdfToolbox.Models;
using PdfToolbox.Services;

namespace PdfToolbox.ViewModels;

public partial class HeaderFooterViewModel : ViewModelBase
{
    private readonly IPdfService _pdfService;
    private readonly string _filePath;

    [ObservableProperty]
    private string _leftText = string.Empty;

    [ObservableProperty]
    private string _centerText = string.Empty;

    [ObservableProperty]
    private string _rightText = string.Empty;

    [ObservableProperty]
    private bool _isHeader;

    [ObservableProperty]
    private double _fontSize = 10;

    [ObservableProperty]
    private string _color = "#000000";

    [ObservableProperty]
    private string _statusMessage = "Configure header or footer text. Tokens: {n}, {total}, {date}";

    [ObservableProperty]
    private bool _isProcessing;

    public HeaderFooterViewModel(IPdfService pdfService, string filePath)
    {
        _pdfService = pdfService;
        _filePath = filePath;
    }

    public async Task<string?> ApplyAsync(Window owner)
    {
        if (string.IsNullOrWhiteSpace(LeftText) && string.IsNullOrWhiteSpace(CenterText) && string.IsNullOrWhiteSpace(RightText))
        {
            StatusMessage = "Please enter at least one text field";
            return null;
        }

        var suffix = IsHeader ? "_header" : "_footer";
        var file = await owner.StorageProvider.SaveFilePickerAsync(new FilePickerSaveOptions
        {
            Title = "Save PDF with Header/Footer",
            SuggestedFileName = System.IO.Path.GetFileNameWithoutExtension(_filePath) + suffix + ".pdf",
            FileTypeChoices = new[] { new FilePickerFileType("PDF Files") { Patterns = new[] { "*.pdf" } } },
            DefaultExtension = "pdf"
        });

        if (file?.Path is null) return null;

        IsProcessing = true;
        StatusMessage = IsHeader ? "Adding header..." : "Adding footer...";

        try
        {
            var outputPath = file.Path.LocalPath;
            var options = new HeaderFooterOptions
            {
                LeftText = LeftText,
                CenterText = CenterText,
                RightText = RightText,
                IsHeader = IsHeader,
                FontSize = FontSize,
                Color = Color
            };

            var success = await _pdfService.AddHeaderFooterAsync(_filePath, outputPath, options);

            if (success)
            {
                StatusMessage = IsHeader ? "Header added successfully" : "Footer added successfully";
                return outputPath;
            }

            StatusMessage = "Error: Failed to add header/footer";
            return null;
        }
        catch (Exception ex)
        {
            StatusMessage = $"Error: {ex.Message}";
            return null;
        }
        finally
        {
            IsProcessing = false;
        }
    }
}
