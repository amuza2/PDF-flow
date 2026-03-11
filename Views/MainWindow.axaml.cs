using Avalonia.Controls;
using Avalonia.Input;
using System.Linq;
using PdfToolbox.Models;
using PdfToolbox.ViewModels;

namespace PdfToolbox.Views;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        AddHandler(DragDrop.DropEvent, Window_OnDrop);
        AddHandler(DragDrop.DragOverEvent, Window_OnDragOver);
    }

    private void PageBorder_OnPointerPressed(object? sender, PointerPressedEventArgs e)
    {
        if (sender is not Border border)
        {
            return;
        }

        if (DataContext is not MainWindowViewModel viewModel)
        {
            return;
        }

        if (border.DataContext is not PageInfo page)
        {
            return;
        }

        var keyModifiers = e.KeyModifiers;
        if (keyModifiers.HasFlag(KeyModifiers.Control))
        {
            viewModel.TogglePageSelection(page);
            return;
        }

        viewModel.SelectPage(page);
    }

    private async void RecentFileBorder_OnPointerPressed(object? sender, PointerPressedEventArgs e)
    {
        if (sender is not Border border)
        {
            return;
        }

        if (DataContext is not MainWindowViewModel viewModel)
        {
            return;
        }

        if (border.DataContext is not string filePath)
        {
            return;
        }

        await viewModel.OpenRecentFileAsync(filePath);
    }

    private void ClearRecentFiles_OnClick(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (DataContext is MainWindowViewModel viewModel)
        {
            viewModel.ClearRecentFiles();
        }
    }

    private void Window_OnDragOver(object? sender, DragEventArgs e)
    {
#pragma warning disable CS0618
        if (e.Data.Contains(DataFormats.Files))
        {
            e.DragEffects = DragDropEffects.Copy;
            return;
        }

        e.DragEffects = DragDropEffects.None;
#pragma warning restore CS0618
    }

    private async void Window_OnDrop(object? sender, DragEventArgs e)
    {
        if (DataContext is not MainWindowViewModel viewModel)
        {
            return;
        }

#pragma warning disable CS0618
        var files = e.Data.GetFiles();
#pragma warning restore CS0618
        var file = files?.FirstOrDefault();
        if (file?.Path is null)
        {
            return;
        }

        await viewModel.OpenFilePathAsync(file.Path.LocalPath);
    }
}