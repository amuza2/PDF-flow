using System;
using System.Linq;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using CommunityToolkit.Mvvm.Input;
using PdfToolbox.Models;
using PdfToolbox.ViewModels;

#pragma warning disable CS0618 // Suppress obsolete DragDrop API warnings (Avalonia 11.x migration)

namespace PdfToolbox.Views;

public partial class MainWindow : Window
{
    private int _dragStartIndex = -1;

    public MainWindow()
    {
        InitializeComponent();

        AddHandler(DragDrop.DropEvent, Window_OnDrop);
        AddHandler(DragDrop.DragOverEvent, Window_OnDragOver);
        KeyDown += MainWindow_OnKeyDown;
    }

    private async void DocumentSwitcher_OnSelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (DataContext is not MainWindowViewModel viewModel) return;
        if (sender is not ComboBox comboBox) return;
        if (e.AddedItems.Count == 0) return;
        
        var selectedDoc = e.AddedItems[0] as DocumentInfo;
        if (selectedDoc != null && selectedDoc.FilePath != viewModel.CurrentDocument?.FilePath)
        {
            if (viewModel.SwitchDocumentCommand.CanExecute(selectedDoc))
            {
                await ((AsyncRelayCommand<DocumentInfo>)viewModel.SwitchDocumentCommand).ExecuteAsync(selectedDoc);
            }
        }
        else
        {
            // Sync ComboBox selection with current document
            comboBox.SelectedItem = viewModel.CurrentDocument;
        }
    }

    private void MainWindow_OnKeyDown(object? sender, KeyEventArgs e)
    {
        if (DataContext is not MainWindowViewModel viewModel) return;

        // Ctrl+Shift+Alt combinations
        if (e.KeyModifiers == (KeyModifiers.Control | KeyModifiers.Shift | KeyModifiers.Alt))
        {
            switch (e.Key)
            {
                case Key.S: // Export
                    if (viewModel.ExportFileCommand.CanExecute(null))
                        viewModel.ExportFileCommand.Execute(null);
                    e.Handled = true;
                    break;
            }
            return;
        }

        // Ctrl+Shift combinations
        if (e.KeyModifiers == (KeyModifiers.Control | KeyModifiers.Shift))
        {
            switch (e.Key)
            {
                case Key.M: // Split PDF
                    if (viewModel.SplitPdfCommand.CanExecute(null))
                        viewModel.SplitPdfCommand.Execute(null);
                    e.Handled = true;
                    break;
            }
            return;
        }

        // Ctrl only combinations
        if (e.KeyModifiers == KeyModifiers.Control)
        {
            switch (e.Key)
            {
                case Key.O: // Open
                    if (viewModel.OpenFileCommand.CanExecute(null))
                        viewModel.OpenFileCommand.Execute(null);
                    e.Handled = true;
                    break;
                case Key.S: // Save
                    if (viewModel.SaveFileCommand.CanExecute(null))
                        viewModel.SaveFileCommand.Execute(null);
                    e.Handled = true;
                    break;
                case Key.W: // Close Document
                    if (viewModel.CloseDocumentCommand.CanExecute(null))
                        viewModel.CloseDocumentCommand.Execute(null);
                    e.Handled = true;
                    break;
                case Key.Q: // Exit
                    if (viewModel.ExitApplicationCommand.CanExecute(null))
                        viewModel.ExitApplicationCommand.Execute(null);
                    e.Handled = true;
                    break;
                case Key.A: // Select All
                    if (viewModel.SelectAllPagesCommand.CanExecute(null))
                        viewModel.SelectAllPagesCommand.Execute(null);
                    e.Handled = true;
                    break;
                case Key.D: // Deselect All
                    if (viewModel.ClearSelectionCommand.CanExecute(null))
                        viewModel.ClearSelectionCommand.Execute(null);
                    e.Handled = true;
                    break;
                case Key.M: // Merge PDFs
                    if (viewModel.MergePdfsCommand.CanExecute(null))
                        viewModel.MergePdfsCommand.Execute(null);
                    e.Handled = true;
                    break;
                case Key.K: // Compress
                    if (viewModel.CompressPdfCommand.CanExecute(null))
                        viewModel.CompressPdfCommand.Execute(null);
                    e.Handled = true;
                    break;
                case Key.R: // Rotate CW
                    if (viewModel.RotatePageCwCommand.CanExecute(null))
                        viewModel.RotatePageCwCommand.Execute(null);
                    e.Handled = true;
                    break;
                case Key.Z: // Undo
                    if (viewModel.UndoCommand.CanExecute(null))
                        viewModel.UndoCommand.Execute(null);
                    e.Handled = true;
                    break;
                case Key.Y: // Redo
                    if (viewModel.RedoCommand.CanExecute(null))
                        viewModel.RedoCommand.Execute(null);
                    e.Handled = true;
                    break;
            }
            return;
        }

        // No modifier keys
        if (e.KeyModifiers == KeyModifiers.None)
        {
            switch (e.Key)
            {
                case Key.Delete: // Delete Pages
                    if (viewModel.DeletePageCommand.CanExecute(null))
                        viewModel.DeletePageCommand.Execute(null);
                    e.Handled = true;
                    break;
            }
        }
    }

    protected override void OnOpened(EventArgs e)
    {
        base.OnOpened(e);
        if (DataContext is MainWindowViewModel viewModel)
        {
            viewModel.SetStorageProvider(StorageProvider);
            viewModel.SetOwnerWindow(this);
        }
    }

    protected override async void OnClosing(WindowClosingEventArgs e)
    {
        base.OnClosing(e);
        if (DataContext is MainWindowViewModel viewModel)
        {
            if (viewModel.CurrentDocument?.IsModified == true)
            {
                e.Cancel = true;
                var canClose = await viewModel.CanCloseWindowAsync();
                if (canClose)
                {
                    viewModel.CurrentDocument.IsModified = false;
                    Close();
                }
            }
        }
    }

    private void PageBorder_OnPointerPressed(object? sender, PointerPressedEventArgs e)
    {
        if (DataContext is not MainWindowViewModel viewModel)
            return;

        if (sender is not Border border || border.DataContext is not PageInfo page)
            return;

        var point = e.GetCurrentPoint(border);
        
        // Select page on both left-click and right-click
        if (point.Properties.IsLeftButtonPressed)
        {
            if (e.KeyModifiers.HasFlag(KeyModifiers.Shift))
            {
                viewModel.SelectPageRange(page);
            }
            else if (e.KeyModifiers.HasFlag(KeyModifiers.Control))
            {
                viewModel.TogglePageSelection(page);
            }
            else
            {
                viewModel.SelectPage(page);
            }
        }
        else if (point.Properties.IsRightButtonPressed)
        {
            // Right-click: select the page if not already selected
            if (!page.IsSelected)
            {
                viewModel.SelectPage(page);
            }
        }
    }

    private void PageBorder_OnPointerMoved(object? sender, PointerEventArgs e)
    {
        if (DataContext is not MainWindowViewModel viewModel) return;
        if (sender is not Border border || border.DataContext is not PageInfo page) return;

        var point = e.GetCurrentPoint(border);
        if (!point.Properties.IsLeftButtonPressed) return;

        var index = viewModel.Pages.IndexOf(page);
        if (index < 0) return;

        _dragStartIndex = index;

        var dragData = new DataObject();
        dragData.Set("PageDragIndex", index.ToString());

#pragma warning disable CS4014
        DragDrop.DoDragDrop(e, dragData, DragDropEffects.Move);
#pragma warning restore CS4014
    }

    private async void PageBorder_OnDrop(object? sender, DragEventArgs e)
    {
        if (DataContext is not MainWindowViewModel viewModel) return;
        if (sender is not Border border || border.DataContext is not PageInfo targetPage) return;

        if (e.Data.Contains("PageDragIndex"))
        {
            // Clear all drop indicators
            foreach (var page in viewModel.Pages)
            {
                page.ShowDropIndicatorBefore = false;
            }
            
            var fromStr = e.Data.Get("PageDragIndex") as string;
            if (int.TryParse(fromStr, out var fromIndex))
            {
                var toIndex = viewModel.Pages.IndexOf(targetPage);
                if (toIndex >= 0 && fromIndex != toIndex)
                {
                    await viewModel.MovePageByDragAsync(fromIndex, toIndex);
                }
            }
            e.Handled = true;
        }
    }

    private void PageBorder_OnDragOver(object? sender, DragEventArgs e)
    {
        if (DataContext is not MainWindowViewModel viewModel) return;
        
        if (e.Data.Contains("PageDragIndex"))
        {
            e.DragEffects = DragDropEffects.Move;
            
            // Show drop indicator
            if (sender is Border border && border.DataContext is PageInfo targetPage)
            {
                // Clear all drop indicators first
                foreach (var page in viewModel.Pages)
                {
                    page.ShowDropIndicatorBefore = false;
                }
                
                // Show indicator at target position
                targetPage.ShowDropIndicatorBefore = true;
            }
        }
        else
        {
            e.DragEffects = DragDropEffects.None;
        }
    }

    private async void Window_OnDrop(object? sender, DragEventArgs e)
    {
        if (e.Data.Contains("PageDragIndex")) return;

        if (DataContext is not MainWindowViewModel viewModel) return;

        var files = e.Data.GetFiles();
        var file = files?.FirstOrDefault();
        if (file?.Path is null) return;

        await viewModel.OpenFilePathAsync(file.Path.LocalPath);
    }

    private void Window_OnDragOver(object? sender, DragEventArgs e)
    {
        if (e.Data.Contains("PageDragIndex"))
        {
            e.DragEffects = DragDropEffects.Move;
            return;
        }

        e.DragEffects = e.Data.Contains(DataFormats.Files) ? DragDropEffects.Copy : DragDropEffects.None;
    }

    private async void RecentFileBorder_OnPointerPressed(object? sender, PointerPressedEventArgs e)
    {
        if (DataContext is not MainWindowViewModel viewModel) return;
        if (sender is not Border border || border.DataContext is not string filePath) return;

        var point = e.GetCurrentPoint(border);
        if (point.Properties.IsLeftButtonPressed)
            await viewModel.OpenRecentFileAsync(filePath);
    }

    private void ClearRecentFiles_OnClick(object? sender, RoutedEventArgs e)
    {
        if (DataContext is MainWindowViewModel viewModel)
            viewModel.ClearRecentFiles();
    }

    private void Workspace_OnPointerPressed(object? sender, PointerPressedEventArgs e)
    {
        if (DataContext is not MainWindowViewModel viewModel) return;

        var point = e.GetCurrentPoint(sender as Control);
        if (!point.Properties.IsLeftButtonPressed) return;

        // Check if the click was on a page thumbnail or its children
        var source = e.Source as Control;
        while (source != null)
        {
            // If we hit a Border with PageInfo DataContext, it's a page click - don't deselect
            if (source is Border { DataContext: PageInfo })
                return;
            
            source = source.Parent as Control;
        }

        // Click was on empty workspace area - deselect all pages
        viewModel.DeselectAllPages();
        e.Handled = true;
    }

    private async void PageBorder_OnDoubleTapped(object? sender, RoutedEventArgs e)
    {
        if (DataContext is not MainWindowViewModel viewModel) return;
        if (sender is not Border border || border.DataContext is not PageInfo page) return;

        if (viewModel.PreviewPageCommand.CanExecute(page))
            await ((AsyncRelayCommand<PageInfo>)viewModel.PreviewPageCommand).ExecuteAsync(page);
    }
}