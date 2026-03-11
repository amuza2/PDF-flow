# Phase 8: Application Shell Implementation Preparation

**Status**: Complete
**Date**: March 11, 2026

---

## 1. View Inventory

| View | File | Purpose | Status |
|------|------|---------|--------|
| MainWindow | `Views/MainWindow.axaml(.cs)` | Primary app shell: menu, toolbar, 3-panel layout, status bar | ✅ Complete |
| MergeWindow | `Views/MergeWindow.axaml(.cs)` | Merge workflow dialog | ✅ Complete |
| SplitDialog | `Views/SplitDialog.axaml(.cs)` | Split workflow dialog | ✅ Complete |
| ExtractDialog | `Views/ExtractDialog.axaml(.cs)` | Extract pages dialog | ✅ Complete |
| CompressDialog | `Views/CompressDialog.axaml(.cs)` | Compression dialog | ✅ Complete |
| ExportDialog | `Views/ExportDialog.axaml(.cs)` | Multi-format export dialog | ✅ Complete |
| ConfirmationDialog | `Views/ConfirmationDialog.axaml(.cs)` | Destructive action confirmation | ✅ Complete |

**Total**: 7 views, all implemented.

---

## 2. ViewModel Inventory

| ViewModel | File | Responsibility | Status |
|-----------|------|---------------|--------|
| ViewModelBase | `ViewModels/ViewModelBase.cs` | Abstract base (ObservableObject) | ✅ Complete |
| MainWindowViewModel | `ViewModels/MainWindowViewModel.cs` | App state, commands, dialog orchestration | ✅ Complete |
| MergeViewModel | `ViewModels/MergeViewModel.cs` | Merge file list, reorder, execute | ✅ Complete |
| SplitViewModel | `ViewModels/SplitViewModel.cs` | Split method, naming, preview | ✅ Complete |
| ExtractViewModel | `ViewModels/ExtractViewModel.cs` | Copy/cut extraction | ✅ Complete |
| CompressViewModel | `ViewModels/CompressViewModel.cs` | Preset selection, compression | ✅ Complete |
| ExportViewModel | `ViewModels/ExportViewModel.cs` | Format, DPI, page range export | ✅ Complete |

**Total**: 7 ViewModels, all implemented.

---

## 3. Command Inventory

### File Commands
| Command | Shortcut | CanExecute Condition |
|---------|----------|---------------------|
| OpenFileCommand | Ctrl+O | Always |
| OpenMultipleFilesCommand | — | StorageProvider available |
| SaveFileCommand | Ctrl+S | Document loaded + modified |
| SaveAsFileCommand | Ctrl+Shift+S | Document loaded |
| ExportFileCommand | Ctrl+E | Document loaded |
| CloseDocumentCommand | Ctrl+W | Document loaded |
| ExitApplicationCommand | Ctrl+Q | Always |

### Tool Commands
| Command | Shortcut | CanExecute Condition |
|---------|----------|---------------------|
| MergePdfsCommand | Ctrl+M | Always |
| SplitPdfCommand | Ctrl+Shift+M | Document loaded |
| CompressPdfCommand | Ctrl+K | Document loaded |

### Page Commands
| Command | Shortcut | CanExecute Condition |
|---------|----------|---------------------|
| RotatePageCwCommand | Ctrl+R | Page(s) selected |
| RotatePageCcwCommand | — | Page(s) selected |
| RotatePage180Command | — | Page(s) selected |
| DeletePageCommand | Delete | Page(s) selected |
| ExtractPageCommand | Ctrl+X | Page(s) selected |
| MovePageUpCommand | — | Single page selected, not first |
| MovePageDownCommand | — | Single page selected, not last |

### Selection Commands
| Command | Shortcut | CanExecute Condition |
|---------|----------|---------------------|
| SelectAllPagesCommand | Ctrl+A | Document loaded |
| ClearSelectionCommand | Ctrl+D | Page(s) selected |

### Zoom Commands
| Command | Shortcut | CanExecute Condition |
|---------|----------|---------------------|
| ZoomInCommand | — | Always |
| ZoomOutCommand | — | Always |

**Total**: 21 commands, all wired.

---

## 4. Theme Setup

### Resource Dictionaries
| File | Contents |
|------|----------|
| `Themes/DesignTokens.axaml` | Colors, spacing, typography, shadows |
| `Themes/ButtonStyles.axaml` | Primary, Secondary, Destructive, Tertiary button styles |

### Theme Loading (App.axaml)
- FluentTheme (dark mode base)
- Material.Avalonia (component styles)
- DesignTokens.axaml (custom tokens)
- ButtonStyles.axaml (custom button classes)

### Dark Theme Palette
- Backgrounds: `#1E1E1E`, `#252526`, `#2D2D30`
- Text: `#E0E0E0`, `#B0B0B0`, `#808080`
- Accent: `#0078D4`
- Selection: `#264F78` bg, `#3399FF` border
- Destructive: `#D32F2F`

---

## 5. Panel Layout and Resizing

| Panel | Default Width | Min Width | Resizable |
|-------|--------------|-----------|-----------|
| Left (Pages) | 280px | 200px | ✅ via GridSplitter |
| Center (Workspace) | Flexible | 400px | ✅ auto |
| Right (Properties) | 320px | 200px | ✅ via GridSplitter |

### Panel Sections

**Left Panel (Pages)**
- Header: "PAGES" label
- Content: Scrollable page list with thumbnails, DnD reorder
- Empty state: "No document loaded" + Open button

**Center Panel (Workspace)**
- Header: "WORKSPACE" + page count + zoom controls
- Home state: Quick Actions + Recent Files
- Document state: Info bar + page thumbnail grid
- Loading state: Semi-transparent overlay with progress bar

**Right Panel (Properties)**
- Document Info section (filename, pages, size, author, status)
- Selection section (count, select all/clear buttons)
- Page Operations section (rotate CW/CCW/180, move up/down, extract, delete)
- Document Tools section (export, compress, watermark, password)

### Status Bar
- Left: Status message
- Center: Selection/page count summary
- Right: App version

---

## 6. Placeholder and Empty States

| State | Location | Content |
|-------|----------|---------|
| No document (sidebar) | Left panel | "No document loaded" text + Open button |
| No document (workspace) | Center panel | Home screen with Quick Actions + Recent Files |
| No document (properties) | Right panel | "No document selected" text |
| No recent files | Home screen | "Recent files appear here after you open documents" |
| Thumbnail loading | Center panel | Semi-transparent overlay with indeterminate ProgressBar |
| No thumbnail data | Page cards | Large gray page number placeholder |

---

## 7. UI Component Inventory

### Custom Components
| Component | Location | Purpose |
|-----------|----------|---------|
| ByteArrayToBitmapConverter | `Converters/` | Converts `byte[]` PNG data → Avalonia Bitmap |
| PageInfo card (sidebar) | MainWindow.axaml | List-style page card with DnD + thumbnail |
| PageInfo card (workspace) | MainWindow.axaml | Grid-style page card with thumbnail |
| Quick Actions panel | MainWindow.axaml | Home screen action buttons |
| Recent Files panel | MainWindow.axaml | Home screen MRU file list |

### Avalonia Built-in Components Used
- Menu, MenuItem, Separator (menu bar)
- Button (Primary/Secondary/Destructive/Tertiary classes)
- Border, StackPanel, Grid, WrapPanel (layout)
- ScrollViewer, ItemsControl (scrollable lists)
- GridSplitter (panel resizing)
- Image (thumbnails)
- ProgressBar (loading indicator)
- TextBlock (all text)
- Rectangle (dividers, placeholders)

---

## Summary

The application shell is fully implemented with all views, ViewModels, commands, themes, panel layouts, empty states, and loading indicators in place. No mock data scaffolding is needed — the app uses real PDF data from the service layer. The shell is ready for Phase 9 workflow verification.
