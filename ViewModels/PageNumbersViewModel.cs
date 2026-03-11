using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Platform.Storage;
using CommunityToolkit.Mvvm.ComponentModel;
using PdfToolbox.Models;
using PdfToolbox.Services;

namespace PdfToolbox.ViewModels;

public partial class PageNumbersViewModel : ViewModelBase
{
    private readonly IPdfService _pdfService;
    private readonly string _filePath;

    [ObservableProperty]
    private PageNumberPosition _position = PageNumberPosition.BottomCenter;

    [ObservableProperty]
    private double _fontSize = 12;

    [ObservableProperty]
    private string _format = "{n}";

    [ObservableProperty]
    private int _startNumber = 1;

    [ObservableProperty]
    private string _color = "#000000";

    [ObservableProperty]
    private string _statusMessage = string.Empty;

    public string FileName { get; }

    public static PageNumberPosition PositionBottomCenter => PageNumberPosition.BottomCenter;
    public static PageNumberPosition PositionBottomLeft => PageNumberPosition.BottomLeft;
    public static PageNumberPosition PositionBottomRight => PageNumberPosition.BottomRight;
    public static PageNumberPosition PositionTopCenter => PageNumberPosition.TopCenter;
    public static PageNumberPosition PositionTopLeft => PageNumberPosition.TopLeft;
    public static PageNumberPosition PositionTopRight => PageNumberPosition.TopRight;

    public PageNumbersViewModel(IPdfService pdfService, string filePath)
    {
        _pdfService = pdfService;
        _filePath = filePath;
        FileName = System.IO.Path.GetFileName(filePath);
    }

    public async Task<string?> ApplyAsync(Window owner)
    {
        var sp = owner.StorageProvider;
        var file = await sp.SaveFilePickerAsync(new FilePickerSaveOptions
        {
            Title = "Save PDF with Page Numbers",
            SuggestedFileName = System.IO.Path.GetFileNameWithoutExtension(_filePath) + "_numbered.pdf",
            FileTypeChoices = new[] { new FilePickerFileType("PDF Files") { Patterns = new[] { "*.pdf" } } },
            DefaultExtension = "pdf"
        });
        if (file?.Path is null) return null;

        StatusMessage = "Adding page numbers...";
        var options = new PageNumberOptions
        {
            Position = Position,
            FontSize = FontSize,
            Format = Format,
            StartNumber = StartNumber,
            Color = Color
        };

        var outputPath = file.Path.LocalPath;
        var result = await _pdfService.AddPageNumbersAsync(_filePath, outputPath, options);
        StatusMessage = result ? "Page numbers added" : "Failed to add page numbers";
        return result ? outputPath : null;
    }
}
