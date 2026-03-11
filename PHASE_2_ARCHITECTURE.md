# Phase 2: Information Architecture and Navigation

## Overview

This document defines the application structure, navigation model, panel behaviors, and command organization for the PDF Toolbox application.

---

## Application Shell Layout

### Main Window Structure

```
┌─────────────────────────────────────────────────────────────────┐
│ Top Toolbar (File, Edit, Tools, Actions)                       │
├──────────┬────────────────────────────────────┬─────────────────┤
│          │                                    │                 │
│  Pages   │      Central Workspace             │   Properties    │
│  Panel   │      (Document Preview)            │   & Tools       │
│  (280px) │      (Flexible)                    │   (320px)       │
│          │                                    │                 │
│          │                                    │                 │
├──────────┴────────────────────────────────────┴─────────────────┤
│ Status Bar (Messages, Progress, Info)                          │
└─────────────────────────────────────────────────────────────────┘
```

### Layout Zones

**Zone 1: Top Toolbar**
- Height: Auto (based on content)
- Background: `#2D2D30`
- Border: Bottom border `#3F3F46`
- Purpose: Primary application commands and quick actions

**Zone 2: Left Panel (Pages)**
- Width: 280px (default), resizable 200-400px
- Background: `#252526`
- Purpose: Page thumbnails, document list, navigation

**Zone 3: Central Workspace**
- Width: Flexible (minimum 400px)
- Background: `#1E1E1E`
- Purpose: Main document preview and editing area

**Zone 4: Right Panel (Properties)**
- Width: 320px (default), resizable 200-500px
- Background: `#252526`
- Purpose: Document properties, tool settings, operations

**Zone 5: Bottom Status Bar**
- Height: Auto (32px typical)
- Background: `#007ACC`
- Purpose: Status messages, progress indicators, metadata

---

## Top Toolbar Structure

### Toolbar Organization

```
┌────────────────────────────────────────────────────────────────┐
│ [App Title] │ File │ Edit │ Tools │ Help │ [Quick Actions]    │
└────────────────────────────────────────────────────────────────┘
```

### Menu Groups

#### File Menu
- **New Workspace** - Clear current workspace
- **Open PDF...** - Open single PDF file
- **Open Multiple...** - Open multiple PDF files
- **Recent Files** - Submenu with recent documents
- **Save** - Save current document
- **Save As...** - Save with new name
- **Export...** - Export with options
- **Close Document** - Close current document
- **Exit** - Close application

#### Edit Menu
- **Undo** - Undo last operation (Ctrl+Z)
- **Redo** - Redo operation (Ctrl+Y)
- **Select All Pages** - Select all pages in document
- **Deselect All** - Clear selection
- **Preferences...** - Application settings

#### Tools Menu
- **Merge PDFs...** - Combine multiple documents
- **Split PDF...** - Split document by range
- **Compress...** - Compress current document
- **Rotate Pages...** - Rotate selected pages
- **Extract Pages...** - Extract to new document
- **Delete Pages...** - Remove selected pages
- **Reorder Pages...** - Open reorder mode
- **Add Watermark...** - Watermark tool
- **Password Protect...** - Security settings
- **OCR Document...** - Run OCR (future)

#### Help Menu
- **Documentation** - Open help docs
- **Keyboard Shortcuts** - Show shortcuts
- **About** - About dialog

### Quick Action Toolbar

Located right of menu bar:

```
[Open] [Save] [Export] │ [Merge] [Split] [Compress] │ [Rotate] [Delete]
```

**Button Groups:**
1. **File Operations**: Open, Save, Export
2. **Document Operations**: Merge, Split, Compress
3. **Page Operations**: Rotate, Delete

---

## Left Panel: Pages Sidebar

### Panel Header
- Title: "PAGES"
- Background: `#2D2D30`
- Actions: View mode toggle (Grid/List)

### Panel Content

#### Empty State
```
┌────────────────────┐
│                    │
│    📄              │
│                    │
│  No document       │
│  loaded            │
│                    │
└────────────────────┘
```

#### Document Loaded State
```
┌────────────────────┐
│ Document: file.pdf │
│ Pages: 12          │
├────────────────────┤
│ ┌──┐ ┌──┐ ┌──┐    │
│ │1 │ │2 │ │3 │    │ (Thumbnail Grid)
│ └──┘ └──┘ └──┘    │
│ ┌──┐ ┌──┐ ┌──┐    │
│ │4 │ │5 │ │6 │    │
│ └──┘ └──┘ └──┘    │
└────────────────────┘
```

### Thumbnail Behavior
- **Size**: 120x160px per thumbnail
- **Grid**: 2 columns in default 280px width
- **Selection**: Click to select, Ctrl+Click for multi-select, Shift+Click for range
- **Drag**: Drag thumbnails to reorder
- **Context Menu**: Right-click for page operations
- **Hover**: Show page number and size

### Page List View (Alternative)
```
┌────────────────────┐
│ ☑ Page 1  (A4)     │
│ ☐ Page 2  (A4)     │
│ ☐ Page 3  (A4)     │
│ ☐ Page 4  (A4)     │
└────────────────────┘
```

---

## Central Workspace

### Workspace Modes

#### Mode 1: Empty State
- Display: Drop zone with icon and message
- Message: "Drop PDF files here or click Open"
- Behavior: Accept drag-and-drop PDF files

#### Mode 2: Single Document View
- Display: Scrollable document preview
- Zoom controls: Fit Width, Fit Page, 50%, 100%, 200%
- Navigation: Scroll or page selector
- Selection: Click pages to select for operations

#### Mode 3: Multi-Document View (Future)
- Tabs for each open document
- Switch between documents
- Close individual tabs

#### Mode 4: Tool Mode
- Specialized views for merge, split, reorder operations
- Temporary workspace for specific tasks
- Return to normal view when complete

### Workspace Header
```
┌────────────────────────────────────────────────────┐
│ WORKSPACE │ [Fit Width] [100%] [Zoom +/-] │ Page 1/12 │
└────────────────────────────────────────────────────┘
```

### Zoom Levels
- **Fit Width**: Scale to panel width
- **Fit Page**: Scale entire page to visible area
- **50%**: Half size
- **100%**: Actual size
- **200%**: Double size
- **Custom**: User-defined percentage

---

## Right Panel: Properties & Tools

### Panel Sections

#### Section 1: Document Info
```
┌─────────────────────┐
│ Document Info       │
├─────────────────────┤
│ Filename: doc.pdf   │
│ Pages: 12           │
│ Size: 2.4 MB        │
│ Created: 2026-03-11 │
└─────────────────────┘
```

**Properties Displayed:**
- Filename
- Page count
- File size
- Creation date
- Modification date
- Author (if available)
- Title (if available)

#### Section 2: Page Operations
```
┌─────────────────────┐
│ Page Operations     │
├─────────────────────┤
│ [Rotate 90° CW]     │
│ [Rotate 90° CCW]    │
│ [Rotate 180°]       │
│ [Delete Page(s)]    │
│ [Extract Page(s)]   │
│ [Duplicate Page]    │
└─────────────────────┘
```

**Enabled When:**
- At least one page is selected
- Buttons disabled when no selection

#### Section 3: Document Tools
```
┌─────────────────────┐
│ Tools               │
├─────────────────────┤
│ [Compress PDF]      │
│ [Add Watermark]     │
│ [Page Numbers]      │
│ [Password Protect]  │
│ [Edit Metadata]     │
└─────────────────────┘
```

**Enabled When:**
- Document is loaded
- Buttons disabled when no document

#### Section 4: Selection Info
```
┌─────────────────────┐
│ Selection           │
├─────────────────────┤
│ Selected: 3 pages   │
│ Pages: 1, 3, 5      │
└─────────────────────┘
```

**Displays:**
- Number of selected pages
- Page numbers
- Total size of selection

### Panel Behavior
- **Collapsible Sections**: Each section can collapse/expand
- **Scroll**: Panel scrolls if content exceeds height
- **Resize**: Panel width adjustable via splitter

---

## Bottom Status Bar

### Status Bar Layout

```
┌────────────────────────────────────────────────────────┐
│ [Status Message]        [Progress Bar]    [Info]       │
└────────────────────────────────────────────────────────┘
```

### Status Bar Zones

#### Left: Status Message
- Default: "Ready"
- Active: "Opening document...", "Compressing...", "Saving..."
- Error: "Failed to open file", "Invalid PDF"
- Success: "Document saved successfully"

#### Center: Progress Indicator
- Shown during long operations
- Progress bar with percentage
- Cancel button for cancelable operations

#### Right: Document Info
- Page count: "12 pages"
- File size: "2.4 MB"
- Zoom level: "100%"
- Version: "PDF Toolbox v1.0"

### Status Types
- **Info**: Blue background `#007ACC`
- **Success**: Green background `#4EC9B0`
- **Warning**: Orange background `#CE9178`
- **Error**: Red background `#F48771`

---

## Navigation Model

### Document Navigation

#### Opening Documents
1. **File > Open**: Standard file dialog
2. **Drag & Drop**: Drop PDF onto workspace
3. **Recent Files**: Quick access to recent documents
4. **Command Line**: Open with file argument (future)

#### Closing Documents
1. **File > Close**: Close current document
2. **Tab Close**: Close specific tab (multi-doc mode)
3. **Prompt**: Save changes if modified

#### Switching Documents (Future)
1. **Tabs**: Click tab to switch
2. **Keyboard**: Ctrl+Tab to cycle
3. **Recent**: Quick switch menu

### Page Navigation

#### Selection Methods
1. **Click**: Select single page
2. **Ctrl+Click**: Toggle page selection
3. **Shift+Click**: Select range
4. **Ctrl+A**: Select all pages
5. **Arrow Keys**: Navigate selection

#### Scrolling
1. **Mouse Wheel**: Scroll workspace
2. **Scrollbar**: Click and drag
3. **Page Up/Down**: Jump by viewport
4. **Home/End**: Jump to first/last page

---

## Command Grouping

### File Commands
- **Open, Save, Export, Close**
- **Recent Files**
- **Import, Export**

### Edit Commands
- **Undo, Redo**
- **Select All, Deselect**
- **Copy, Paste** (future)

### Page Commands
- **Rotate**: 90° CW, 90° CCW, 180°
- **Delete**: Remove selected pages
- **Extract**: Save selected pages to new file
- **Duplicate**: Copy selected pages
- **Reorder**: Drag-and-drop reordering

### Document Commands
- **Merge**: Combine multiple PDFs
- **Split**: Split by range or bookmarks
- **Compress**: Reduce file size
- **Optimize**: Improve performance

### Tool Commands
- **Watermark**: Add text/image watermark
- **Page Numbers**: Add page numbering
- **Header/Footer**: Add headers and footers
- **Password**: Encrypt document
- **Metadata**: Edit document properties

### View Commands
- **Zoom**: In, Out, Fit Width, Fit Page, Actual Size
- **View Mode**: Grid, List, Single Page
- **Panels**: Toggle sidebar visibility
- **Fullscreen**: Maximize workspace

---

## Drag-and-Drop Entry Points

### Workspace Drop Zone
- **Target**: Central workspace area
- **Accepts**: PDF files (.pdf)
- **Behavior**: Open dropped file(s)
- **Visual**: Highlight drop zone on drag-over
- **Multi-file**: Open merge dialog if multiple files

### Page Reorder Drop
- **Target**: Page thumbnails in left panel
- **Accepts**: Page thumbnails (internal drag)
- **Behavior**: Reorder pages by dropping between pages
- **Visual**: Show insertion indicator line

### Merge Drop Zone (Future)
- **Target**: Merge tool workspace
- **Accepts**: PDF files and page thumbnails
- **Behavior**: Add to merge queue
- **Visual**: Show drop target boxes

---

## Keyboard Shortcuts

### File Operations
- `Ctrl+O` - Open file
- `Ctrl+S` - Save
- `Ctrl+Shift+S` - Save As
- `Ctrl+E` - Export
- `Ctrl+W` - Close document
- `Ctrl+Q` - Quit application

### Edit Operations
- `Ctrl+Z` - Undo
- `Ctrl+Y` - Redo
- `Ctrl+A` - Select all pages
- `Ctrl+D` - Deselect all
- `Delete` - Delete selected pages

### View Operations
- `Ctrl++` - Zoom in
- `Ctrl+-` - Zoom out
- `Ctrl+0` - Actual size (100%)
- `Ctrl+1` - Fit width
- `Ctrl+2` - Fit page
- `F11` - Fullscreen

### Page Operations
- `Ctrl+R` - Rotate 90° CW
- `Ctrl+Shift+R` - Rotate 90° CCW
- `Ctrl+X` - Extract selected pages
- `Arrow Keys` - Navigate pages

### Tool Operations
- `Ctrl+M` - Merge PDFs
- `Ctrl+Shift+M` - Split PDF
- `Ctrl+K` - Compress

---

## Panel Behaviors

### Resizable Panels

**Left Panel (Pages)**
- Default: 280px
- Minimum: 200px
- Maximum: 400px
- Splitter: 4px draggable area

**Right Panel (Properties)**
- Default: 320px
- Minimum: 200px
- Maximum: 500px
- Splitter: 4px draggable area

### Collapsible Sections
- Click section header to collapse/expand
- Collapsed: Show only header
- Expanded: Show full content
- State: Remember collapsed state per session

### Panel Visibility
- Toggle panels via View menu
- Hide left panel: More workspace
- Hide right panel: More workspace
- Hide both: Maximum preview area
- Keyboard: `Ctrl+B` toggle left, `Ctrl+Shift+B` toggle right

---

## State Management

### Application States

#### Empty State
- No document loaded
- Workspace shows drop zone
- Most commands disabled
- Only File > Open enabled

#### Document Loaded State
- Document visible in workspace
- Pages shown in left panel
- Properties shown in right panel
- All relevant commands enabled

#### Selection State
- Pages selected in left panel
- Page operations enabled
- Selection info shown in right panel
- Status bar shows selection count

#### Processing State
- Long operation in progress
- Progress shown in status bar
- Cancel button available
- UI partially disabled

#### Error State
- Error message in status bar
- Error dialog if critical
- Recover to previous state
- Log error for debugging

### Document States

#### Unmodified
- Document matches file on disk
- Save disabled
- Close without prompt

#### Modified
- Changes made to document
- Save enabled
- Prompt on close: "Save changes?"
- Asterisk in title: "document.pdf *"

#### Saving
- Write operation in progress
- Progress indicator shown
- UI disabled during save
- Success or error message after

---

## Workflow Examples

### Workflow 1: Open and View PDF
1. Click "Open" or drag PDF to workspace
2. Document loads in central workspace
3. Thumbnails appear in left panel
4. Properties shown in right panel
5. Navigate pages by scrolling or clicking thumbnails

### Workflow 2: Rotate Pages
1. Select pages in left panel (click thumbnails)
2. Click "Rotate 90°" in right panel
3. Pages rotate immediately
4. Document marked as modified
5. Save to persist changes

### Workflow 3: Merge PDFs
1. Tools > Merge PDFs
2. Merge workspace opens
3. Drag PDFs to merge queue
4. Reorder files as needed
5. Click "Merge" to combine
6. Save merged document

### Workflow 4: Extract Pages
1. Select pages to extract
2. Click "Extract Page(s)" in right panel
3. Extract dialog opens
4. Choose destination
5. New PDF created with selected pages

---

## Deliverables Summary

✅ **Application Layout Map** - Defined 5-zone layout structure
✅ **Navigation Model** - Document and page navigation patterns
✅ **Workspace Panel Definitions** - Detailed panel behaviors and content
✅ **Tool Grouping Structure** - Organized commands into logical groups
✅ **Keyboard Shortcuts** - Comprehensive shortcut scheme
✅ **Drag-and-Drop Entry Points** - Multiple drop zones defined
✅ **State Management** - Application and document states
✅ **Workflow Examples** - Common user workflows documented

---

## Next Steps

This architecture document will guide:
- **Phase 3**: Visual Design System implementation
- **Phase 4**: Interaction Design and UX Flows
- **Phase 5**: Screen and View Planning
- **Implementation**: MVVM structure and command system

All architectural decisions are ready for implementation.
