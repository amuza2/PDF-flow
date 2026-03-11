using NSubstitute;
using PdfToolbox.Models;
using PdfToolbox.Services;
using PdfToolbox.ViewModels;

namespace PdfToolbox.Tests.ViewModels;

public class MainWindowViewModelTests
{
    private readonly IPdfService _pdfService;
    private readonly MainWindowViewModel _vm;

    public MainWindowViewModelTests()
    {
        _pdfService = Substitute.For<IPdfService>();
        _vm = new MainWindowViewModel(_pdfService);
    }

    [Fact]
    public void InitialState_IsHomeVisible()
    {
        Assert.True(_vm.IsHomeVisible);
        Assert.False(_vm.IsWorkspaceVisible);
        Assert.False(_vm.IsDocumentLoaded);
        Assert.False(_vm.HasSelection);
        Assert.Equal(0, _vm.SelectedPageCount);
        Assert.Equal("Ready", _vm.StatusMessage);
    }

    [Fact]
    public void InitialState_PagesCollectionIsEmpty()
    {
        Assert.Empty(_vm.Pages);
    }

    [Fact]
    public void InitialState_RecentFilesIsEmpty()
    {
        Assert.Empty(_vm.RecentFiles);
        Assert.False(_vm.HasRecentFiles);
    }

    [Fact]
    public void InitialState_ZoomLevelIs100()
    {
        Assert.Equal(100, _vm.ZoomLevel);
    }

    [Fact]
    public void SelectPage_UpdatesSelectionState()
    {
        var page = new PageInfo { PageNumber = 1, IsSelected = false };
        _vm.Pages.Add(page);
        _vm.IsDocumentLoaded = true;

        _vm.SelectPage(page);

        Assert.True(page.IsSelected);
        Assert.True(_vm.HasSelection);
        Assert.Equal(1, _vm.SelectedPageCount);
    }

    [Fact]
    public void ClearSelection_ResetsAllPages()
    {
        var page1 = new PageInfo { PageNumber = 1, IsSelected = true };
        var page2 = new PageInfo { PageNumber = 2, IsSelected = true };
        _vm.Pages.Add(page1);
        _vm.Pages.Add(page2);
        _vm.IsDocumentLoaded = true;
        _vm.HasSelection = true;
        _vm.SelectedPageCount = 2;

        _vm.ClearSelection();

        Assert.False(page1.IsSelected);
        Assert.False(page2.IsSelected);
        Assert.False(_vm.HasSelection);
        Assert.Equal(0, _vm.SelectedPageCount);
    }

    [Fact]
    public void SelectAllPages_SelectsEveryPage()
    {
        var page1 = new PageInfo { PageNumber = 1 };
        var page2 = new PageInfo { PageNumber = 2 };
        var page3 = new PageInfo { PageNumber = 3 };
        _vm.Pages.Add(page1);
        _vm.Pages.Add(page2);
        _vm.Pages.Add(page3);
        _vm.IsDocumentLoaded = true;

        _vm.SelectAllPages();

        Assert.True(page1.IsSelected);
        Assert.True(page2.IsSelected);
        Assert.True(page3.IsSelected);
        Assert.Equal(3, _vm.SelectedPageCount);
    }

    [Fact]
    public void TogglePageSelection_TogglesState()
    {
        var page = new PageInfo { PageNumber = 1, IsSelected = false };
        _vm.Pages.Add(page);
        _vm.IsDocumentLoaded = true;

        _vm.TogglePageSelection(page);
        Assert.True(page.IsSelected);

        _vm.TogglePageSelection(page);
        Assert.False(page.IsSelected);
    }

    [Fact]
    public void SelectPageRange_SelectsCorrectRange()
    {
        var pages = Enumerable.Range(1, 5).Select(i => new PageInfo { PageNumber = i }).ToList();
        foreach (var p in pages) _vm.Pages.Add(p);
        _vm.IsDocumentLoaded = true;

        _vm.SelectPage(pages[1]); // select page 2
        _vm.SelectPageRange(pages[3]); // shift-select page 4

        Assert.False(pages[0].IsSelected); // page 1 not in range
        Assert.True(pages[1].IsSelected);  // page 2
        Assert.True(pages[2].IsSelected);  // page 3
        Assert.True(pages[3].IsSelected);  // page 4
        Assert.False(pages[4].IsSelected); // page 5 not in range
    }

    [Fact]
    public void ClearRecentFiles_ClearsAll()
    {
        _vm.RecentFiles.Add("/tmp/a.pdf");
        _vm.RecentFiles.Add("/tmp/b.pdf");

        _vm.ClearRecentFiles();

        Assert.Empty(_vm.RecentFiles);
        Assert.False(_vm.HasRecentFiles);
    }

    [Fact]
    public void WorkspaceDocumentTitle_NoDocument_ReturnsPlaceholder()
    {
        Assert.Equal("Untitled document", _vm.WorkspaceDocumentTitle);
    }

    [Fact]
    public void WorkspaceDocumentAuthor_NoDocument_ReturnsPlaceholder()
    {
        Assert.Equal("Unknown", _vm.WorkspaceDocumentAuthor);
    }

    [Fact]
    public void WorkspaceDocumentStatus_NoDocument_ReturnsUnmodified()
    {
        Assert.Equal("All changes saved", _vm.WorkspaceDocumentStatus);
    }

    [Fact]
    public void IsDocumentModified_WithModifiedDocument_ReturnsTrue()
    {
        _vm.CurrentDocument = new DocumentInfo { IsModified = true };
        Assert.True(_vm.IsDocumentModified);
    }

    [Fact]
    public void IsDocumentModified_WithUnmodifiedDocument_ReturnsFalse()
    {
        _vm.CurrentDocument = new DocumentInfo { IsModified = false };
        Assert.False(_vm.IsDocumentModified);
    }

    [Fact]
    public async Task MovePageUpAsync_FirstPage_DoesNothing()
    {
        var page = new PageInfo { PageNumber = 1, IsSelected = true };
        _vm.Pages.Add(page);
        _vm.Pages.Add(new PageInfo { PageNumber = 2 });
        _vm.IsDocumentLoaded = true;

        await _vm.MovePageUpAsync();

        Assert.Equal(1, _vm.Pages[0].PageNumber);
    }

    [Fact]
    public async Task MovePageDownAsync_LastPage_DoesNothing()
    {
        _vm.Pages.Add(new PageInfo { PageNumber = 1 });
        var page = new PageInfo { PageNumber = 2, IsSelected = true };
        _vm.Pages.Add(page);
        _vm.IsDocumentLoaded = true;

        await _vm.MovePageDownAsync();

        Assert.Equal(2, _vm.Pages.Count);
    }
}
