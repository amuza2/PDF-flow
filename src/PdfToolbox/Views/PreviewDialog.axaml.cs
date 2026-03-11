using System;
using Avalonia.Controls;
using Avalonia.Interactivity;
using PdfToolbox.ViewModels;

namespace PdfToolbox.Views;

public partial class PreviewDialog : Window
{
    public PreviewDialog()
    {
        InitializeComponent();
    }

    public PreviewDialog(PreviewViewModel viewModel) : this()
    {
        DataContext = viewModel;
    }

    protected override async void OnOpened(EventArgs e)
    {
        base.OnOpened(e);
        if (DataContext is PreviewViewModel viewModel)
        {
            await viewModel.LoadPageAsync();
        }
    }

    private void Close_OnClick(object? sender, RoutedEventArgs e)
    {
        Close();
    }
}
