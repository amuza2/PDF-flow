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
    private bool _isHeader = true;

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

    /// <summary>
    /// The resulting layer created by ApplyAsync. Read by MainWindowViewModel.
    /// </summary>
    public HeaderFooterLayer? ResultLayer { get; private set; }

    public async Task<string?> ApplyAsync(Window owner)
    {
        if (string.IsNullOrWhiteSpace(LeftText) && string.IsNullOrWhiteSpace(CenterText) && string.IsNullOrWhiteSpace(RightText))
        {
            StatusMessage = "Please enter at least one text field";
            return null;
        }

        var options = new HeaderFooterOptions
        {
            LeftText = LeftText,
            CenterText = CenterText,
            RightText = RightText,
            IsHeader = IsHeader,
            FontSize = FontSize,
            Color = Color
        };

        ResultLayer = new HeaderFooterLayer
        {
            Name = IsHeader ? "Header" : "Footer",
            Options = options
        };

        StatusMessage = "Layer created";
        await Task.CompletedTask;
        return _filePath;
    }
}
