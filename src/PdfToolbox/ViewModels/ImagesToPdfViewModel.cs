using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Input;
using Avalonia.Controls;
using Avalonia.Platform.Storage;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PdfToolbox.Services;

namespace PdfToolbox.ViewModels;

public partial class ImagesToPdfViewModel : ViewModelBase
{
    private readonly IPdfService _pdfService;

    [ObservableProperty]
    private ObservableCollection<string> _imagePaths = new();

    [ObservableProperty]
    private string _statusMessage = "Add images to combine into a PDF";

    [ObservableProperty]
    private bool _isProcessing;

    public string ImageCountText => ImagePaths.Count == 0
        ? "No images added"
        : $"{ImagePaths.Count} image(s) ready";

    public ImagesToPdfViewModel(IPdfService pdfService)
    {
        _pdfService = pdfService;
    }

    public async Task AddImagesAsync(Window owner)
    {
        var files = await owner.StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
        {
            Title = "Select Images",
            AllowMultiple = true,
            FileTypeFilter = new[]
            {
                new FilePickerFileType("Images") { Patterns = new[] { "*.png", "*.jpg", "*.jpeg", "*.bmp", "*.gif", "*.tiff", "*.tif" } }
            }
        });

        foreach (var file in files)
        {
            var path = file.Path.LocalPath;
            if (!ImagePaths.Contains(path))
                ImagePaths.Add(path);
        }

        OnPropertyChanged(nameof(ImageCountText));
    }

    public void RemoveImage(string path)
    {
        ImagePaths.Remove(path);
        OnPropertyChanged(nameof(ImageCountText));
    }

    public void MoveImageUp(string path)
    {
        var idx = ImagePaths.IndexOf(path);
        if (idx > 0) ImagePaths.Move(idx, idx - 1);
    }

    public void MoveImageDown(string path)
    {
        var idx = ImagePaths.IndexOf(path);
        if (idx >= 0 && idx < ImagePaths.Count - 1) ImagePaths.Move(idx, idx + 1);
    }

    public async Task<string?> CreatePdfAsync(Window owner)
    {
        if (ImagePaths.Count == 0) { StatusMessage = "No images to convert"; return null; }

        var file = await owner.StorageProvider.SaveFilePickerAsync(new FilePickerSaveOptions
        {
            Title = "Save PDF",
            SuggestedFileName = "images.pdf",
            FileTypeChoices = new[] { new FilePickerFileType("PDF Files") { Patterns = new[] { "*.pdf" } } },
            DefaultExtension = "pdf"
        });

        if (file?.Path is null) return null;

        IsProcessing = true;
        StatusMessage = "Creating PDF from images...";

        try
        {
            var outputPath = file.Path.LocalPath;
            var success = await _pdfService.ImagesToPdfAsync(ImagePaths.ToList(), outputPath);

            if (success)
            {
                StatusMessage = $"Created PDF with {ImagePaths.Count} page(s)";
                return outputPath;
            }

            StatusMessage = "Error: Failed to create PDF";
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
