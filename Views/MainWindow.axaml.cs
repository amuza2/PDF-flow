using Avalonia.Controls;
using PdfToolbox.ViewModels;

namespace PdfToolbox.Views;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        
        if (DataContext is MainWindowViewModel viewModel)
        {
            viewModel.SetStorageProvider(StorageProvider);
        }
    }
}