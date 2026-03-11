using Avalonia.Controls;
using Avalonia.Interactivity;
using PdfToolbox.ViewModels;

namespace PdfToolbox.Views;

public partial class UnlockPdfDialog : Window
{
    private readonly UnlockPdfViewModel _viewModel;

    public UnlockPdfDialog() { InitializeComponent(); _viewModel = null!; }

    public UnlockPdfDialog(UnlockPdfViewModel viewModel)
    {
        _viewModel = viewModel;
        DataContext = viewModel;
        InitializeComponent();
    }

    private async void Unlock_OnClick(object? sender, RoutedEventArgs e)
    {
        var result = await _viewModel.UnlockAsync(this);
        if (result != null)
            Close(result);
    }

    private void Cancel_OnClick(object? sender, RoutedEventArgs e)
    {
        Close(null);
    }
}
