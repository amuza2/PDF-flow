using Avalonia.Controls;
using Avalonia.Interactivity;
using PdfToolbox.ViewModels;

namespace PdfToolbox.Views;

public partial class ExtractDialog : Window
{
    public ExtractDialog()
    {
        InitializeComponent();
    }

    public ExtractDialog(ExtractViewModel viewModel) : this()
    {
        DataContext = viewModel;
        viewModel.SetStorageProvider(StorageProvider);
        viewModel.ExtractCompleted += (_, path) =>
        {
            Close(path);
        };
    }

    private void CancelButton_OnClick(object? sender, RoutedEventArgs e)
    {
        Close(null);
    }
}
