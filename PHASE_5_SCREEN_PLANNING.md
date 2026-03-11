# Phase 5: Screen and View Planning

## Overview

This document defines every screen, view, dialog, and panel in PDF Toolbox, specifying their purpose, layout, components, and responsibilities.

---

## Screen Inventory

### Primary Screens (2)
1. **Home/Start Screen** - Entry point when no document loaded
2. **Document Workspace Screen** - Main editing environment

### Workflow Screens (3)
3. **Merge Workflow Screen** - Multi-file merge interface
4. **Split Workflow Panel** - Document splitting interface
5. **Extract Workflow Panel** - Page extraction interface

### Dialogs (6)
6. **Compression Settings Dialog** - Compression options
7. **Export Dialog** - Export configuration
8. **Settings/Preferences Dialog** - Application settings
9. **About Dialog** - Application information
10. **Password Prompt Dialog** - For protected PDFs
11. **Confirmation Dialog** - Generic confirmation

### Panels (4)
12. **Pages Panel** - Thumbnail navigation (left sidebar)
13. **Properties Panel** - Document/page info (right sidebar)
14. **Tools Panel** - Quick actions (right sidebar)
15. **Recent Files Panel** - Recent documents (home screen)

### States (3)
16. **Empty State** - No document loaded
17. **Loading State** - Document/operation in progress
18. **Error State** - Operation failed

**Total**: 18 screens/views/states

---

## Screen 1: Home/Start Screen

### Purpose
Entry point when application launches or no document is open. Provides quick access to common actions and recent files.

### Layout

```
┌─────────────────────────────────────────────────────────────────┐
│ PDF Toolbox                                          [_][□][×]  │
├─────────────────────────────────────────────────────────────────┤
│ File  Edit  Tools  Help                                         │
├─────────────────────────────────────────────────────────────────┤
│                                                                  │
│                         📄                                       │
│                    PDF Toolbox                                   │
│                                                                  │
│              ┌──────────────────────────────┐                   │
│              │  [📂] Open PDF               │                   │
│              └──────────────────────────────┘                   │
│                                                                  │
│              ┌──────────────────────────────┐                   │
│              │  [📑] Merge PDFs             │                   │
│              └──────────────────────────────┘                   │
│                                                                  │
│              Drop PDF files here to open                         │
│                                                                  │
│   ┌─────────────────────────────────────────────────────────┐  │
│   │ Recent Files                                             │  │
│   ├─────────────────────────────────────────────────────────┤  │
│   │ 📄 Project_Report.pdf          2.3 MB    2 hours ago    │  │
│   │ 📄 Invoice_2024.pdf            156 KB    Yesterday      │  │
│   │ 📄 Meeting_Notes.pdf           890 KB    3 days ago     │  │
│   │ 📄 Contract_Draft.pdf          1.1 MB    Last week      │  │
│   │                                                          │  │
│   │ [Clear Recent Files]                                     │  │
│   └─────────────────────────────────────────────────────────┘  │
│                                                                  │
├─────────────────────────────────────────────────────────────────┤
│ Ready                                      PDF Toolbox v1.0     │
└─────────────────────────────────────────────────────────────────┘
```

### Components

**Header Section:**
- Application logo/icon (large, centered)
- Application name "PDF Toolbox"
- Tagline: "Professional PDF Tools" (optional)

**Quick Actions (Center):**
- **Open PDF Button** (Primary style)
  - Icon: Folder/document icon
  - Label: "Open PDF"
  - Shortcut hint: "Ctrl+O"
  - Action: Opens file dialog

- **Merge PDFs Button** (Secondary style)
  - Icon: Multiple documents icon
  - Label: "Merge PDFs"
  - Shortcut hint: "Ctrl+M"
  - Action: Opens merge workflow

**Drop Zone:**
- Large drop target area
- Text: "Drop PDF files here to open"
- Visual feedback on drag-over
- Accepts single or multiple files

**Recent Files Panel:**
- Header: "Recent Files"
- List of 5-10 most recent documents
- Each item shows:
  - File icon
  - Filename
  - File size
  - Time ago (relative)
- Click to open
- Right-click for context menu (Open, Remove from list)
- "Clear Recent Files" button at bottom

### Responsibilities
- Welcome users to application
- Provide quick access to primary actions
- Show recent files for quick reopening
- Accept drag-and-drop file imports
- Display application branding

### State Transitions
- **On Open PDF**: → Document Workspace Screen
- **On Merge PDFs**: → Merge Workflow Screen
- **On Drop File(s)**: → Document Workspace Screen (or Merge if multiple)
- **On Recent File Click**: → Document Workspace Screen

---

## Screen 2: Document Workspace Screen

### Purpose
Main editing environment where users view, navigate, and manipulate PDF documents.

### Layout

```
┌─────────────────────────────────────────────────────────────────┐
│ PDF Toolbox - Document.pdf                           [_][□][×]  │
├─────────────────────────────────────────────────────────────────┤
│ File  Edit  Tools  Help                                         │
├─────────────────────────────────────────────────────────────────┤
│ [Open] [Save] [Export] │ [Merge] [Split] [Compress] │ [Rotate] │
├────┬────────────────────────────────────────────────────────┬───┤
│    │                                                        │   │
│ P  │                  WORKSPACE                             │ P │
│ A  │                                                        │ R │
│ G  │  ┌──────────────────────────────────────────────┐     │ O │
│ E  │  │                                               │     │ P │
│ S  │  │                                               │     │ E │
│    │  │                                               │     │ R │
│ 📄 │  │            Page Preview                       │     │ T │
│ 1  │  │                                               │     │ I │
│    │  │                                               │     │ E │
│ 📄 │  │                                               │     │ S │
│ 2  │  │                                               │     │   │
│    │  └──────────────────────────────────────────────┘     │   │
│ 📄 │                                                        │   │
│ 3  │                                                        │   │
│    │                                                        │   │
├────┴────────────────────────────────────────────────────────┴───┤
│ Page 1 of 12 selected                         PDF Toolbox v1.0 │
└─────────────────────────────────────────────────────────────────┘
```

### Components

**Menu Bar:**
- File, Edit, Tools, Help menus
- Standard menu structure from Phase 2

**Toolbar:**
- Quick action buttons with icons
- Grouped by function (File | Tools | Page)
- Uses button styles from Phase 3

**Left Panel - Pages Sidebar (280px default):**
- Header: "PAGES"
- Scrollable thumbnail list
- Each thumbnail shows:
  - Page preview image
  - Page number badge
  - Selection state
- Drag handles for reordering
- Multi-select support
- Right-click context menu

**Center Panel - Workspace (flexible):**
- Header: "WORKSPACE"
- Main document preview area
- Zoom controls (bottom-right)
- Scroll for multi-page view
- Fit-to-width/fit-to-page options
- Empty state when no document

**Right Panel - Properties & Tools (320px default):**
- Tabbed interface:
  - **Properties Tab**: Document/page info
  - **Tools Tab**: Quick operations
- Collapsible sections
- Context-sensitive content

**Splitters:**
- Between panels for resizing
- 4px wide, draggable
- Min/max width constraints

**Status Bar:**
- Left: Current status/selection info
- Right: Application version
- Background: Accent color

### Responsibilities
- Display PDF document
- Navigate between pages
- Select pages for operations
- Execute page operations (rotate, delete, extract)
- Show document properties
- Provide tool access
- Display operation status

### State Transitions
- **On Close Document**: → Home/Start Screen
- **On Merge Tool**: → Merge Workflow Screen
- **On Split Tool**: → Split Workflow Panel (overlay)
- **On Compress Tool**: → Compression Settings Dialog
- **On Export**: → Export Dialog

---

## Screen 3: Merge Workflow Screen

### Purpose
Dedicated workspace for merging multiple PDF files into a single document.

### Layout

```
┌─────────────────────────────────────────────────────────────────┐
│ PDF Toolbox - Merge PDFs                             [_][□][×]  │
├─────────────────────────────────────────────────────────────────┤
│ [Add Files] [Remove] [Clear All]              [Merge] [Cancel]  │
├────┬────────────────────────────────────────────────────────┬───┤
│    │                                                        │   │
│ F  │              PREVIEW - All Pages                       │ O │
│ I  │                                                        │ P │
│ L  │  ┌────┐ ┌────┐ ┌────┐ ┌────┐ ┌────┐                  │ T │
│ E  │  │ 1  │ │ 2  │ │ 3  │ │ 4  │ │ 5  │                  │ I │
│ S  │  └────┘ └────┘ └────┘ └────┘ └────┘                  │ O │
│    │                                                        │ N │
│ 📄 │  ┌────┐ ┌────┐ ┌────┐                                 │ S │
│ F1 │  │ 6  │ │ 7  │ │ 8  │                                 │   │
│ 3p │  └────┘ └────┘ └────┘                                 │ O │
│    │                                                        │ u │
│ 📄 │  Drop PDF files here or click Add Files               │ t │
│ F2 │                                                        │ p │
│ 5p │                                                        │ u │
│    │                                                        │ t │
│ 📄 │                                                        │   │
│ F3 │                                                        │ F │
│ 8p │                                                        │ i │
│    │                                                        │ l │
│    │                                                        │ e │
├────┴────────────────────────────────────────────────────────┴───┤
│ 3 files, 16 total pages                       PDF Toolbox v1.0 │
└─────────────────────────────────────────────────────────────────┘
```

### Components

**Toolbar:**
- **Add Files Button** (Primary): Opens file dialog
- **Remove Button** (Secondary): Removes selected files
- **Clear All Button** (Secondary): Removes all files
- Separator
- **Merge Button** (Primary): Executes merge
- **Cancel Button** (Secondary): Returns to previous screen

**Left Panel - Files List (280px):**
- Header: "FILES"
- List of files to merge
- Each file shows:
  - File icon
  - Filename
  - Page count
  - File size
  - Drag handle (⋮⋮)
- Drag to reorder
- Click to select
- Right-click for options

**Center Panel - Preview (flexible):**
- Header: "PREVIEW - All Pages"
- Grid of all page thumbnails in merge order
- Shows pages from all files
- Visual separators between files
- Scroll to view all
- Drop zone when empty

**Right Panel - Options (320px):**
- **Output Settings:**
  - Filename input
  - Location picker
  - "Save to:" path display

- **Merge Options:**
  - ☐ Preserve bookmarks
  - ☐ Preserve metadata
  - ☐ Optimize for web

- **Page Range (per file):**
  - Optional: Select specific pages
  - Default: All pages

- **Summary:**
  - Total pages: X
  - Estimated size: Y MB
  - Output format: PDF

### Responsibilities
- Accept multiple PDF files
- Allow file reordering
- Preview merged result
- Configure merge options
- Execute merge operation
- Show progress during merge
- Handle errors (invalid files, passwords)

### State Transitions
- **On Cancel**: → Previous screen (Home or Workspace)
- **On Merge Complete**: → Document Workspace Screen (with merged file)
- **On Error**: → Error dialog, stay in merge screen

---

## Screen 4: Split Workflow Panel

### Purpose
Dialog/panel for splitting a PDF document into multiple files.

### Layout

```
┌───────────────────────────────────────────────────────────┐
│ Split PDF - Document.pdf                          [×]     │
├───────────────────────────────────────────────────────────┤
│                                                           │
│  Split Method:                                            │
│  ○ Split by Range                                         │
│  ● Split Every N Pages                                    │
│  ○ Split by Bookmarks                                     │
│                                                           │
│  ┌─────────────────────────────────────────────────────┐ │
│  │ Split every [  5  ] pages                           │ │
│  └─────────────────────────────────────────────────────┘ │
│                                                           │
│  Preview:                                                 │
│  ┌─────────────────────────────────────────────────────┐ │
│  │ File 1: Pages 1-5    (5 pages)                      │ │
│  │ File 2: Pages 6-10   (5 pages)                      │ │
│  │ File 3: Pages 11-12  (2 pages)                      │ │
│  └─────────────────────────────────────────────────────┘ │
│                                                           │
│  Output:                                                  │
│  Folder: [C:\Documents\Split_Output]  [Browse...]        │
│  Naming: [Document_part_{n}.pdf]                         │
│                                                           │
│                                  [Split]  [Cancel]        │
└───────────────────────────────────────────────────────────┘
```

### Components

**Split Method Selector:**
- Radio buttons for method selection:
  - **Split by Range**: Enter custom ranges
  - **Split Every N Pages**: Regular intervals
  - **Split by Bookmarks**: Use document bookmarks

**Method-Specific Options:**

**For "Split by Range":**
- Text input: "Enter ranges (e.g., 1-3, 5, 7-10)"
- Validation: Highlight invalid ranges
- Preview updates as user types

**For "Split Every N Pages":**
- Number input: Pages per file
- Spinner controls
- Preview shows resulting files

**For "Split by Bookmarks":**
- Checklist of bookmarks
- Toggle which to use as split points
- Preview shows bookmark-based splits

**Preview Section:**
- List of resulting files
- Each shows: File number, page range, page count
- Scrollable if many files
- Updates in real-time

**Output Configuration:**
- Folder picker
- Naming pattern input
- Variables: {n} = number, {original} = original name
- Example preview

**Action Buttons:**
- **Split Button** (Primary): Execute split
- **Cancel Button** (Secondary): Close dialog

### Responsibilities
- Configure split method
- Preview resulting files
- Validate split configuration
- Execute split operation
- Show progress
- Handle errors

### State Transitions
- **On Split Complete**: → Success message, close dialog
- **On Cancel**: → Close dialog, return to workspace
- **On Error**: → Error message, stay in dialog

---

## Screen 5: Extract Workflow Panel

### Purpose
Dialog for extracting selected pages to a new PDF file.

### Layout

```
┌───────────────────────────────────────────────────────────┐
│ Extract Pages                                     [×]     │
├───────────────────────────────────────────────────────────┤
│                                                           │
│  Selected Pages: 3, 5, 7-10 (6 pages)                    │
│                                                           │
│  Preview:                                                 │
│  ┌────┐ ┌────┐ ┌────┐ ┌────┐ ┌────┐ ┌────┐             │
│  │ 3  │ │ 5  │ │ 7  │ │ 8  │ │ 9  │ │ 10 │             │
│  └────┘ └────┘ └────┘ └────┘ └────┘ └────┘             │
│                                                           │
│  Options:                                                 │
│  ● Extract and keep in original (copy)                   │
│  ○ Extract and remove from original (cut)                │
│                                                           │
│  Output:                                                  │
│  Save as: [Document_extracted.pdf]                       │
│  Location: [C:\Documents]  [Browse...]                   │
│                                                           │
│                              [Extract]  [Cancel]          │
└───────────────────────────────────────────────────────────┘
```

### Components

**Selection Summary:**
- Text: "Selected Pages: X, Y, Z-W (N pages)"
- Clear indication of what will be extracted

**Preview Section:**
- Thumbnail grid of selected pages
- Shows pages in extraction order
- Scrollable if many pages

**Extract Options:**
- Radio buttons:
  - **Copy**: Keep pages in original
  - **Cut**: Remove pages from original

**Output Configuration:**
- Filename input
- Location picker with Browse button
- Default: "original_extracted.pdf"

**Action Buttons:**
- **Extract Button** (Primary): Execute extraction
- **Cancel Button** (Secondary): Close dialog

### Responsibilities
- Show selected pages
- Configure extraction options
- Execute extraction
- Update original document if "cut" selected
- Show progress
- Handle errors

### State Transitions
- **On Extract Complete**: → Success message, close dialog
- **On Cancel**: → Close dialog
- **On Error**: → Error message, stay in dialog

---

## Screen 6: Compression Settings Dialog

### Purpose
Configure PDF compression options before compressing.

### Layout

```
┌───────────────────────────────────────────────────────────┐
│ Compress PDF - Document.pdf                       [×]     │
├───────────────────────────────────────────────────────────┤
│                                                           │
│  Current Size: 5.2 MB                                     │
│                                                           │
│  Compression Preset:                                      │
│  ○ High Quality      (~80% size, minimal loss)           │
│  ● Balanced          (~50% size, good quality)           │
│  ○ Maximum           (~30% size, lower quality)          │
│  ○ Custom            (advanced options)                  │
│                                                           │
│  ┌─────────────────────────────────────────────────────┐ │
│  │ Quality Preview                                     │ │
│  │ ┌──────────┐                 ┌──────────┐          │ │
│  │ │ Original │                 │Compressed│          │ │
│  │ │          │                 │          │          │ │
│  │ │  Page 1  │                 │  Page 1  │          │ │
│  │ │          │                 │          │          │ │
│  │ └──────────┘                 └──────────┘          │ │
│  │ 5.2 MB                       2.6 MB (50%)          │ │
│  └─────────────────────────────────────────────────────┘ │
│                                                           │
│  Estimated Output Size: 2.6 MB                            │
│  Compression Ratio: 50%                                   │
│                                                           │
│                            [Compress]  [Cancel]           │
└───────────────────────────────────────────────────────────┘
```

### Components

**Current Size Display:**
- Shows original file size prominently

**Preset Selector:**
- Radio buttons with descriptions:
  - **High Quality**: ~80% size, minimal quality loss
  - **Balanced**: ~50% size, good quality (default)
  - **Maximum**: ~30% size, lower quality
  - **Custom**: Shows advanced options panel

**Quality Preview:**
- Side-by-side comparison
- Original vs Compressed page preview
- Size comparison below each
- Zoom controls for inspection

**Custom Options (if selected):**
- Image quality slider (1-100)
- Image resolution dropdown (72, 150, 300 DPI)
- Grayscale conversion checkbox
- Remove metadata checkbox
- Optimize fonts checkbox

**Estimated Results:**
- Output size estimate
- Compression ratio percentage
- Updates in real-time as options change

**Action Buttons:**
- **Compress Button** (Primary): Execute compression
- **Cancel Button** (Secondary): Close dialog

### Responsibilities
- Configure compression settings
- Preview quality impact
- Estimate output size
- Execute compression
- Show progress
- Save compressed file

### State Transitions
- **On Compress Complete**: → Save dialog, then success message
- **On Cancel**: → Close dialog
- **On Error**: → Error message, stay in dialog

---

## Screen 7: Export Dialog

### Purpose
Configure export options for saving PDF or converting to other formats.

### Layout

```
┌───────────────────────────────────────────────────────────┐
│ Export Document                                   [×]     │
├───────────────────────────────────────────────────────────┤
│                                                           │
│  Export Format:                                           │
│  ● PDF                                                    │
│  ○ Images (PNG)                                           │
│  ○ Images (JPEG)                                          │
│  ○ Text                                                   │
│                                                           │
│  Page Range:                                              │
│  ● All pages (12 pages)                                   │
│  ○ Current page (Page 5)                                  │
│  ○ Selection (3 pages)                                    │
│  ○ Custom: [_____________]                                │
│                                                           │
│  PDF Options:                                             │
│  Version: [PDF 1.7 ▼]                                     │
│  Optimization: [Web ▼]                                    │
│  ☐ Password protect                                       │
│  ☐ Remove metadata                                        │
│                                                           │
│  Output:                                                  │
│  Save as: [Document_export.pdf]                          │
│  Location: [C:\Documents]  [Browse...]                   │
│                                                           │
│                              [Export]  [Cancel]           │
└───────────────────────────────────────────────────────────┘
```

### Components

**Format Selector:**
- Radio buttons for export format:
  - PDF (default)
  - Images (PNG)
  - Images (JPEG)
  - Text

**Page Range Selector:**
- Radio buttons:
  - All pages (with count)
  - Current page (with number)
  - Selection (with count, disabled if no selection)
  - Custom (with text input)

**Format-Specific Options:**

**For PDF:**
- Version dropdown (PDF 1.4, 1.7, 2.0)
- Optimization dropdown (Web, Print, Archive)
- Password protect checkbox
- Remove metadata checkbox

**For Images:**
- Resolution dropdown (72, 150, 300 DPI)
- Color mode (RGB, Grayscale)
- One file per page checkbox

**For Text:**
- Layout preservation checkbox
- Encoding dropdown (UTF-8, ASCII)

**Output Configuration:**
- Filename input
- Location picker
- Browse button

**Action Buttons:**
- **Export Button** (Primary): Execute export
- **Cancel Button** (Secondary): Close dialog

### Responsibilities
- Configure export format
- Select page range
- Set format-specific options
- Execute export
- Show progress
- Save exported file(s)

### State Transitions
- **On Export Complete**: → Success message, close dialog
- **On Cancel**: → Close dialog
- **On Error**: → Error message, stay in dialog

---

## Screen 8: Settings/Preferences Dialog

### Purpose
Configure application-wide settings and preferences.

### Layout

```
┌───────────────────────────────────────────────────────────┐
│ Settings                                          [×]     │
├─────────────┬─────────────────────────────────────────────┤
│             │                                             │
│ General     │  General Settings                           │
│             │                                             │
│ Appearance  │  Default Save Location:                     │
│             │  [C:\Documents]  [Browse...]                │
│ Performance │                                             │
│             │  ☑ Show recent files on start screen       │
│ Advanced    │  ☐ Auto-save every 5 minutes                │
│             │  ☑ Confirm before deleting pages            │
│             │  ☐ Remember window size and position        │
│             │                                             │
│             │  Maximum Recent Files: [10 ▼]              │
│             │                                             │
│             │                                             │
│             │                                             │
│             │                                             │
│             │                                             │
│             │                                             │
│             │                                             │
│             │                                             │
├─────────────┴─────────────────────────────────────────────┤
│                              [Save]  [Cancel]  [Reset]    │
└───────────────────────────────────────────────────────────┘
```

### Components

**Left Sidebar - Categories:**
- General
- Appearance
- Performance
- Advanced

**Right Panel - Settings:**

**General Tab:**
- Default save location picker
- Show recent files checkbox
- Auto-save checkbox
- Confirm deletions checkbox
- Remember window size checkbox
- Maximum recent files dropdown

**Appearance Tab:**
- Theme selector (Dark, Light, System)
- Font size slider
- Thumbnail size slider
- Panel density (Compact, Normal, Comfortable)

**Performance Tab:**
- Thumbnail quality (Low, Medium, High)
- Max memory usage slider
- Hardware acceleration checkbox
- Cache size setting

**Advanced Tab:**
- PDF rendering engine
- Temporary files location
- Debug logging checkbox
- Reset all settings button

**Action Buttons:**
- **Save Button** (Primary): Save and apply settings
- **Cancel Button** (Secondary): Discard changes
- **Reset Button** (Tertiary): Reset to defaults

### Responsibilities
- Configure application settings
- Persist user preferences
- Apply settings immediately or on restart
- Reset to defaults
- Validate settings

### State Transitions
- **On Save**: → Apply settings, close dialog
- **On Cancel**: → Discard changes, close dialog
- **On Reset**: → Confirmation, then reset to defaults

---

## Screen 9: About Dialog

### Purpose
Display application information, version, and credits.

### Layout

```
┌───────────────────────────────────────────────────────────┐
│ About PDF Toolbox                                 [×]     │
├───────────────────────────────────────────────────────────┤
│                                                           │
│                         📄                                │
│                    PDF Toolbox                            │
│                     Version 1.0                           │
│                                                           │
│              Professional PDF Tools                       │
│                                                           │
│  ─────────────────────────────────────────────────────   │
│                                                           │
│  Copyright © 2026 PDF Toolbox                            │
│  All rights reserved.                                     │
│                                                           │
│  Built with Avalonia UI                                   │
│  .NET 10.0                                                │
│                                                           │
│  [View License]  [Check for Updates]                     │
│                                                           │
│                                     [Close]               │
└───────────────────────────────────────────────────────────┘
```

### Components
- Application icon/logo
- Application name
- Version number
- Tagline
- Copyright information
- Technology stack
- License button
- Update check button
- Close button

---

## Screen 10: Password Prompt Dialog

### Purpose
Request password for password-protected PDF files.

### Layout

```
┌───────────────────────────────────────────────────────────┐
│ Password Required                                 [×]     │
├───────────────────────────────────────────────────────────┤
│                                                           │
│  🔒                                                        │
│                                                           │
│  The file "secure_document.pdf" is password protected.   │
│                                                           │
│  Enter password:                                          │
│  [_______________________________]  [👁]                  │
│                                                           │
│  ☐ Remember password for this session                    │
│                                                           │
│                              [Open]  [Cancel]             │
└───────────────────────────────────────────────────────────┘
```

### Components
- Lock icon
- Filename display
- Password input field
- Show/hide password toggle
- Remember password checkbox
- Open and Cancel buttons

---

## Screen 11: Confirmation Dialog

### Purpose
Generic confirmation dialog for destructive or important actions.

### Layout

```
┌───────────────────────────────────────────────────────────┐
│ Confirm Action                                    [×]     │
├───────────────────────────────────────────────────────────┤
│                                                           │
│  ⚠                                                         │
│                                                           │
│  Delete 3 pages?                                          │
│                                                           │
│  This action cannot be undone.                            │
│                                                           │
│  ☐ Don't ask again                                        │
│                                                           │
│                            [Delete]  [Cancel]             │
└───────────────────────────────────────────────────────────┘
```

### Components
- Warning icon
- Action description
- Warning message
- "Don't ask again" checkbox
- Confirm button (Primary or Destructive)
- Cancel button

---

## Panel Details

### Pages Panel (Left Sidebar)

**Purpose**: Navigate and manage document pages

**Components:**
- Header: "PAGES"
- Thumbnail grid/list
- Page number badges
- Selection indicators
- Drag handles
- Context menu (right-click)

**Interactions:**
- Click: Select page
- Ctrl+Click: Multi-select
- Shift+Click: Range select
- Drag: Reorder pages
- Right-click: Context menu

### Properties Panel (Right Sidebar)

**Purpose**: Display document and page information

**Sections:**
- **Document Info:**
  - Filename
  - File size
  - Page count
  - Created/modified dates
  - Author, title (if available)

- **Page Info (when page selected):**
  - Page number
  - Page size (e.g., "8.5 × 11 in")
  - Orientation
  - Rotation

- **Selection Info (when multiple selected):**
  - Number of pages selected
  - Total size of selection

### Tools Panel (Right Sidebar)

**Purpose**: Quick access to page operations

**Sections:**
- **Page Operations:**
  - Rotate 90° button
  - Delete Page button
  - Extract Page button
  - Duplicate Page button (future)

- **Document Tools:**
  - Compress PDF button
  - Add Watermark button
  - Password Protect button
  - Optimize button (future)

**State:**
- Buttons disabled when no document
- Buttons disabled when no selection (for page operations)
- Tooltips explain why disabled

---

## Empty States

### No Document Loaded

**Location**: Center workspace

**Content:**
- Large document icon (64px)
- Primary text: "No document loaded"
- Secondary text: "Drop PDF files here or click Open"
- Icon color: #505050 (muted)
- Text color: #808080 (placeholder)

### No Pages Selected

**Location**: Properties panel

**Content:**
- Icon: Empty selection icon
- Text: "No pages selected"
- Subtext: "Select pages to view properties"

### No Recent Files

**Location**: Recent files panel (home screen)

**Content:**
- Icon: Empty folder icon
- Text: "No recent files"
- Subtext: "Recently opened files will appear here"

---

## Loading States

### Document Loading

**Location**: Center workspace

**Content:**
- Spinner animation (20px)
- Text: "Opening document..."
- Progress bar (if large file)
- Cancel button (for very large files)

### Operation in Progress

**Location**: Modal dialog

**Content:**
- Operation name
- Progress bar with percentage
- Current step (e.g., "Processing page 5 of 12")
- Time estimate
- Cancel button

---

## Error States

### File Error

**Location**: Modal dialog

**Content:**
- Error icon (red)
- Error title: "Cannot Open File"
- Error message: Descriptive text
- Details button (expandable)
- Action buttons: "Try Another File", "Cancel"

### Operation Failed

**Location**: Modal dialog or toast

**Content:**
- Error icon
- Error title: "Operation Failed"
- Error message
- Recovery options
- Close button

---

## Deliverables Summary

✅ **Screen Inventory** - 18 screens/views/states cataloged
✅ **Screen Purpose Descriptions** - Purpose defined for each screen
✅ **View-Level Responsibilities** - Responsibilities listed for each
✅ **Dialog and Panel Map** - Complete mapping of all UI elements
✅ **Layout Specifications** - ASCII layouts for all major screens
✅ **Component Definitions** - Detailed component lists
✅ **State Transitions** - Navigation flows between screens
✅ **Empty States** - Defined for all applicable screens
✅ **Loading States** - Progress indicators specified
✅ **Error States** - Error handling UI defined

---

## Implementation Notes

### Screen Hierarchy
```
Application
├── Home/Start Screen
│   └── Recent Files Panel
├── Document Workspace Screen
│   ├── Pages Panel (left)
│   ├── Workspace (center)
│   └── Properties/Tools Panel (right)
├── Merge Workflow Screen
│   ├── Files List (left)
│   ├── Preview (center)
│   └── Options (right)
└── Dialogs
    ├── Split Workflow Panel
    ├── Extract Workflow Panel
    ├── Compression Settings Dialog
    ├── Export Dialog
    ├── Settings Dialog
    ├── About Dialog
    ├── Password Prompt Dialog
    └── Confirmation Dialog
```

### Responsive Behavior
- Minimum window size: 1024×600
- Panels collapsible on smaller screens
- Toolbar wraps on narrow windows
- Dialogs center on screen
- Modals dim background

### Consistency Rules
- All dialogs have close button (×) in top-right
- All dialogs have action buttons bottom-right
- Primary action always rightmost
- Cancel always present
- Destructive actions use Destructive button style
- All panels have headers
- All empty states follow same pattern

---

## Next Phase Preview

**Phase 6: MVP Scope Lock**

Will focus on:
- Confirming MVP features in planned UI
- Verifying all MVP workflows are designed
- Identifying any missing screens or flows
- Locking scope before implementation
- Creating implementation priority list
- Defining "done" criteria for MVP

---

**Phase 5 Status**: ✅ **COMPLETE**

All screens, views, dialogs, and panels are now fully planned with layouts, components, and responsibilities defined. This provides a complete blueprint for implementing the user interface.
