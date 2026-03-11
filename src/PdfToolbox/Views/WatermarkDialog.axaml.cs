using System;
using Avalonia.Controls;
using Avalonia.Interactivity;
using PdfToolbox.ViewModels;

namespace PdfToolbox.Views;

public partial class WatermarkDialog : Window
{
    private readonly WatermarkViewModel _viewModel;

    public WatermarkDialog() { InitializeComponent(); _viewModel = null!; }

    public WatermarkDialog(WatermarkViewModel viewModel)
    {
        _viewModel = viewModel;
        DataContext = viewModel;
        InitializeComponent();
    }

    private async void Apply_OnClick(object? sender, RoutedEventArgs e)
    {
        var result = await _viewModel.ApplyAsync(this);
        if (result != null)
        {
            Close(result);
        }
        else
        {
        }
    }

    private void Cancel_OnClick(object? sender, RoutedEventArgs e)
    {
        Close(null);
    }

    private void Color_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (sender is ComboBox combo && combo.SelectedItem is ComboBoxItem item && item.Tag is string color)
        {
            _viewModel.Color = color;
        }
    }
}

