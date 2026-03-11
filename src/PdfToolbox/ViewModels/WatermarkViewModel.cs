using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Avalonia.Controls;
using CommunityToolkit.Mvvm.ComponentModel;
using PdfToolbox.Models;
using PdfToolbox.Services;

namespace PdfToolbox.ViewModels;

public partial class WatermarkViewModel : ViewModelBase
{
    private readonly IPdfService _pdfService;
    private readonly string _filePath;
    private readonly List<int> _targetPages;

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

    /// <summary>
    /// The resulting layer created by ApplyAsync. Read by MainWindowViewModel.
    /// </summary>
    public WatermarkLayer? ResultLayer { get; private set; }

    public WatermarkViewModel(IPdfService pdfService, string filePath, IEnumerable<int>? targetPages = null)
    {
        _pdfService = pdfService;
        _filePath = filePath;
        _targetPages = targetPages?.Distinct().OrderBy(x => x).ToList() ?? new List<int>();
        FileName = System.IO.Path.GetFileName(filePath);
    }

    public async Task<string?> ApplyAsync(Window owner)
    {
        if (string.IsNullOrWhiteSpace(Text))
        {
            StatusMessage = "Please enter watermark text";
            return null;
        }

        var options = new WatermarkOptions
        {
            Text = Text,
            FontSize = FontSize,
            Opacity = Opacity,
            Rotation = Rotation,
            Color = Color
        };

        ResultLayer = new WatermarkLayer
        {
            Name = $"Watermark: {Text}",
            Options = options,
            TargetPages = _targetPages.Count > 0 ? _targetPages : null
        };

        StatusMessage = "Layer created";
        await Task.CompletedTask;
        return _filePath;
    }
}
