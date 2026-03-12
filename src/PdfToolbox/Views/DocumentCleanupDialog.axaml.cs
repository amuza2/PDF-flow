using Avalonia.Controls;
using Avalonia.Interactivity;
using PdfToolbox.ViewModels;

namespace PdfToolbox.Views;

public partial class DocumentCleanupDialog : Window
{
    public DocumentCleanupDialog()
    {
        InitializeComponent();
    }

    public DocumentCleanupDialog(DocumentCleanupViewModel viewModel) : this()
    {
        DataContext = viewModel;
        viewModel.SetStorageProvider(StorageProvider);
    }

    private void CloseButton_Click(object? sender, RoutedEventArgs e)
    {
        Close();
    }
}
