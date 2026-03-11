using System;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Platform.Storage;
using CommunityToolkit.Mvvm.ComponentModel;
using PdfToolbox.Models;
using PdfToolbox.Services;

namespace PdfToolbox.ViewModels;

public partial class StampViewModel : ViewModelBase
{
    private readonly IPdfService _pdfService;
    private readonly string _filePath;

    [ObservableProperty]
    private StampType _selectedStamp = StampType.Draft;

    [ObservableProperty]
    private double _opacity = 0.3;

    [ObservableProperty]
    private string _statusMessage = "Choose a stamp type and opacity";

    [ObservableProperty]
    private bool _isProcessing;

    /// <summary>
    /// The resulting layer created by ApplyAsync. Read by MainWindowViewModel.
    /// </summary>
    public StampLayer? ResultLayer { get; private set; }

    public StampViewModel(IPdfService pdfService, string filePath)
    {
        _pdfService = pdfService;
        _filePath = filePath;
    }

    public async Task<string?> ApplyAsync(Window owner)
    {
        ResultLayer = new StampLayer
        {
            Name = $"Stamp: {SelectedStamp}",
            StampType = SelectedStamp,
            Opacity = Opacity
        };

        StatusMessage = "Layer created";
        await Task.CompletedTask;
        return _filePath;
    }
}
