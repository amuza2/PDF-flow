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

    /// <summary>
    /// The resulting layer created by ApplyAsync. Read by MainWindowViewModel.
    /// </summary>
    public PageNumbersLayer? ResultLayer { get; private set; }

    public PageNumbersViewModel(IPdfService pdfService, string filePath)
    {
        _pdfService = pdfService;
        _filePath = filePath;
        FileName = System.IO.Path.GetFileName(filePath);
    }

    public async Task<string?> ApplyAsync(Window owner)
    {
        var options = new PageNumberOptions
        {
            Position = Position,
            FontSize = FontSize,
            Format = Format,
            StartNumber = StartNumber,
            Color = Color
        };

        ResultLayer = new PageNumbersLayer
        {
            Name = $"Page Numbers ({Position})",
            Options = options
        };

        StatusMessage = "Layer created";
        await Task.CompletedTask;
        return _filePath;
    }
}
