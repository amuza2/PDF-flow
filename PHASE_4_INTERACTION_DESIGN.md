# Phase 4: Interaction Design and UX Flows

## Overview

This document defines how users interact with PDF Toolbox, specifying all user flows, interactions, and behavioral expectations for the application.

---

## Design Principles

**Interaction Goals:**
- **Immediate Feedback**: Every action provides instant visual feedback
- **Reversible Actions**: Support undo/redo for destructive operations
- **Progressive Disclosure**: Show advanced options only when needed
- **Keyboard + Mouse**: Full support for both interaction methods
- **Drag-and-Drop First**: Prioritize drag-and-drop for intuitive workflows

---

## File Import Flows

### Flow 1: Open Single PDF via Button

**Trigger**: User clicks "Open" button in toolbar

**Steps:**
1. File dialog opens
2. User browses and selects PDF file
3. Dialog closes
4. Loading indicator appears in status bar
5. Document loads into workspace
6. Thumbnails generate in left panel
7. First page displays in center workspace
8. Properties panel updates with document info
9. Status bar shows "Document loaded: filename.pdf"

**States:**
- Loading: Progress indicator, "Opening..." message
- Success: Document visible, thumbnails loaded
- Error: Error dialog with message, return to empty state

**Validation:**
- File must be valid PDF
- File must not be corrupted
- File size reasonable (warn if > 100MB)

### Flow 2: Open Multiple PDFs

**Trigger**: User clicks File > Open Multiple

**Steps:**
1. File dialog opens with multi-select enabled
2. User selects multiple PDF files
3. Dialog closes
4. Merge dialog appears asking intent:
   - "Open as separate tabs" (future)
   - "Merge into single document"
   - "Cancel"
5. Based on selection, proceed with appropriate workflow

### Flow 3: Drag-and-Drop PDF to Workspace

**Trigger**: User drags PDF file(s) over application window

**Steps:**
1. User begins drag operation from file manager
2. Mouse enters application window
3. Workspace shows drop zone highlight (blue border, semi-transparent overlay)
4. Drop zone text appears: "Drop PDF here to open"
5. User releases mouse (drops file)
6. Drop zone highlight disappears
7. If single file: Load document (same as Flow 1, step 4+)
8. If multiple files: Show merge dialog (same as Flow 2, step 4+)

**Visual Feedback:**
- Drop zone border: 2px dashed #007ACC
- Overlay: rgba(0, 122, 204, 0.1)
- Icon: Large PDF icon with down arrow
- Text: "Drop PDF here to open" in accent color

**Invalid Drop:**
- Non-PDF files: Show error toast "Only PDF files are supported"
- Corrupted files: Show error dialog with details

---

## Page Selection Interactions

### Single Page Selection

**Trigger**: User clicks page thumbnail in left panel

**Behavior:**
1. Previously selected page(s) deselect
2. Clicked page highlights with selection color
3. Page scrolls into view in center workspace
4. Properties panel updates with page info
5. Page operation buttons enable
6. Status bar shows "Page X selected"

**Visual State:**
- Selected thumbnail: 2px border #007ACC, background #094771
- Page number badge: White text on blue background

### Multi-Select with Ctrl+Click

**Trigger**: User holds Ctrl and clicks page thumbnails

**Behavior:**
1. Clicked page toggles selection state
2. Other selections remain unchanged
3. All selected pages highlight
4. Properties panel shows "X pages selected"
5. Status bar shows "X pages selected"

**Visual State:**
- Multiple selected thumbnails: Same selection styling
- Selection count badge in properties panel

### Range Select with Shift+Click

**Trigger**: User clicks page, then Shift+clicks another page

**Behavior:**
1. All pages between first and second click select
2. Previous selections outside range deselect
3. Range highlights with selection color
4. Properties panel shows range info
5. Status bar shows "Pages X-Y selected"

**Edge Cases:**
- Shift+click without prior selection: Select from page 1 to clicked page
- Shift+click same page: No change

### Select All (Ctrl+A)

**Trigger**: User presses Ctrl+A or Edit > Select All Pages

**Behavior:**
1. All page thumbnails select
2. Properties panel shows "All X pages selected"
3. Status bar shows "All pages selected"
4. Scroll position unchanged

### Deselect All (Ctrl+D or Escape)

**Trigger**: User presses Ctrl+D, Escape, or Edit > Deselect All

**Behavior:**
1. All selections clear
2. Thumbnails return to default state
3. Properties panel shows "No selection"
4. Page operation buttons disable
5. Status bar shows "Ready"

---

## Page Reordering Interaction

### Drag-and-Drop Reorder

**Trigger**: User drags page thumbnail in left panel

**Steps:**
1. User clicks and holds on page thumbnail
2. After 200ms drag threshold, thumbnail lifts (visual elevation)
3. Dragged thumbnail follows cursor with shadow
4. As cursor moves over other thumbnails, insertion indicator appears
5. Insertion indicator: 2px blue line between pages
6. User releases mouse
7. Page moves to new position
8. Thumbnails re-flow with animation
9. Document marked as modified
10. Status bar shows "Page moved"

**Visual Feedback:**
- Dragged thumbnail: Opacity 0.8, shadow, follows cursor
- Insertion indicator: 2px solid #007ACC line
- Other thumbnails: Shift smoothly to make space
- Animation: 200ms ease-out

**Multi-Page Drag:**
- If multiple pages selected, all move together
- Maintain relative order of selected pages
- Insertion indicator shows where group will insert

**Constraints:**
- Cannot drag to invalid positions
- Minimum 1 page in document

---

## Page Operations

### Rotate Page

**Trigger**: User clicks "Rotate 90°" button or presses Ctrl+R

**Flow:**
1. Selected page(s) rotate 90° clockwise
2. Thumbnail updates immediately
3. Center workspace updates if page visible
4. Document marked as modified
5. Status bar shows "Page rotated"
6. Undo stack updated

**Options:**
- Rotate 90° CW (default)
- Rotate 90° CCW (Ctrl+Shift+R)
- Rotate 180° (Ctrl+Alt+R)

**Feedback:**
- Rotation animation: 200ms
- Thumbnail regenerates with new orientation

### Delete Page

**Trigger**: User clicks "Delete Page" button or presses Delete key

**Flow:**
1. Confirmation dialog appears (if enabled in settings)
2. Dialog shows: "Delete X page(s)? This cannot be undone."
3. User clicks "Delete" or "Cancel"
4. If Delete:
   - Selected pages remove from document
   - Thumbnails animate out (fade + slide)
   - Remaining pages renumber
   - Next page auto-selects
   - Document marked as modified
   - Status bar shows "X page(s) deleted"
   - Undo stack updated

**Visual Feedback:**
- Deletion animation: 300ms fade out + slide up
- Remaining thumbnails: Smooth reflow
- Page numbers: Update immediately

**Constraints:**
- Cannot delete last page (show error: "Cannot delete the only page")
- Minimum 1 page must remain

### Extract Pages

**Trigger**: User clicks "Extract Page(s)" or presses Ctrl+X

**Flow:**
1. Extract dialog opens
2. Dialog shows:
   - Selected pages preview
   - Destination options:
     - "Save as new PDF"
     - "Copy to clipboard" (future)
   - Filename input (default: "original_extracted.pdf")
   - Location picker
3. User configures and clicks "Extract"
4. Progress indicator shows
5. New PDF file created
6. Success toast shows: "Pages extracted to filename.pdf"
7. Option to "Open extracted file" or "Close"

**Options:**
- Extract and remove from original (cut)
- Extract and keep in original (copy) - default
- Extract to new tab (future)

---

## Merge PDFs Workflow

### Trigger: Tools > Merge PDFs or Ctrl+M

**Flow:**

**Step 1: Enter Merge Mode**
1. Merge workspace opens (replaces center panel)
2. Left panel shows "Files to Merge" list (empty)
3. Center shows drop zone: "Drop PDF files here or click Add Files"
4. Right panel shows merge options
5. Toolbar shows: [Add Files] [Remove] [Clear All] [Merge] [Cancel]

**Step 2: Add Files**
1. User clicks "Add Files" or drags PDFs to drop zone
2. Files appear in left panel list with:
   - Filename
   - Page count
   - File size
   - Thumbnail preview
   - Drag handle for reordering
3. Center panel shows preview of all pages in merge order
4. Status bar shows "X files, Y total pages"

**Step 3: Reorder Files**
1. User drags files in left panel to reorder
2. Preview updates in real-time
3. Insertion indicator shows drop position

**Step 4: Configure Options**
1. Right panel shows:
   - Output filename
   - Page range per file (optional)
   - Bookmarks: "Preserve" or "Remove"
   - Metadata: "From first file" or "Custom"
2. User configures as needed

**Step 5: Execute Merge**
1. User clicks "Merge" button
2. Validation runs:
   - All files readable
   - No password-protected files (or password provided)
   - Sufficient disk space
3. Progress dialog shows:
   - Current file being processed
   - Overall progress bar
   - Estimated time remaining
   - Cancel button
4. On completion:
   - Success dialog: "Merged X files into filename.pdf"
   - Options: "Open merged file" or "Close"
5. Merge mode exits, return to normal workspace

**Cancellation:**
- User clicks Cancel during merge
- Confirmation: "Cancel merge operation?"
- If yes: Operation stops, partial file deleted, return to merge mode
- If no: Continue merging

**Error Handling:**
- Invalid file: Show error, allow removal and retry
- Password-protected: Prompt for password
- Insufficient space: Show error, suggest location change
- Corrupted file: Show error, allow skip or cancel

---

## Split PDF Workflow

### Trigger: Tools > Split PDF or Ctrl+Shift+M

**Flow:**

**Step 1: Enter Split Mode**
1. Split dialog opens over current document
2. Dialog shows:
   - Document preview with page numbers
   - Split method selector
   - Preview of resulting files
   - Output options

**Step 2: Choose Split Method**

**Option A: Split by Range**
1. User selects "Split by range"
2. Input field appears: "Enter ranges (e.g., 1-3, 5, 7-10)"
3. As user types, preview updates showing resulting files
4. Invalid ranges highlight in red
5. Valid ranges show file previews

**Option B: Split Every N Pages**
1. User selects "Split every N pages"
2. Number input appears
3. Preview shows resulting files
4. Example: "5" creates files of 5 pages each

**Option C: Split by Bookmarks**
1. User selects "Split by bookmarks"
2. If no bookmarks: Show message "No bookmarks found"
3. If bookmarks exist: Show list of bookmark-based splits
4. User can toggle which bookmarks to use as split points

**Step 3: Configure Output**
1. Output folder selection
2. Naming pattern:
   - "original_page_X.pdf"
   - "original_part_X.pdf"
   - Custom pattern with variables
3. Preview shows resulting filenames

**Step 4: Execute Split**
1. User clicks "Split" button
2. Validation runs
3. Progress dialog shows:
   - Files being created
   - Progress bar
   - Cancel option
4. On completion:
   - Success message: "Created X files"
   - Option to "Open folder" or "Close"

---

## Compress PDF Workflow

### Trigger: Tools > Compress or Ctrl+K

**Flow:**

**Step 1: Compression Dialog Opens**
1. Dialog shows current file size
2. Compression preset selector:
   - **High Quality** (minimal compression, ~80% size)
   - **Balanced** (good quality, ~50% size) - default
   - **Maximum Compression** (lower quality, ~30% size)
   - **Custom** (advanced options)
3. Preview shows estimated output size
4. Before/after comparison

**Step 2: Select Preset**
1. User selects preset
2. Preview updates with:
   - Estimated output size
   - Compression ratio
   - Quality preview (sample page)
3. Slider shows quality level

**Step 3: Custom Options (if selected)**
1. Image quality: 1-100 slider
2. Image resolution: DPI selector
3. Grayscale conversion: checkbox
4. Remove metadata: checkbox
5. Optimize fonts: checkbox
6. Real-time size estimate updates

**Step 4: Execute Compression**
1. User clicks "Compress" button
2. Save dialog appears for output file
3. Progress dialog shows:
   - Processing status
   - Progress bar
   - Cancel option
4. On completion:
   - Success message with size reduction
   - "Original: 5.2 MB → Compressed: 2.1 MB (60% reduction)"
   - Options: "Open compressed file" or "Close"

**Preview Feature:**
- Side-by-side comparison of original vs compressed page
- Zoom controls to inspect quality
- Different pages can be previewed

---

## Export Workflow

### Trigger: File > Export or Ctrl+E

**Flow:**

**Step 1: Export Dialog Opens**
1. Dialog shows export options:
   - Format: PDF (default), Images (PNG, JPEG), Text
   - Page range: All, Current, Selection, Custom
   - Quality settings (format-dependent)
   - Output location

**Step 2: Configure Export**

**PDF Export:**
- Version: PDF 1.4, 1.7, 2.0
- Optimization: Web, Print, Archive
- Security: Password, permissions
- Metadata: Preserve or remove

**Image Export:**
- Format: PNG, JPEG
- Resolution: 72, 150, 300 DPI
- Color: RGB, Grayscale
- One file per page or combined

**Text Export:**
- Format: Plain text, Markdown (future)
- Layout: Preserve or simple
- Encoding: UTF-8

**Step 3: Execute Export**
1. User clicks "Export" button
2. Save dialog appears
3. Progress shows for multi-page exports
4. On completion: Success message with file location

---

## Undo/Redo System

### Undo (Ctrl+Z)

**Supported Operations:**
- Page rotation
- Page deletion
- Page reordering
- Page extraction (if removed from original)
- Metadata changes

**Behavior:**
1. User presses Ctrl+Z or Edit > Undo
2. Last operation reverses
3. Document state restores to previous
4. Thumbnails update
5. Status bar shows "Undone: [operation]"
6. Redo becomes available

**Visual Feedback:**
- Brief highlight on affected pages
- Smooth animation of state change

### Redo (Ctrl+Y)

**Behavior:**
1. User presses Ctrl+Y or Edit > Redo
2. Previously undone operation re-applies
3. Document state moves forward
4. Status bar shows "Redone: [operation]"

**Undo Stack:**
- Maximum 50 operations
- Cleared on document close
- Cleared on new document open
- Preserved during save

---

## Progress and Cancellation

### Long-Running Operations

**Operations:**
- Opening large PDFs (>50 pages)
- Merging multiple files
- Splitting documents
- Compressing files
- Exporting to images
- OCR processing (future)

**Progress Dialog:**
```
┌─────────────────────────────────────┐
│ Processing...                       │
│                                     │
│ Merging files (3 of 5)              │
│ ████████████░░░░░░░░░░ 60%         │
│                                     │
│ Estimated time: 15 seconds          │
│                                     │
│            [Cancel]                 │
└─────────────────────────────────────┘
```

**Elements:**
- Operation name
- Current step (if multi-step)
- Progress bar (0-100%)
- Estimated time remaining
- Cancel button

**Cancellation:**
1. User clicks Cancel
2. Confirmation: "Cancel operation? Progress will be lost."
3. If yes: Operation stops, cleanup runs, return to previous state
4. If no: Continue operation

**Background Operations:**
- Thumbnail generation
- Auto-save
- Metadata extraction

These run without blocking UI, show progress in status bar only.

---

## Error Handling UX

### Error Types and Responses

**File Errors:**

**Invalid PDF:**
```
┌─────────────────────────────────────┐
│ ⚠ Cannot Open File                  │
│                                     │
│ The file "document.pdf" is not a    │
│ valid PDF or is corrupted.          │
│                                     │
│ [Try Another File]  [Cancel]        │
└─────────────────────────────────────┘
```

**Password-Protected:**
```
┌─────────────────────────────────────┐
│ 🔒 Password Required                │
│                                     │
│ Enter password for "secure.pdf":    │
│ [____________________________]      │
│                                     │
│ [Open]  [Cancel]                    │
└─────────────────────────────────────┘
```

**File Too Large:**
```
┌─────────────────────────────────────┐
│ ⚠ Large File Warning                │
│                                     │
│ This file is 250 MB. Opening large  │
│ files may take time and use         │
│ significant memory.                 │
│                                     │
│ Continue?                           │
│                                     │
│ [Open Anyway]  [Cancel]             │
└─────────────────────────────────────┘
```

**Insufficient Disk Space:**
```
┌─────────────────────────────────────┐
│ ⚠ Insufficient Disk Space           │
│                                     │
│ Not enough space to save file.      │
│ Required: 50 MB                     │
│ Available: 10 MB                    │
│                                     │
│ [Choose Different Location] [Cancel]│
└─────────────────────────────────────┘
```

**Operation Failed:**
```
┌─────────────────────────────────────┐
│ ✗ Operation Failed                  │
│                                     │
│ Failed to merge PDFs.               │
│                                     │
│ Error: Page 15 of file2.pdf is      │
│ corrupted.                          │
│                                     │
│ [View Details]  [Close]             │
└─────────────────────────────────────┘
```

### Error Recovery

**Auto-Recovery:**
- Unsaved changes: Auto-save every 5 minutes to temp location
- Crash recovery: Offer to restore last session on restart
- Failed operations: Preserve document state before operation

**User Actions:**
- Retry operation
- Skip problematic item
- Choose alternative
- Cancel and return to safe state

---

## Keyboard Navigation

### Global Shortcuts

```
File Operations:
Ctrl+O          Open file
Ctrl+S          Save
Ctrl+Shift+S    Save As
Ctrl+E          Export
Ctrl+W          Close document
Ctrl+Q          Quit application

Edit Operations:
Ctrl+Z          Undo
Ctrl+Y          Redo
Ctrl+A          Select all pages
Ctrl+D          Deselect all
Delete          Delete selected pages

View Operations:
Ctrl++          Zoom in
Ctrl+-          Zoom out
Ctrl+0          Actual size (100%)
Ctrl+1          Fit width
Ctrl+2          Fit page
F11             Fullscreen

Page Operations:
Ctrl+R          Rotate 90° CW
Ctrl+Shift+R    Rotate 90° CCW
Ctrl+X          Extract pages
Arrow Keys      Navigate pages

Tool Operations:
Ctrl+M          Merge PDFs
Ctrl+Shift+M    Split PDF
Ctrl+K          Compress
```

### Tab Navigation

**Order:**
1. Menu bar
2. Toolbar buttons
3. Left panel (pages list)
4. Center workspace
5. Right panel (properties)
6. Status bar

**Within Panels:**
- Tab: Move to next focusable element
- Shift+Tab: Move to previous
- Enter: Activate button/control
- Space: Toggle checkbox/select
- Arrow keys: Navigate lists

---

## Touch and Gesture Support (Future)

**Planned Gestures:**
- Pinch to zoom (workspace)
- Two-finger scroll (panels)
- Long press (context menu)
- Swipe (navigate pages)

**Touch Targets:**
- Minimum 44×44px for all interactive elements
- Increased spacing between touch targets
- Visual feedback on touch

---

## Accessibility Interactions

### Screen Reader Support

**Announcements:**
- Document loaded: "Opened document.pdf, 12 pages"
- Page selected: "Page 5 of 12 selected"
- Operation complete: "Pages rotated successfully"
- Error: "Error: Cannot delete last page"

**ARIA Labels:**
- All buttons have descriptive labels
- All form inputs have labels
- All icons have text alternatives
- All dialogs have titles

### Keyboard-Only Operation

**Requirements:**
- All functionality accessible via keyboard
- Visible focus indicators (2px blue outline)
- Logical tab order
- No keyboard traps
- Skip links for navigation

### High Contrast Mode

**Adaptations:**
- Increase border thickness
- Enhance focus indicators
- Ensure text contrast meets WCAG AAA
- Use patterns in addition to color

---

## Deliverables Summary

✅ **User Flow List** - 15+ detailed user flows documented
✅ **Interaction Rules** - Click, drag, keyboard, multi-select behaviors
✅ **Operation State Definitions** - Loading, success, error states
✅ **Error and Progress UX** - Comprehensive error handling and feedback
✅ **Import Flows** - Single file, multiple files, drag-and-drop
✅ **Selection Interactions** - Single, multi, range, all, none
✅ **Page Operations** - Rotate, delete, extract with full flows
✅ **Tool Workflows** - Merge, split, compress end-to-end
✅ **Undo/Redo System** - Complete reversible action system
✅ **Progress Handling** - Long-running operation feedback
✅ **Cancellation Behavior** - User control over operations
✅ **Keyboard Navigation** - Complete shortcut system
✅ **Accessibility** - Screen reader, keyboard-only, high contrast

---

## Implementation Notes

These interaction designs should guide:
1. **Event Handlers** - What triggers each interaction
2. **State Management** - How application state changes
3. **Visual Feedback** - What users see during interactions
4. **Error Handling** - How to recover from failures
5. **Performance** - When to show progress indicators

All interactions prioritize:
- **Discoverability** - Users can find features easily
- **Feedback** - Clear indication of system state
- **Efficiency** - Minimal steps to complete tasks
- **Safety** - Confirmation for destructive actions
- **Reversibility** - Undo support where possible
