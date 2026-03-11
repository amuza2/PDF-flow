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

    public StampViewModel(IPdfService pdfService, string filePath)
    {
        _pdfService = pdfService;
        _filePath = filePath;
    }

    public async Task<string?> ApplyAsync(Window owner)
    {
        var file = await owner.StorageProvider.SaveFilePickerAsync(new FilePickerSaveOptions
        {
            Title = "Save Stamped PDF",
            SuggestedFileName = System.IO.Path.GetFileNameWithoutExtension(_filePath) + "_stamped.pdf",
            FileTypeChoices = new[] { new FilePickerFileType("PDF Files") { Patterns = new[] { "*.pdf" } } },
            DefaultExtension = "pdf"
        });

        if (file?.Path is null) return null;

        IsProcessing = true;
        StatusMessage = "Applying stamp...";

        try
        {
            var outputPath = file.Path.LocalPath;
            var success = await _pdfService.AddStampAsync(_filePath, outputPath, SelectedStamp, Opacity);

            if (success)
            {
                StatusMessage = $"Stamp '{SelectedStamp}' applied successfully";
                return outputPath;
            }

            StatusMessage = "Error: Failed to apply stamp";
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
