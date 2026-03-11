using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Platform.Storage;
using CommunityToolkit.Mvvm.ComponentModel;
using PdfToolbox.Models;
using PdfToolbox.Services;

namespace PdfToolbox.ViewModels;

public partial class WatermarkViewModel : ViewModelBase
{
    private readonly IPdfService _pdfService;
    private readonly string _filePath;

    [ObservableProperty]
    private string _text = "CONFIDENTIAL";

    [ObservableProperty]
    private double _fontSize = 48;

    [ObservableProperty]
    private double _opacity = 0.3;

    [ObservableProperty]
    private double _rotation = -45;

    [ObservableProperty]
    private string _color = "#808080";

    [ObservableProperty]
    private string _statusMessage = string.Empty;

    public string FileName { get; }

    public WatermarkViewModel(IPdfService pdfService, string filePath)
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
            Title = "Save Watermarked PDF",
            SuggestedFileName = System.IO.Path.GetFileNameWithoutExtension(_filePath) + "_watermarked.pdf",
            FileTypeChoices = new[] { new FilePickerFileType("PDF Files") { Patterns = new[] { "*.pdf" } } },
            DefaultExtension = "pdf"
        });
        if (file?.Path is null) return null;

        StatusMessage = "Applying watermark...";
        var options = new WatermarkOptions
        {
            Text = Text,
            FontSize = FontSize,
            Opacity = Opacity,
            Rotation = Rotation,
            Color = Color
        };

        var outputPath = file.Path.LocalPath;
        var result = await _pdfService.AddWatermarkAsync(_filePath, outputPath, options);
        StatusMessage = result ? "Watermark applied" : "Failed to apply watermark";
        return result ? outputPath : null;
    }
}
