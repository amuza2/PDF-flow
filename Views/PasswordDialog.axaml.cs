using Avalonia.Controls;
using Avalonia.Interactivity;
using PdfToolbox.ViewModels;

namespace PdfToolbox.Views;

public partial class PasswordDialog : Window
{
    private readonly PasswordViewModel _viewModel;

    public PasswordDialog() { InitializeComponent(); _viewModel = null!; }

    public PasswordDialog(PasswordViewModel viewModel)
    {
        _viewModel = viewModel;
        DataContext = viewModel;
        InitializeComponent();
    }

    private async void Apply_OnClick(object? sender, RoutedEventArgs e)
    {
        var result = await _viewModel.ApplyAsync(this);
        if (result != null)
            Close(result);
    }

    private void Cancel_OnClick(object? sender, RoutedEventArgs e)
    {
        Close(null);
    }
}
