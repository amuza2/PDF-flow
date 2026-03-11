using Avalonia.Controls;
using Avalonia.Interactivity;
using PdfToolbox.Models;
using PdfToolbox.ViewModels;

namespace PdfToolbox.Views;

public partial class StampDialog : Window
{
    private readonly StampViewModel _viewModel;

    public StampDialog() { InitializeComponent(); _viewModel = null!; }

    public StampDialog(StampViewModel viewModel)
    {
        _viewModel = viewModel;
        DataContext = viewModel;
        InitializeComponent();
    }

    private void StampType_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (_viewModel == null) return;
        if (sender is ComboBox combo)
        {
            _viewModel.SelectedStamp = combo.SelectedIndex switch
            {
                0 => StampType.Approved,
                1 => StampType.Draft,
                2 => StampType.Confidential,
                3 => StampType.Paid,
                _ => StampType.Draft
            };
        }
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
