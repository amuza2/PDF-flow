# PDF Toolbox

A modern cross-platform desktop application for PDF manipulation and document cleanup.
<img width="1730" height="980" alt="image" src="https://github.com/user-attachments/assets/004e4ad2-6368-4190-9e81-8dc7ed3e1c4f" />

## Features

- **Page Management**: Merge, split, extract, delete, and reorder PDF pages
- **Page Operations**: Rotate pages, compress with presets
- **Document Layers**: Add watermarks, page numbers, stamps, headers/footers
- **Document Cleanup**: Deskew and auto-crop scanned documents
- **OCR**: Make scanned PDFs searchable with Tesseract OCR
- **Bookmark Editor**: View and edit PDF bookmarks/outlines
- **Batch Processing**: Apply operations to multiple files

## Building

### Prerequisites

- .NET 10 SDK
- Linux: Tesseract OCR (`sudo apt-get install tesseract-ocr`)

### Build

```bash
dotnet build
```

### Run

```bash
dotnet run --project src/PdfToolbox/
```

## Usage

1. Open a PDF file via File → Open or drag-and-drop
2. Use the toolbar or right-click context menu for page operations
3. Apply filters via the Tools menu (watermark, page numbers, etc.)
4. Preview changes by double-clicking a page
5. Save your changes with File → Save or Save As

## Keyboard Shortcuts

| Shortcut | Action |
|----------|--------|
| Ctrl+O | Open file |
| Ctrl+S | Save |
| Ctrl+Z | Undo |
| Ctrl+Y | Redo |
| Delete | Delete selected pages |
| Ctrl+A | Select all pages |

## Technology Stack

- **Avalonia UI** - Cross-platform desktop UI framework
- **CommunityToolkit.Mvvm** - MVVM framework
- **Material.Avalonia** - Material Design theme
- **PdfSharp** - PDF manipulation
- **SkiaSharp** - Image processing
- **Tesseract** - OCR engine

## Project Structure

```
src/PdfToolbox/
├── ViewModels/      # MVVM view models
├── Views/           # XAML views
├── Models/          # Data models
├── Services/        # Business logic
└── Assets/          # Resources
```

## License

MIT License
