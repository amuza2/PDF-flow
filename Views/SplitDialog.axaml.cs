using Avalonia.Controls;
using Avalonia.Interactivity;
using PdfToolbox.ViewModels;

namespace PdfToolbox.Views;

public partial class SplitDialog : Window
{
    public SplitDialog()
    {
        InitializeComponent();
    }

    public SplitDialog(SplitViewModel viewModel) : this()
    {
        DataContext = viewModel;
        viewModel.SetStorageProvider(StorageProvider);
        viewModel.SplitCompleted += (_, files) =>
        {
            Close(files);
        };
    }

    private void CancelButton_OnClick(object? sender, RoutedEventArgs e)
    {
        Close(null);
    }
}
