using Avalonia.Controls;
using Avalonia.Input;
using PdfToolbox.Models;
using PdfToolbox.ViewModels;

namespace PdfToolbox.Views;

public partial class MergeWindow : Window
{
    public MergeWindow()
    {
        InitializeComponent();
    }

    public MergeWindow(MergeViewModel viewModel) : this()
    {
        DataContext = viewModel;
        viewModel.SetStorageProvider(StorageProvider);
        viewModel.MergeCompleted += (_, path) =>
        {
            Close(path);
        };
    }

    private void FileItem_OnPointerPressed(object? sender, PointerPressedEventArgs e)
    {
        if (sender is Border border && border.DataContext is MergeFileInfo file && DataContext is MergeViewModel vm)
        {
            foreach (var f in vm.Files)
                f.IsSelected = false;
            file.IsSelected = true;
        }
    }
}
