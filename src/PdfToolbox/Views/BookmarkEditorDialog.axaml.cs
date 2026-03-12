using Avalonia.Controls;
using Avalonia.Interactivity;
using PdfToolbox.ViewModels;

namespace PdfToolbox.Views;

public partial class BookmarkEditorDialog : Window
{
    public BookmarkEditorDialog()
    {
        InitializeComponent();
    }

    public BookmarkEditorDialog(BookmarkEditorViewModel viewModel) : this()
    {
        DataContext = viewModel;
        viewModel.SetStorageProvider(StorageProvider);
    }

    private void CloseButton_Click(object? sender, RoutedEventArgs e)
    {
        Close();
    }
}
