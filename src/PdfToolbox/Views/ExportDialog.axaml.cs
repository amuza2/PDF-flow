using Avalonia.Controls;
using Avalonia.Interactivity;
using PdfToolbox.ViewModels;

namespace PdfToolbox.Views;

public partial class ExportDialog : Window
{
    private readonly ExportViewModel? _viewModel;

    public ExportDialog()
    {
        InitializeComponent();
    }

    public ExportDialog(ExportViewModel viewModel) : this()
    {
        _viewModel = viewModel;
        DataContext = viewModel;
        viewModel.SetStorageProvider(StorageProvider);
        viewModel.ExportFormat = 0;
        viewModel.PageRangeOption = 0;
        viewModel.ExportCompleted += (_, path) =>
        {
            Close(path);
        };
    }

    private void PdfFormat_OnChecked(object? sender, RoutedEventArgs e)
    {
        if (_viewModel != null) _viewModel.ExportFormat = 0;
    }

    private void PngFormat_OnChecked(object? sender, RoutedEventArgs e)
    {
        if (_viewModel != null) _viewModel.ExportFormat = 1;
    }

    private void JpegFormat_OnChecked(object? sender, RoutedEventArgs e)
    {
        if (_viewModel != null) _viewModel.ExportFormat = 2;
    }

    private void TextFormat_OnChecked(object? sender, RoutedEventArgs e)
    {
        if (_viewModel != null) _viewModel.ExportFormat = 3;
    }

    private void AllPages_OnChecked(object? sender, RoutedEventArgs e)
    {
        if (_viewModel != null) _viewModel.PageRangeOption = 0;
    }

    private void SelectedPages_OnChecked(object? sender, RoutedEventArgs e)
    {
        if (_viewModel != null) _viewModel.PageRangeOption = 1;
    }

    private void CustomRange_OnChecked(object? sender, RoutedEventArgs e)
    {
        if (_viewModel != null) _viewModel.PageRangeOption = 2;
    }

    private void CancelButton_OnClick(object? sender, RoutedEventArgs e)
    {
        Close(null);
    }
}
