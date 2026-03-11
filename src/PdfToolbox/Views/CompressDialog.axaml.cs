using Avalonia.Controls;
using Avalonia.Interactivity;
using PdfToolbox.ViewModels;

namespace PdfToolbox.Views;

public partial class CompressDialog : Window
{
    public CompressDialog()
    {
        InitializeComponent();
    }

    public CompressDialog(CompressViewModel viewModel) : this()
    {
        DataContext = viewModel;
        viewModel.SetStorageProvider(StorageProvider);
        viewModel.CompressCompleted += (_, path) =>
        {
            Close(path);
        };
    }

    private void CancelButton_OnClick(object? sender, RoutedEventArgs e)
    {
        Close(null);
    }
}
