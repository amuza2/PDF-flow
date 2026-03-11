# Phase 11: Quality, Testing, and UX Validation Planning

**Status**: Complete
**Date**: March 11, 2026

---

## 1. Usability Testing Scenarios

### UX-1: First Launch Experience
- App opens with dark theme, home screen visible
- "Open PDF" and "Merge PDFs" buttons are prominent
- Recent files list is empty on first launch
- Status bar shows "Ready"

### UX-2: Open and Browse PDF
1. Click "Open PDF" or use Ctrl+O
2. Select a PDF file via file picker
3. Sidebar populates with page thumbnails
4. Workspace grid shows page cards
5. Status bar updates with file name and page count
6. First page is not auto-selected (clean state)

### UX-3: Page Selection Workflows
1. Click a page — it becomes selected (highlighted border)
2. Ctrl+Click additional pages — multi-select
3. Shift+Click — range selection from last selected
4. Ctrl+A — select all pages
5. Selection count updates in status bar and right panel
6. Right panel operations enable/disable based on selection

### UX-4: Page Manipulation
1. Select page → Rotate CW/CCW/180 via toolbar, menu, or context menu
2. Select page → Delete via toolbar/menu/context → confirmation dialog appears
3. Select page → Move Up/Down via context menu or keyboard
4. Drag page in sidebar to reorder → new order persists

### UX-5: Merge Workflow
1. Tools → Merge PDFs or click "Merge PDFs" on home
2. Add multiple files via file picker
3. Reorder files in list
4. Remove unwanted files
5. Click Merge → save file picker → merged PDF created

### UX-6: Split Workflow
1. Open a PDF → Tools → Split PDF
2. Define page ranges (e.g., "1-3", "4-6")
3. Choose output folder and naming pattern
4. Click Split → files created in output folder

### UX-7: Extract Workflow
1. Select specific pages in sidebar/workspace
2. Right-click → Extract or use menu
3. Save file picker appears
4. Extracted PDF contains only selected pages

### UX-8: Compress Workflow
1. Open a PDF → Tools → Compress
2. Select compression preset (High Quality / Balanced / Maximum)
3. Save file picker → compressed file created
4. Compare file sizes to verify compression

### UX-9: Export Workflow
1. Open a PDF → Tools → Export
2. Choose format: PDF subset, PNG, JPEG, or Text
3. Configure options (DPI for images, page selection)
4. Export → files created at chosen location

### UX-10: Post-MVP Feature Workflows
1. Tools → Edit Metadata → modify title/author/subject/keywords → Save
2. Tools → Add Watermark → configure text/opacity/rotation → save to new file
3. Tools → Add Page Numbers → choose position/format → save to new file
4. Tools → Password Protect → set passwords → save protected file

### UX-11: Save Workflow
1. Make modifications (rotate, delete, reorder)
2. Ctrl+S → saves in place
3. Ctrl+Shift+S → Save As to new location
4. Title bar or status reflects modified state

### UX-12: Close and Reopen
1. Close document → UI returns to home screen
2. Recently opened file appears in recent files list
3. Click recent file → opens immediately

---

## 2. Manual Test Scenarios

### File Operations

| ID | Test | Steps | Expected |
|----|------|-------|----------|
| F-01 | Open valid PDF | Open → select file | Document loads, pages shown |
| F-02 | Open invalid file | Open → select non-PDF | Error handled gracefully, no crash |
| F-03 | Open large PDF (100+ pages) | Open → select large file | Loads with progress, thumbnails stream in |
| F-04 | Open password-protected PDF | Open → select encrypted file | Graceful error or password prompt |
| F-05 | Save modified document | Modify → Ctrl+S | File saved, modified flag cleared |
| F-06 | Save As | Ctrl+Shift+S → new path | New file created, original unchanged |
| F-07 | Close document | File → Close | Returns to home screen |
| F-08 | Open via recent files | Click recent entry | Document opens |
| F-09 | Drag-drop PDF onto window | Drop .pdf file | Document opens |

### Merge Operations

| ID | Test | Steps | Expected |
|----|------|-------|----------|
| M-01 | Merge 2 PDFs | Add 2 files → Merge | Output has combined pages |
| M-02 | Merge 5+ PDFs | Add 5 files → Merge | Output has all pages in order |
| M-03 | Merge with reorder | Add files → reorder → Merge | Output follows new order |
| M-04 | Merge single file | Add 1 file → Merge | Output identical to input |
| M-05 | Cancel merge | Add files → Cancel | No output created |

### Split Operations

| ID | Test | Steps | Expected |
|----|------|-------|----------|
| S-01 | Split into equal parts | Define ranges 1-5, 6-10 | Two output files |
| S-02 | Split single page ranges | 1-1, 2-2, 3-3 | Three single-page files |
| S-03 | Split with overlap | Ranges 1-3, 2-5 | Pages may repeat in outputs |
| S-04 | Invalid range | Range 0-0 or beyond page count | Handled gracefully |
| S-05 | Custom naming pattern | Use {original}_{n} | Files named correctly |

### Extract Operations

| ID | Test | Steps | Expected |
|----|------|-------|----------|
| E-01 | Extract single page | Select 1 → Extract | Single-page PDF created |
| E-02 | Extract multiple pages | Select 3 → Extract | 3-page PDF created |
| E-03 | Extract all pages | Select all → Extract | Full copy created |
| E-04 | No selection | Try Extract with none selected | Command disabled |

### Rotate Operations

| ID | Test | Steps | Expected |
|----|------|-------|----------|
| R-01 | Rotate CW 90° | Select → Rotate CW | Page rotated, thumbnail updates |
| R-02 | Rotate CCW 90° | Select → Rotate CCW | Page rotated opposite |
| R-03 | Rotate 180° | Select → Rotate 180 | Page flipped |
| R-04 | Rotate back to original | Rotate CW 4 times | Returns to 0° |
| R-05 | Rotate multiple pages | Select 3 → Rotate | All three rotated |

### Delete Operations

| ID | Test | Steps | Expected |
|----|------|-------|----------|
| D-01 | Delete single page | Select 1 → Delete → Confirm | Page removed, list renumbered |
| D-02 | Delete multiple pages | Select 3 → Delete → Confirm | Pages removed |
| D-03 | Delete last page | Try to delete when 1 page remains | Prevented (min 1 page) |
| D-04 | Cancel delete | Select → Delete → Cancel | No pages removed |

### Reorder Operations

| ID | Test | Steps | Expected |
|----|------|-------|----------|
| O-01 | Move page up | Select page 3 → Move Up | Page moves to position 2 |
| O-02 | Move page down | Select page 1 → Move Down | Page moves to position 2 |
| O-03 | Move first page up | Select page 1 → Move Up | No change (already first) |
| O-04 | Move last page down | Select last → Move Down | No change (already last) |
| O-05 | Drag-drop reorder | Drag page 5 to position 2 | Pages reordered, persisted |

### Compress Operations

| ID | Test | Steps | Expected |
|----|------|-------|----------|
| C-01 | Compress High Quality | Select preset → Compress | Output ≤ original size |
| C-02 | Compress Balanced | Select preset → Compress | Output smaller than HQ |
| C-03 | Compress Maximum | Select preset → Compress | Smallest output |
| C-04 | Cancel compress | Open dialog → Cancel | No output created |

### Export Operations

| ID | Test | Steps | Expected |
|----|------|-------|----------|
| X-01 | Export as PDF | Select PDF format → Export | Valid PDF created |
| X-02 | Export as PNG | Select PNG, 150 DPI → Export | PNG files created |
| X-03 | Export as JPEG | Select JPEG, 300 DPI → Export | JPEG files created |
| X-04 | Export as Text | Select Text → Export | Text file with page content |
| X-05 | Export selected pages | Select pages → Export subset | Only selected pages exported |

### Post-MVP Feature Operations

| ID | Test | Steps | Expected |
|----|------|-------|----------|
| PM-01 | Edit metadata | Edit all 4 fields → Save | Metadata persisted in PDF |
| PM-02 | Add watermark | Configure text/opacity → Apply | Watermark visible on all pages |
| PM-03 | Add page numbers | Choose position/format → Apply | Numbers on every page |
| PM-04 | Password protect | Set user password → Apply | PDF requires password to open |
| PM-05 | Password protect (owner) | Set owner password → Apply | PDF restricts editing |

---

## 3. Visual Consistency Checks

### Dark Theme

| ID | Check | Criteria |
|----|-------|----------|
| V-01 | Background colors | All panels use `#1E1E1E` / `#252526` / `#2D2D30` consistently |
| V-02 | Text colors | Primary `#E0E0E0`, Secondary `#B0B0B0`, Tertiary `#808080` |
| V-03 | Accent color | `#0078D4` used for primary buttons, selection highlights, status bar |
| V-04 | Border colors | `#3F3F46` for panel borders, `#0078D4` for selection |
| V-05 | Button styles | Primary (accent bg), Secondary (dark bg), Destructive (red) are distinct |
| V-06 | Hover states | Buttons and clickable items show visible hover feedback |
| V-07 | Selected state | Selected pages have distinct highlight + shadow |
| V-08 | Dialog consistency | All dialogs use same dark background, heading style, button layout |
| V-09 | Font consistency | Consistent font sizes: 10px labels, 12px body, 14px headings, 18px dialog titles |
| V-10 | Icon/text alignment | Labels align with their controls, no clipping |

### Layout

| ID | Check | Criteria |
|----|-------|----------|
| L-01 | Three-panel layout | Left sidebar, center workspace, right panel all visible |
| L-02 | Panel sizing | Sidebar ~240px, right panel ~220px, center fills remaining |
| L-03 | Splitter behavior | GridSplitter between sidebar and workspace resizes correctly |
| L-04 | Status bar | Always visible at bottom, shows file info + selection count |
| L-05 | Menu bar | All menu items accessible, keyboard shortcuts shown |
| L-06 | Toolbar | Quick access buttons visible when document loaded |
| L-07 | Home screen | Visible when no document is open, hidden when document loaded |
| L-08 | Scroll behavior | Sidebar and workspace scroll independently for large documents |
| L-09 | Zoom controls | Workspace zoom +/- buttons and percentage display work |
| L-10 | Context menus | Right-click on pages shows correct menu items |

---

## 4. Performance Expectations

| Scenario | Pages | Expected Load Time | Expected Thumbnail Time | Memory |
|----------|-------|--------------------|-----------------------|--------|
| Small PDF | 1-10 | < 1 second | < 2 seconds | < 100 MB |
| Medium PDF | 10-50 | < 2 seconds | < 5 seconds | < 200 MB |
| Large PDF | 50-200 | < 5 seconds | < 15 seconds | < 500 MB |
| Very Large PDF | 200+ | < 10 seconds | < 30 seconds (streamed) | < 1 GB |

### Performance Criteria
- **Thumbnail rendering**: Should stream progressively (first thumbnails visible quickly)
- **UI responsiveness**: Main thread must not freeze during PDF operations (all ops are async)
- **Save operations**: Should complete within 2x the load time
- **Merge operations**: Linear with total page count
- **Export to images**: Proportional to page count × DPI

---

## 5. Accessibility Expectations

| ID | Requirement | Status |
|----|------------|--------|
| A-01 | Tab navigation between panels | Should work: sidebar → workspace → right panel |
| A-02 | Enter/Space to activate buttons | Standard Avalonia button behavior |
| A-03 | Escape to close dialogs | All dialogs should close on Escape |
| A-04 | Keyboard shortcuts for common ops | Ctrl+O, Ctrl+S, Ctrl+Shift+S, Ctrl+A, Delete, Ctrl+R |
| A-05 | Focus visibility | Focused elements should have visible outline |
| A-06 | Screen reader text | TextBlock elements provide content for AT |
| A-07 | No color-only indicators | Selection uses border + shadow, not just color |
| A-08 | Sufficient contrast | Text on dark background meets 4.5:1 ratio |

### Known Gaps
- Full keyboard navigation between page items in sidebar/workspace not yet implemented
- No ARIA-equivalent labels on custom controls
- Focus ring styling may need enhancement for Avalonia

---

## 6. Error Recovery Expectations

| Scenario | Expected Behavior |
|----------|------------------|
| File not found (recent file deleted) | Show error message, remove from recent list |
| File locked by another process | Show error message "File is in use" |
| Disk full during save | Show error, original file preserved via temp-file pattern |
| Invalid PDF (corrupted) | Show error message, no crash |
| Operation fails mid-way (rotate, delete) | Restore from temp backup, show error |
| Network drive disconnected | Show I/O error, no crash |
| Out of memory (very large PDF) | Graceful degradation, show warning |
| Dialog cancelled | No changes made, clean return to previous state |
| Invalid user input in dialogs | Validation prevents submission or shows inline error |

### Temp-File Safety Pattern (Implemented)
All destructive operations follow this pattern:
1. Copy original to `.~filename.pdf.tmp`
2. Perform operation on original
3. On success: delete temp file
4. On failure: restore from temp file

---

## 7. Acceptance Review Process

### Pre-Release Checklist

#### Build Quality
- [ ] `dotnet build` — 0 errors, 0 warnings
- [ ] App launches without crash on Linux
- [ ] App launches without crash on Windows (if cross-platform target)
- [ ] No unhandled exceptions during normal use

#### Core Workflow Verification
- [ ] Open PDF — works with various file sizes
- [ ] Save / Save As — preserves content integrity
- [ ] Merge — combines files correctly
- [ ] Split — creates correct page ranges
- [ ] Extract — extracts selected pages
- [ ] Delete — removes pages with confirmation
- [ ] Reorder — drag-drop and move up/down persist
- [ ] Rotate — CW/CCW/180 with thumbnail refresh
- [ ] Compress — reduces file size
- [ ] Export — PDF/PNG/JPEG/Text all functional

#### Post-MVP Features
- [ ] Edit Metadata — persists to PDF
- [ ] Add Watermark — visible on output pages
- [ ] Add Page Numbers — correct positions and numbering
- [ ] Password Protect — enforces password on open

#### UI/UX
- [ ] Dark theme consistent across all views
- [ ] All buttons/commands enable/disable correctly
- [ ] Context menus work in sidebar and workspace
- [ ] Status bar updates accurately
- [ ] Zoom controls functional
- [ ] Home screen ↔ document view transitions clean

#### Stability
- [ ] Open/close 10 documents in sequence — no memory leak
- [ ] Rapid operations (fast clicking) — no crash
- [ ] Cancel all dialogs — no side effects
- [ ] Error scenarios — graceful messages, no crashes

### Release Readiness Criteria

| Criterion | Threshold |
|-----------|-----------|
| Build status | 0 errors, 0 warnings |
| Core workflow tests | 100% pass |
| Post-MVP feature tests | 100% pass |
| Visual checks | All V-01 through V-10 pass |
| Layout checks | All L-01 through L-10 pass |
| Critical bugs | 0 open |
| Major bugs | 0 open |
| Minor bugs | ≤ 3 open (documented) |
| Performance | Meets targets for small/medium PDFs |
| Accessibility | A-01 through A-04 pass |

---

## Summary

This document defines the complete quality gate for PDF Toolbox:
- **12 usability scenarios** covering all user workflows
- **50+ manual test cases** across all feature areas
- **10 visual consistency checks** + **10 layout checks**
- **Performance targets** for 4 PDF size tiers
- **8 accessibility requirements** with known gaps documented
- **9 error recovery scenarios** with expected behaviors
- **Pre-release checklist** with 20+ verification items
- **Release readiness criteria** with quantified thresholds
