using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Avalonia.Media.Imaging;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PdfToolbox.Models;
using PdfToolbox.Services;

namespace PdfToolbox.ViewModels;

public partial class PreviewViewModel : ViewModelBase
{
    private readonly IPdfService _pdfService;
    private readonly string _filePath;
    private readonly int _totalPages;
    private readonly IList<DocumentLayer>? _layers;

    [ObservableProperty]
    private int _currentPageNumber;

    [ObservableProperty]
    private byte[]? _currentPageImage;

    [ObservableProperty]
    private Bitmap? _currentPageBitmap;

    [ObservableProperty]
    private double _zoomLevel = 1.0;

    [ObservableProperty]
    private bool _isLoading;

    [ObservableProperty]
    private string _statusMessage = string.Empty;

    public string Title => $"Preview - Page {CurrentPageNumber} of {_totalPages}";
    public bool CanGoToPrevious => CurrentPageNumber > 1;
    public bool CanGoToNext => CurrentPageNumber < _totalPages;

    public PreviewViewModel(IPdfService pdfService, string filePath, int startPage, int totalPages, IList<DocumentLayer>? layers = null)
    {
        _pdfService = pdfService;
        _filePath = filePath;
        _currentPageNumber = startPage;
        _totalPages = totalPages;
        _layers = layers;
    }

    public async Task LoadPageAsync()
    {
        IsLoading = true;
        StatusMessage = $"Loading page {CurrentPageNumber}...";

        try
        {
            byte[]? imageBytes;
            
            // Render at higher resolution for preview (300 DPI equivalent)
            // Use layers if available (filters visible in preview)
            // _layers is already filtered to visible layers when passed to constructor
            if (_layers != null && _layers.Count > 0)
            {
                imageBytes = await _pdfService.RenderPageThumbnailWithLayersAsync(
                    _filePath, CurrentPageNumber, 800, 1100, _layers);
            }
            else
            {
                imageBytes = await _pdfService.RenderPageThumbnailAsync(
                    _filePath, CurrentPageNumber, 800, 1100);
            }
            
            if (imageBytes != null)
            {
                CurrentPageImage = imageBytes;
                
                // Force null first to ensure Avalonia detects the change
                CurrentPageBitmap = null;
                
                // Dispose old bitmap before creating new one
                // (already set to null above, but dispose if somehow still exists)
                CurrentPageBitmap?.Dispose();
                
                // Create new bitmap - stream must remain open for Avalonia
                var stream = new System.IO.MemoryStream(imageBytes);
                CurrentPageBitmap = new Bitmap(stream);
                
                StatusMessage = $"Page {CurrentPageNumber} of {_totalPages}";
            }
            else
            {
                StatusMessage = "Failed to load page";
            }
        }
        catch (Exception ex)
        {
            StatusMessage = $"Error: {ex.Message}";
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand(CanExecute = nameof(CanGoToPrevious))]
    private async Task GoToPreviousPageAsync()
    {
        if (CurrentPageNumber > 1)
        {
            CurrentPageNumber--;
            OnPropertyChanged(nameof(Title));
            OnPropertyChanged(nameof(CanGoToPrevious));
            OnPropertyChanged(nameof(CanGoToNext));
            await LoadPageAsync();
        }
    }

    [RelayCommand(CanExecute = nameof(CanGoToNext))]
    private async Task GoToNextPageAsync()
    {
        if (CurrentPageNumber < _totalPages)
        {
            CurrentPageNumber++;
            OnPropertyChanged(nameof(Title));
            OnPropertyChanged(nameof(CanGoToPrevious));
            OnPropertyChanged(nameof(CanGoToNext));
            await LoadPageAsync();
        }
    }

    [RelayCommand]
    private void ZoomIn()
    {
        if (ZoomLevel < 3.0)
        {
            ZoomLevel += 0.25;
        }
    }

    [RelayCommand]
    private void ZoomOut()
    {
        if (ZoomLevel > 0.25)
        {
            ZoomLevel -= 0.25;
        }
    }

    [RelayCommand]
    private void ResetZoom()
    {
        ZoomLevel = 1.0;
    }

    partial void OnCurrentPageNumberChanged(int value)
    {
        OnPropertyChanged(nameof(Title));
        OnPropertyChanged(nameof(CanGoToPrevious));
        OnPropertyChanged(nameof(CanGoToNext));
    }
}
