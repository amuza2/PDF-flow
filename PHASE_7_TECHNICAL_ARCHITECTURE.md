# Phase 7: Technical Architecture Planning

**Status**: Complete
**Date**: March 11, 2026

---

## 1. Solution Structure

### Project Layout

```
PdfToolbox/
├── Assets/                     # Application icons and static resources
├── Converters/                 # IValueConverter implementations for XAML bindings
│   └── ByteArrayToBitmapConverter.cs
├── Models/                     # Plain data models and enums
│   ├── CompressionPreset.cs    # Enum: HighQuality, Balanced, Maximum, Custom
│   ├── DocumentInfo.cs         # PDF document metadata
│   ├── ImageExportFormat.cs    # Enum: Png, Jpeg
│   ├── MergeFileInfo.cs        # Observable model for merge file list
│   ├── PageInfo.cs             # Observable model for individual page state
│   └── PageRange.cs            # Range parsing utility (e.g. "1-3, 5, 7-10")
├── Services/                   # Business logic and PDF operations
│   ├── IPdfService.cs          # Service interface contract
│   └── PdfService.cs           # Implementation using PdfSharp + Docnet.Core + SkiaSharp
├── Themes/                     # XAML resource dictionaries
│   ├── ButtonStyles.axaml      # Button style classes (Primary, Secondary, Destructive)
│   └── DesignTokens.axaml      # Color, spacing, typography, and shadow tokens
├── ViewModels/                 # MVVM ViewModels (CommunityToolkit.Mvvm)
│   ├── ViewModelBase.cs        # Abstract base: ObservableObject
│   ├── MainWindowViewModel.cs  # Primary workspace ViewModel
│   ├── MergeViewModel.cs       # Merge workflow ViewModel
│   ├── SplitViewModel.cs       # Split workflow ViewModel
│   ├── ExtractViewModel.cs     # Extract pages ViewModel
│   ├── CompressViewModel.cs    # Compression ViewModel
│   └── ExportViewModel.cs      # Multi-format export ViewModel
├── Views/                      # Avalonia XAML views and code-behind
│   ├── MainWindow.axaml(.cs)   # Primary application window
│   ├── MergeWindow.axaml(.cs)  # Merge workflow dialog
│   ├── SplitDialog.axaml(.cs)  # Split workflow dialog
│   ├── ExtractDialog.axaml(.cs)# Extract pages dialog
│   ├── CompressDialog.axaml(.cs)# Compression dialog
│   ├── ExportDialog.axaml(.cs) # Export dialog
│   └── ConfirmationDialog.axaml(.cs) # Destructive action confirmation
├── App.axaml(.cs)              # Application entry, theme loading, DI root
├── Program.cs                  # Main entry point
├── ViewLocator.cs              # Convention-based View ↔ ViewModel resolution
└── PdfToolbox.csproj           # Project file and package references
```

### Technology Stack

| Component | Package | Version | Purpose |
|-----------|---------|---------|---------|
| UI Framework | Avalonia | 11.3.12 | Cross-platform desktop UI |
| MVVM Toolkit | CommunityToolkit.Mvvm | 8.4.0 | ObservableObject, RelayCommand, source generators |
| PDF Manipulation | PDFsharp | 6.2.4 | Open, merge, split, extract, rotate, reorder, save |
| PDF Rendering | Docnet.Core | 2.6.0 | Page rasterization for thumbnails and image export |
| Image Processing | SkiaSharp | 2.88.9 | Pixel buffer → PNG/JPEG encoding (Avalonia-compatible) |
| Theming | Material.Avalonia | 3.13.4 | Material Design components and styles |
| Font | Avalonia.Fonts.Inter | 11.3.12 | Inter font family |

### Target Framework

- **.NET 10.0** (`net10.0`)
- `AllowUnsafeBlocks` enabled for Docnet.Core pixel buffer manipulation

---

## 2. MVVM Architecture

### Layer Boundaries

```
┌─────────────────────────────────────────────────┐
│                    Views                         │
│  XAML layout, event handlers, code-behind        │
│  Depends on: ViewModels, Models, Converters      │
├─────────────────────────────────────────────────┤
│                  ViewModels                       │
│  Commands, state, orchestration logic             │
│  Depends on: Models, Services                    │
├─────────────────────────────────────────────────┤
│                   Services                        │
│  PDF operations, file I/O, rendering              │
│  Depends on: Models, PdfSharp, Docnet, SkiaSharp │
├─────────────────────────────────────────────────┤
│                    Models                         │
│  Data classes, enums, no dependencies             │
└─────────────────────────────────────────────────┘
```

### Rules

1. **Views** never call service methods directly — all logic flows through ViewModels.
2. **ViewModels** expose `ICommand` properties; Views bind to them.
3. **Services** are injected into ViewModels via constructor parameters.
4. **Models** are plain observable objects with no business logic (except formatting helpers).
5. **Code-behind** is limited to UI-specific concerns: event routing, drag-and-drop, pointer handling.

### ViewModel Pattern (CommunityToolkit.Mvvm)

```csharp
public partial class ExampleViewModel : ViewModelBase
{
    private readonly IPdfService _pdfService;

    [ObservableProperty]              // Generates property + INotifyPropertyChanged
    private string _statusMessage;

    public ICommand DoSomethingCommand { get; }  // Initialized in constructor

    public ExampleViewModel(IPdfService pdfService)
    {
        _pdfService = pdfService;
        DoSomethingCommand = new AsyncRelayCommand(DoSomethingAsync, CanDoSomething);
    }
}
```

### View ↔ ViewModel Mapping

| ViewModel | View | Relationship |
|-----------|------|-------------|
| MainWindowViewModel | MainWindow | Set as DataContext in App.axaml |
| MergeViewModel | MergeWindow | Created and shown as dialog from MainWindowViewModel |
| SplitViewModel | SplitDialog | Created and shown as dialog from MainWindowViewModel |
| ExtractViewModel | ExtractDialog | Created and shown as dialog from MainWindowViewModel |
| CompressViewModel | CompressDialog | Created and shown as dialog from MainWindowViewModel |
| ExportViewModel | ExportDialog | Created and shown as dialog from MainWindowViewModel |

---

## 3. Service Architecture

### IPdfService Contract

The single service interface covers all PDF operations:

| Method | Purpose | Library |
|--------|---------|---------|
| `OpenDocumentAsync` | Parse PDF metadata | PdfSharp |
| `GetPagesAsync` | List page dimensions and rotation | PdfSharp |
| `RenderPageThumbnailAsync` | Rasterize page to PNG bytes | Docnet.Core + SkiaSharp |
| `RotatePageAsync` | Rotate page in-place | PdfSharp |
| `DeletePageAsync` | Remove page from document | PdfSharp |
| `SaveDocumentAsync` | Save/copy document | PdfSharp |
| `MergeDocumentsAsync` | Combine multiple PDFs | PdfSharp |
| `SplitDocumentAsync` | Split into multiple files by ranges | PdfSharp |
| `ExtractPagesAsync` | Copy specific pages to new PDF | PdfSharp |
| `ReorderPagesAsync` | Rearrange page order | PdfSharp |
| `CompressDocumentAsync` | Re-encode with compression settings | PdfSharp |
| `ExportToPdfAsync` | Export subset of pages as PDF | PdfSharp |
| `ExportToImagesAsync` | Render pages as PNG/JPEG files | Docnet.Core + SkiaSharp |
| `ExportToTextAsync` | Extract text content per page | Docnet.Core |

### Temp-File Safety Workflow

All **mutating** operations (rotate, delete, reorder, save-in-place) use a backup-and-restore pattern:

```
1. Copy original → .~filename.pdf.tmp
2. Perform mutation on original
3. On success: delete temp file
4. On failure: restore original from temp, then delete temp
```

This prevents data loss if a write operation fails mid-stream.

### Service Instantiation

Currently direct instantiation in the parameterless ViewModel constructor:

```csharp
public MainWindowViewModel() : this(new PdfService()) { }
```

**Future**: Replace with DI container registration when the service count grows.

---

## 4. Document State Management

### State Ownership

```
MainWindowViewModel
├── CurrentDocument: DocumentInfo?     ← metadata for open PDF
├── Pages: ObservableCollection<PageInfo>  ← page list with selection/thumbnail state
├── IsDocumentLoaded: bool             ← drives Home vs Workspace visibility
├── HasSelection: bool                 ← drives command CanExecute
├── SelectedPageCount: int             ← selection counter
├── RecentFiles: ObservableCollection<string>  ← MRU file paths (max 8)
└── StatusMessage: string              ← status bar text
```

### State Transitions

```
[App Launch] → IsDocumentLoaded=false → Home Screen visible
     │
     ▼  (Open/Drop/Recent)
[Loading] → StatusMessage="Opening..." → GetPagesAsync → LoadThumbnailsAsync
     │
     ▼
[Document Loaded] → IsDocumentLoaded=true → Workspace visible
     │
     ├── [Page Selected] → HasSelection=true → page ops enabled
     ├── [Page Modified] → IsDocumentModified=true → save enabled
     ├── [Dialog Opened] → modal dialog → result → back to workspace
     │
     ▼  (Close Document)
[Closed] → IsDocumentLoaded=false → Home Screen visible
```

### Modification Tracking

- `DocumentInfo.IsModified` is set to `true` by any mutating operation (rotate, delete, reorder).
- `IsModified` is set to `false` on successful save.
- Computed properties `WorkspaceDocumentStatus` and `IsDocumentModified` update automatically.

---

## 5. Page Thumbnail and Preview Strategy

### Rendering Pipeline

```
PDF File → Docnet.Core (rasterize at 200×280) → byte[] (BGRA) → SkiaSharp (encode PNG) → byte[]
    → PageInfo.ThumbnailData → ByteArrayToBitmapConverter → Avalonia Bitmap → Image control
```

### Loading Strategy

- Thumbnails are loaded **asynchronously** after document open via `LoadThumbnailsAsync()`.
- Loading is **sequential** (page 1, 2, 3...) to avoid excessive memory pressure.
- The `IsLoadingThumbnails` property can be used to show a loading indicator.
- On rotation, only the affected pages are re-rendered via `LoadThumbnailsForPagesAsync()`.

### Fallback

- If `ThumbnailData` is `null`, a gray placeholder rectangle is shown.
- The XAML uses `ObjectConverters.IsNotNull` / `IsNull` to toggle between thumbnail image and placeholder.

### Future Improvements

- **Virtualized loading**: Only render thumbnails for visible pages.
- **Caching**: Cache rendered thumbnails on disk to avoid re-rendering on re-open.
- **Resolution scaling**: Adjust thumbnail resolution based on sidebar width/zoom.

---

## 6. Command Handling

### Command Types

| Type | Usage | Example |
|------|-------|---------|
| `AsyncRelayCommand` | Async operations (file I/O, PDF ops) | `OpenFileCommand`, `RotatePageCwCommand` |
| `RelayCommand` | Synchronous actions (selection, close) | `SelectAllPagesCommand`, `CloseDocumentCommand` |
| `AsyncRelayCommand` with `CanExecute` | Conditional async commands | `SaveFileCommand` (only if modified) |
| `RelayCommand` with `CanExecute` | Conditional sync commands | `DeletePageCommand` (only if selection) |

### CanExecute Refresh

All commands are refreshed via `RefreshCommandStates()` which calls `NotifyCanExecuteChanged()` on every command. This is invoked after:
- Document load/close
- Selection change
- Modification state change
- Dialog completion

### Command Binding

Commands are bound in XAML via `Command="{Binding CommandName}"` on buttons and menu items. The same command is shared between toolbar buttons and menu items.

### Keyboard Shortcuts

| Shortcut | Command |
|----------|---------|
| Ctrl+O | Open File |
| Ctrl+S | Save |
| Ctrl+Shift+S | Save As |
| Ctrl+E | Export |
| Ctrl+M | Merge |
| Ctrl+Shift+M | Split |
| Ctrl+K | Compress |
| Ctrl+R | Rotate CW |
| Ctrl+A | Select All |
| Ctrl+D | Deselect All |
| Ctrl+X | Extract |
| Delete | Delete Pages |

---

## 7. Dialog and Modal Strategy

### Dialog Hierarchy

```
MainWindow (owner)
├── MergeWindow      ← ShowDialog<string?>     → returns output file path or null
├── SplitDialog      ← ShowDialog<List<string>?> → returns output file list or null
├── ExtractDialog    ← ShowDialog<string?>     → returns output file path or null
├── CompressDialog   ← ShowDialog<string?>     → returns output file path or null
├── ExportDialog     ← ShowDialog<string?>     → returns output path or null
└── ConfirmationDialog ← ShowDialog<bool?>     → returns true (confirm) or false/null (cancel)
```

### Dialog Lifecycle

1. **MainWindowViewModel** creates the dialog ViewModel, passing `IPdfService` and context data.
2. **MainWindowViewModel** creates the dialog View, passing the ViewModel to its constructor.
3. The dialog View sets `DataContext` and calls `SetStorageProvider(StorageProvider)`.
4. The dialog is shown via `ShowDialog<T>(ownerWindow)`.
5. On completion, the dialog fires a `Completed` event, which calls `Close(result)`.
6. **MainWindowViewModel** receives the result and updates state accordingly.

### Storage Provider Pattern

Each dialog that needs file/folder pickers receives the `IStorageProvider` from its own `Window.StorageProvider`. The ViewModel exposes a `SetStorageProvider()` method called by the View constructor.

---

## 8. Theming Approach

### Design Token System

All colors, spacing, typography, and shadows are defined as XAML resources in `Themes/DesignTokens.axaml`:

- **Colors**: `BackgroundPrimaryBrush`, `TextPrimaryBrush`, `AccentBrush`, etc.
- **Spacing**: `Space1` (4px) through `Space8` (32px)
- **Typography**: `FontSizeLabel`, `FontSizeBody`, `FontSizeHeading`
- **Shadows**: `ShadowSmall`, `ShadowMedium`

### Button Styles

Defined in `Themes/ButtonStyles.axaml` with three classes:
- **Primary**: Accent-colored action buttons (Open, Merge)
- **Secondary**: Neutral tool buttons (Rotate, Split)
- **Destructive**: Red danger buttons (Delete)

### Dark Theme

The application uses a VS Code-inspired dark theme:
- Background: `#1E1E1E` (primary), `#252526` (panels), `#2D2D30` (surfaces)
- Text: `#E0E0E0` (primary), `#B0B0B0` (secondary), `#808080` (tertiary)
- Accent: `#0078D4` (blue), `#388E3C` (green for success), `#D32F2F` (red for destructive)
- Selection: `#264F78` background, `#FFFFFF` text

### Theme Integration

- **Material.Avalonia** provides base component styles.
- **Avalonia.Themes.Fluent** provides the overall theme base.
- Custom `DesignTokens.axaml` and `ButtonStyles.axaml` override specific tokens.
- Dialog views use inline color references matching the token palette.

---

## 9. Future Extension Points

### OCR Integration

**Insertion point**: Add `IOcrService` interface with:
```csharp
public interface IOcrService
{
    Task<string> RecognizeTextAsync(byte[] imageData, string language);
    Task<bool> IsAvailableAsync();
}
```

**Integration**: OCR would consume the same `RenderPageThumbnailAsync` output (page image bytes) and feed them to an OCR engine (Tesseract via TesseractSharp or PaddleOCR).

**UI**: Add "OCR Document" menu item under Tools, with a language selector dialog. Output would feed into `ExportToTextAsync` or overlay text on the preview.

### Batch Processing

**Insertion point**: Add `IBatchService` interface:
```csharp
public interface IBatchService
{
    Task<BatchResult> RunBatchAsync(BatchJob job, IProgress<BatchProgress> progress, CancellationToken ct);
}

public class BatchJob
{
    public List<string> InputFiles { get; set; }
    public List<BatchAction> Actions { get; set; }  // Rotate, Compress, Export, etc.
    public string OutputFolder { get; set; }
}
```

**UI**: Dedicated `BatchWindow` with file list, action pipeline builder, and progress display.

### Action Pipelines / Saved Presets

**Insertion point**: Serialize `BatchJob` to JSON as a preset file. Allow users to save/load presets.

```csharp
public interface IPresetService
{
    Task<List<PresetInfo>> GetPresetsAsync();
    Task SavePresetAsync(string name, BatchJob job);
    Task<BatchJob> LoadPresetAsync(string presetPath);
}
```

### Folder Watcher

**Insertion point**: Use `FileSystemWatcher` to monitor an input folder, automatically apply a preset pipeline to new PDFs.

```csharp
public interface IFolderWatcherService : IDisposable
{
    void Start(string inputFolder, string outputFolder, BatchJob pipeline);
    void Stop();
    event EventHandler<WatcherFileProcessedEventArgs> FileProcessed;
}
```

### Plugin Architecture (Long-term)

If the application grows significantly, consider:
- Define `IToolPlugin` interface with `Name`, `Icon`, `Execute()`, and `CanExecute()`.
- Load plugins from a `plugins/` directory via reflection or MEF.
- Register plugin commands in the Tools menu dynamically.

---

## 10. Progress Reporting Strategy

### Current Approach

- `StatusMessage` property on ViewModels provides text-based progress feedback.
- `IsCompressing`, `IsMerging`, `IsSplitting`, etc. boolean flags disable buttons during operations.

### Recommended Enhancement: IProgress<T>

For long-running operations (large merges, batch exports), add `IProgress<OperationProgress>`:

```csharp
public class OperationProgress
{
    public int CurrentItem { get; set; }
    public int TotalItems { get; set; }
    public string Description { get; set; }
    public double Percentage => TotalItems > 0 ? (double)CurrentItem / TotalItems * 100 : 0;
}
```

**Service method signature change (future)**:
```csharp
Task<bool> MergeDocumentsAsync(IList<string> inputFiles, string outputPath,
    IProgress<OperationProgress>? progress = null, CancellationToken ct = default);
```

**ViewModel integration**:
```csharp
var progress = new Progress<OperationProgress>(p =>
{
    StatusMessage = $"Merging file {p.CurrentItem}/{p.TotalItems}...";
    ProgressPercentage = p.Percentage;
});
await _pdfService.MergeDocumentsAsync(files, output, progress, cts.Token);
```

### Cancellation Support

- Add `CancellationToken` parameter to all long-running service methods.
- Add a "Cancel" button in dialog UIs that sets `CancellationTokenSource.Cancel()`.
- Service methods should check `ct.ThrowIfCancellationRequested()` between pages.

### Progress Bar UI

- Add a `ProgressBar` control to the status bar area.
- Bind to `ProgressPercentage` (0–100) on the ViewModel.
- Show indeterminate mode for operations where total is unknown.

---

## 11. Error Handling Strategy

### Current Approach

- All service methods wrap operations in try/catch.
- Errors are logged via `Trace.TraceError()`.
- ViewModels catch exceptions and set `StatusMessage` with error text.
- Service methods return `false` or `null` on failure — they never throw.

### Recommended Enhancements

1. **Structured error results**: Replace `bool` returns with a `Result<T>` pattern for richer error context.
2. **User-facing error dialog**: For critical failures, show a dialog instead of only updating the status bar.
3. **Error logging service**: Replace `Trace.TraceError` with a dedicated `ILogService` that can write to a log file.

---

## 12. Module Responsibility Map

| Module | Responsibility | Depends On |
|--------|---------------|------------|
| **Models** | Data shapes, enums, parsing utilities | Nothing |
| **Services** | PDF I/O, rendering, file operations | Models, PdfSharp, Docnet, SkiaSharp |
| **ViewModels** | UI state, commands, dialog orchestration | Models, Services |
| **Views** | XAML layout, event routing, DnD handling | ViewModels, Models, Converters |
| **Converters** | Data transformation for XAML bindings | Avalonia |
| **Themes** | Design tokens, button styles, colors | Avalonia |

---

## 13. Dependency Graph

```
Views ──→ ViewModels ──→ Services ──→ PdfSharp
  │            │              │──→ Docnet.Core
  │            │              └──→ SkiaSharp
  │            └──→ Models
  └──→ Converters
```

No circular dependencies. Each layer only depends on the layer below it.

---

## Summary

The architecture is a single-project Avalonia MVVM application with clear separation between Views, ViewModels, Services, and Models. All PDF operations are behind `IPdfService`, making it straightforward to swap implementations or add new capabilities. The dialog-based workflow pattern (ViewModel + View + ShowDialog) is consistent across all tool workflows. Future extensions (OCR, batch, plugins) have well-defined insertion points that don't require restructuring existing code.
