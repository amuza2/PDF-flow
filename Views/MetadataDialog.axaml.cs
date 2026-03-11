using Avalonia.Controls;
using Avalonia.Interactivity;
using PdfToolbox.ViewModels;

namespace PdfToolbox.Views;

public partial class MetadataDialog : Window
{
    private readonly MetadataViewModel _viewModel;

    public MetadataDialog() { InitializeComponent(); _viewModel = null!; }

    public MetadataDialog(MetadataViewModel viewModel)
    {
        _viewModel = viewModel;
        DataContext = viewModel;
        InitializeComponent();
    }

    private async void Save_OnClick(object? sender, RoutedEventArgs e)
    {
        var result = await _viewModel.SaveAsync();
        if (result)
            Close(true);
    }

    private void Cancel_OnClick(object? sender, RoutedEventArgs e)
    {
        Close(false);
    }
}
