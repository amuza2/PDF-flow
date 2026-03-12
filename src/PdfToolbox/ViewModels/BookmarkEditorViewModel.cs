using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using Avalonia.Platform.Storage;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PdfToolbox.Models;
using PdfToolbox.Services;

namespace PdfToolbox.ViewModels;

public partial class BookmarkEditorViewModel : ObservableObject
{
    private readonly IPdfService _pdfService;
    private readonly string _filePath;
    private readonly int _pageCount;
    private IStorageProvider? _storageProvider;

    [ObservableProperty]
    private ObservableCollection<PdfBookmark> _bookmarks = new();

    [ObservableProperty]
    private PdfBookmark? _selectedBookmark;

    [ObservableProperty]
    private string _newBookmarkTitle = string.Empty;

    [ObservableProperty]
    private int _newBookmarkPage = 1;

    [ObservableProperty]
    private bool _hasBookmarks;

    [ObservableProperty]
    private bool _hasChanges;

    [ObservableProperty]
    private string _statusMessage = "Ready";

    public IAsyncRelayCommand LoadBookmarksCommand { get; }
    public IRelayCommand AddBookmarkCommand { get; }
    public IRelayCommand AddChildBookmarkCommand { get; }
    public IRelayCommand DeleteBookmarkCommand { get; }
    public IRelayCommand MoveUpCommand { get; }
    public IRelayCommand MoveDownCommand { get; }
    public IAsyncRelayCommand SaveBookmarksCommand { get; }
    public IRelayCommand CancelCommand { get; }

    public BookmarkEditorViewModel(IPdfService pdfService, string filePath, int pageCount)
    {
        _pdfService = pdfService;
        _filePath = filePath;
        _pageCount = pageCount;

        LoadBookmarksCommand = new AsyncRelayCommand(LoadBookmarksAsync);
        AddBookmarkCommand = new RelayCommand(AddBookmark, CanAddBookmark);
        AddChildBookmarkCommand = new RelayCommand(AddChildBookmark, CanAddChildBookmark);
        DeleteBookmarkCommand = new RelayCommand(DeleteBookmark, CanDeleteBookmark);
        MoveUpCommand = new RelayCommand(MoveUp, CanMoveUp);
        MoveDownCommand = new RelayCommand(MoveDown, CanMoveDown);
        SaveBookmarksCommand = new AsyncRelayCommand(SaveBookmarksAsync, CanSaveBookmarks);
        CancelCommand = new RelayCommand(Cancel);

        // Load bookmarks on initialization
        _ = LoadBookmarksAsync();
    }

    public void SetStorageProvider(IStorageProvider storageProvider)
    {
        _storageProvider = storageProvider;
    }

    private async Task LoadBookmarksAsync()
    {
        try
        {
            StatusMessage = "Loading bookmarks...";
            var bookmarks = await _pdfService.GetBookmarksAsync(_filePath);
            
            Bookmarks.Clear();
            foreach (var bookmark in bookmarks)
            {
                Bookmarks.Add(bookmark);
            }

            HasBookmarks = Bookmarks.Count > 0;
            StatusMessage = HasBookmarks 
                ? $"Loaded {CountAllBookmarks()} bookmark(s)" 
                : "No bookmarks found";
        }
        catch (Exception ex)
        {
            StatusMessage = $"Error loading bookmarks: {ex.Message}";
        }
    }

    private int CountAllBookmarks()
    {
        int count = 0;
        foreach (var bookmark in Bookmarks)
        {
            count += CountBookmarkAndChildren(bookmark);
        }
        return count;
    }

    private int CountBookmarkAndChildren(PdfBookmark bookmark)
    {
        int count = 1;
        foreach (var child in bookmark.Children)
        {
            count += CountBookmarkAndChildren(child);
        }
        return count;
    }

    private bool CanAddBookmark()
    {
        return !string.IsNullOrWhiteSpace(NewBookmarkTitle) && 
               NewBookmarkPage >= 1 && 
               NewBookmarkPage <= _pageCount;
    }

    private void AddBookmark()
    {
        var bookmark = new PdfBookmark
        {
            Title = NewBookmarkTitle.Trim(),
            PageNumber = NewBookmarkPage,
            Level = 0
        };

        Bookmarks.Add(bookmark);
        HasBookmarks = true;
        HasChanges = true;
        
        NewBookmarkTitle = string.Empty;
        NewBookmarkPage = 1;
        
        StatusMessage = $"Added bookmark: {bookmark.Title}";
        AddBookmarkCommand.NotifyCanExecuteChanged();
    }

    private bool CanAddChildBookmark()
    {
        return SelectedBookmark != null && 
               !string.IsNullOrWhiteSpace(NewBookmarkTitle) && 
               NewBookmarkPage >= 1 && 
               NewBookmarkPage <= _pageCount;
    }

    private void AddChildBookmark()
    {
        if (SelectedBookmark == null) return;

        var bookmark = new PdfBookmark
        {
            Title = NewBookmarkTitle.Trim(),
            PageNumber = NewBookmarkPage,
            Level = SelectedBookmark.Level + 1,
            Parent = SelectedBookmark
        };

        SelectedBookmark.Children.Add(bookmark);
        SelectedBookmark.IsExpanded = true;
        HasChanges = true;
        
        NewBookmarkTitle = string.Empty;
        NewBookmarkPage = 1;
        
        StatusMessage = $"Added child bookmark: {bookmark.Title}";
        AddChildBookmarkCommand.NotifyCanExecuteChanged();
    }

    private bool CanDeleteBookmark()
    {
        return SelectedBookmark != null;
    }

    private void DeleteBookmark()
    {
        if (SelectedBookmark == null) return;

        var title = SelectedBookmark.Title;
        
        if (SelectedBookmark.Parent != null)
        {
            SelectedBookmark.Parent.Children.Remove(SelectedBookmark);
        }
        else
        {
            Bookmarks.Remove(SelectedBookmark);
        }

        HasBookmarks = Bookmarks.Count > 0;
        HasChanges = true;
        SelectedBookmark = null;
        
        StatusMessage = $"Deleted bookmark: {title}";
        DeleteBookmarkCommand.NotifyCanExecuteChanged();
    }

    private bool CanMoveUp()
    {
        if (SelectedBookmark == null) return false;

        if (SelectedBookmark.Parent != null)
        {
            var siblings = SelectedBookmark.Parent.Children;
            var index = siblings.IndexOf(SelectedBookmark);
            return index > 0;
        }
        else
        {
            var index = Bookmarks.IndexOf(SelectedBookmark);
            return index > 0;
        }
    }

    private void MoveUp()
    {
        if (SelectedBookmark == null) return;

        if (SelectedBookmark.Parent != null)
        {
            var siblings = SelectedBookmark.Parent.Children;
            var index = siblings.IndexOf(SelectedBookmark);
            if (index > 0)
            {
                siblings.Move(index, index - 1);
                HasChanges = true;
                StatusMessage = "Moved bookmark up";
            }
        }
        else
        {
            var index = Bookmarks.IndexOf(SelectedBookmark);
            if (index > 0)
            {
                Bookmarks.Move(index, index - 1);
                HasChanges = true;
                StatusMessage = "Moved bookmark up";
            }
        }
    }

    private bool CanMoveDown()
    {
        if (SelectedBookmark == null) return false;

        if (SelectedBookmark.Parent != null)
        {
            var siblings = SelectedBookmark.Parent.Children;
            var index = siblings.IndexOf(SelectedBookmark);
            return index < siblings.Count - 1;
        }
        else
        {
            var index = Bookmarks.IndexOf(SelectedBookmark);
            return index < Bookmarks.Count - 1;
        }
    }

    private void MoveDown()
    {
        if (SelectedBookmark == null) return;

        if (SelectedBookmark.Parent != null)
        {
            var siblings = SelectedBookmark.Parent.Children;
            var index = siblings.IndexOf(SelectedBookmark);
            if (index < siblings.Count - 1)
            {
                siblings.Move(index, index + 1);
                HasChanges = true;
                StatusMessage = "Moved bookmark down";
            }
        }
        else
        {
            var index = Bookmarks.IndexOf(SelectedBookmark);
            if (index < Bookmarks.Count - 1)
            {
                Bookmarks.Move(index, index + 1);
                HasChanges = true;
                StatusMessage = "Moved bookmark down";
            }
        }
    }

    private bool CanSaveBookmarks()
    {
        return HasChanges;
    }

    private async Task SaveBookmarksAsync()
    {
        if (_storageProvider == null) return;

        try
        {
            var file = await _storageProvider.SaveFilePickerAsync(new FilePickerSaveOptions
            {
                Title = "Save PDF with Bookmarks",
                SuggestedFileName = System.IO.Path.GetFileName(_filePath),
                DefaultExtension = "pdf",
                FileTypeChoices = new[] { new FilePickerFileType("PDF Files") { Patterns = new[] { "*.pdf" } } }
            });

            if (file?.Path == null) return;

            StatusMessage = "Saving bookmarks...";
            
            var flatBookmarks = Bookmarks.ToList();
            var success = await _pdfService.SaveBookmarksAsync(_filePath, file.Path.LocalPath, flatBookmarks);

            if (success)
            {
                HasChanges = false;
                StatusMessage = "Bookmarks saved successfully!";
            }
            else
            {
                StatusMessage = "Failed to save bookmarks";
            }
        }
        catch (Exception ex)
        {
            StatusMessage = $"Error saving bookmarks: {ex.Message}";
        }
    }

    private void Cancel()
    {
        // Dialog will close
    }

    partial void OnSelectedBookmarkChanged(PdfBookmark? value)
    {
        DeleteBookmarkCommand.NotifyCanExecuteChanged();
        AddChildBookmarkCommand.NotifyCanExecuteChanged();
        MoveUpCommand.NotifyCanExecuteChanged();
        MoveDownCommand.NotifyCanExecuteChanged();
    }

    partial void OnNewBookmarkTitleChanged(string value)
    {
        AddBookmarkCommand.NotifyCanExecuteChanged();
        AddChildBookmarkCommand.NotifyCanExecuteChanged();
    }

    partial void OnNewBookmarkPageChanged(int value)
    {
        AddBookmarkCommand.NotifyCanExecuteChanged();
        AddChildBookmarkCommand.NotifyCanExecuteChanged();
    }
}
