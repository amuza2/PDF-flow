# PDF Toolbox

A modern desktop PDF utility specialized in scanned document cleanup and productivity workflows.

## Technology Stack

- **Avalonia UI** - Cross-platform desktop UI framework
- **CommunityToolkit.Mvvm** - MVVM framework for clean architecture
- **Material.Avalonia** - Material Design theme for Avalonia
- **.NET 10** - Latest .NET framework

## Design Direction

The application features a **Photoshop-inspired dark workspace** with:
- Dark mode-first presentation
- Multi-panel editing environment
- Professional desktop styling
- Tool-focused workspace layout

## Project Structure

```
PdfToolbox/
├── ViewModels/          # MVVM view models
├── Views/               # XAML views
├── Models/              # Data models
├── Services/            # Business logic services
├── Commands/            # Command implementations
├── Converters/          # Value converters
├── Themes/              # Custom theme resources
└── Assets/              # Images and resources
```

## Current Status - Phase 1 Complete ✓

### Phase 1: Product UX Foundation

**Completed:**
- ✓ Avalonia UI project created with .NET 10
- ✓ CommunityToolkit.Mvvm integrated
- ✓ Material Design dark theme configured
- ✓ Photoshop-inspired workspace layout implemented
- ✓ Three-panel layout: Pages sidebar, central workspace, properties panel
- ✓ Top toolbar with primary actions
- ✓ Bottom status bar
- ✓ Resizable panels with splitters
- ✓ Dark color scheme (#1E1E1E, #252526, #2D2D30)
- ✓ Empty states for no document loaded

**Workspace Layout:**
- **Top Toolbar**: Primary actions (Open, Save, Export, Merge, Split, Compress)
- **Left Panel**: Pages/thumbnails sidebar
- **Center Panel**: Main document workspace/preview area
- **Right Panel**: Properties and tools panel
- **Bottom Bar**: Status information

## Building and Running

### Prerequisites
- .NET 10 SDK

### Build
```bash
dotnet build
```

### Run
```bash
dotnet run
```

## Next Steps - Phase 2

According to `PROJECT_TODO_PHASES.md`, the next phase is:

**Phase 2: Information Architecture and Navigation**
- Define application shell behavior
- Plan toolbar structure in detail
- Define panel interactions
- Plan command grouping
- Define drag-and-drop entry points

## MVP Feature Scope

The first release will include:
- Import and preview PDFs
- Merge multiple PDFs
- Split by range
- Extract pages
- Delete pages
- Reorder pages with drag-and-drop
- Rotate pages
- Compress with presets
- Export new file

## Product Vision

PDF Toolbox aims to be a distinctive tool for:
- Scanned document cleanup
- Page organization
- Compression
- OCR (future)
- Export workflows

## Documentation

- `SOFTWARE_SPECIFICATION.md` - Complete product specification
- `PROJECT_TODO_PHASES.md` - Phased development roadmap

## License

TBD
