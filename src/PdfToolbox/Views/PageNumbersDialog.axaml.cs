using Avalonia.Controls;
using Avalonia.Interactivity;
using PdfToolbox.Models;
using PdfToolbox.ViewModels;

namespace PdfToolbox.Views;

public partial class PageNumbersDialog : Window
{
    private readonly PageNumbersViewModel _viewModel;

    public PageNumbersDialog() { InitializeComponent(); _viewModel = null!; }

    public PageNumbersDialog(PageNumbersViewModel viewModel)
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

    private void BottomCenter_Checked(object? sender, RoutedEventArgs e) => _viewModel.Position = PageNumberPosition.BottomCenter;
    private void BottomLeft_Checked(object? sender, RoutedEventArgs e) => _viewModel.Position = PageNumberPosition.BottomLeft;
    private void BottomRight_Checked(object? sender, RoutedEventArgs e) => _viewModel.Position = PageNumberPosition.BottomRight;
    private void TopCenter_Checked(object? sender, RoutedEventArgs e) => _viewModel.Position = PageNumberPosition.TopCenter;
    private void TopLeft_Checked(object? sender, RoutedEventArgs e) => _viewModel.Position = PageNumberPosition.TopLeft;
    private void TopRight_Checked(object? sender, RoutedEventArgs e) => _viewModel.Position = PageNumberPosition.TopRight;

    private void Color_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (sender is ComboBox combo && combo.SelectedItem is ComboBoxItem item && item.Tag is string color)
        {
            _viewModel.Color = color;
        }
    }
}
