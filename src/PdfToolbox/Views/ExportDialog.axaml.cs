using Avalonia.Controls;
using Avalonia.Interactivity;
using PdfToolbox.ViewModels;

namespace PdfToolbox.Views;

public partial class ExportDialog : Window
{
    public ExportDialog()
    {
        InitializeComponent();
    }

    public ExportDialog(ExportViewModel viewModel) : this()
    {
        DataContext = viewModel;
        viewModel.SetStorageProvider(StorageProvider);
        viewModel.ExportCompleted += (_, path) =>
        {
            Close(path);
        };
    }

    private void CancelButton_OnClick(object? sender, RoutedEventArgs e)
    {
        Close(null);
    }
}
