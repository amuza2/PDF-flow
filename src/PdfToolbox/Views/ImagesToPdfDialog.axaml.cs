using Avalonia.Controls;
using Avalonia.Interactivity;
using PdfToolbox.ViewModels;

namespace PdfToolbox.Views;

public partial class ImagesToPdfDialog : Window
{
    private readonly ImagesToPdfViewModel _viewModel;

    public ImagesToPdfDialog() { InitializeComponent(); _viewModel = null!; }

    public ImagesToPdfDialog(ImagesToPdfViewModel viewModel)
    {
        _viewModel = viewModel;
        DataContext = viewModel;
        InitializeComponent();
    }

    private async void AddImages_OnClick(object? sender, RoutedEventArgs e)
    {
        await _viewModel.AddImagesAsync(this);
    }

    private async void CreatePdf_OnClick(object? sender, RoutedEventArgs e)
    {
        var result = await _viewModel.CreatePdfAsync(this);
        if (result != null)
            Close(result);
    }

    private void Cancel_OnClick(object? sender, RoutedEventArgs e)
    {
        Close(null);
    }
}
