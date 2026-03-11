# Phase 6: MVP Scope Lock

## Purpose

This document freezes the first implementation scope for PDF Toolbox after the completion of design planning (Phases 1–5). It cross-references the MVP feature list from `SOFTWARE_SPECIFICATION.md` against the planned UI from `PHASE_5_SCREEN_PLANNING.md`, defines acceptance criteria, identifies risks, and separates MVP from post-MVP work.

**Scope Lock Date**: March 11, 2026

---

## MVP Feature List

The following features constitute the locked first release, as defined in the Software Specification's Recommended MVP Feature Set:

| # | Feature | Planned Screen/Panel | Current Status |
|---|---------|---------------------|---------------|
| 1 | Import and preview PDFs | Home Screen, Document Workspace | ✅ Implemented (open, drop, thumbnails via Docnet+SkiaSharp) |
| 2 | Merge multiple PDFs | Merge Workflow Screen | ✅ Implemented (MergeViewModel + MergeWindow) |
| 3 | Split by range | Split Workflow Panel | ✅ Implemented (SplitViewModel + SplitDialog) |
| 4 | Extract pages | Extract Workflow Panel | ✅ Implemented (ExtractViewModel + ExtractDialog) |
| 5 | Delete pages | Document Workspace (page ops) | ✅ Implemented (service + VM + UI + ConfirmationDialog) |
| 6 | Reorder pages with drag-and-drop | Pages Panel (left sidebar) | ✅ Implemented (DnD + Move Up/Down buttons) |
| 7 | Rotate pages | Document Workspace (page ops) | ✅ Implemented (CW 90°, CCW 90°, 180°) |
| 8 | Compress with presets | Compression Settings Dialog | ✅ Implemented (CompressViewModel + CompressDialog) |
| 9 | Export new file | Export Dialog | ✅ Implemented (PDF, PNG, JPEG, Text export) |

---

## MVP Feature ↔ UI Screen Cross-Reference

### Feature 1: Import and Preview PDFs

**Screens involved:**
- Home/Start Screen (Screen 1) — quick actions, drop zone, recent files
- Document Workspace Screen (Screen 2) — page list, center preview, properties

**UI coverage:** ✅ Fully designed in Phase 5
- Open PDF button, drag-and-drop zone, recent files panel
- Pages panel with thumbnails, center workspace preview, properties panel

**Gap:** PDF rendering/thumbnails not yet possible (PdfSharp has no renderer). Placeholder rectangles used.

### Feature 2: Merge Multiple PDFs

**Screens involved:**
- Merge Workflow Screen (Screen 3)

**UI coverage:** ✅ Fully designed in Phase 5
- Files list panel, preview grid, output options, merge toolbar

**Gap:** No merge service method. No dedicated ViewModel or View yet.

### Feature 3: Split by Range

**Screens involved:**
- Split Workflow Panel (Screen 4)

**UI coverage:** ✅ Fully designed in Phase 5
- Split method selector (range, every N pages, bookmarks), preview, output config

**Gap:** No split service method. No dedicated dialog View yet.

### Feature 4: Extract Pages

**Screens involved:**
- Extract Workflow Panel (Screen 5)

**UI coverage:** ✅ Fully designed in Phase 5
- Selection summary, thumbnails, extract options (copy/cut), output config

**Gap:** No extract service method. Stub command only.

### Feature 5: Delete Pages

**Screens involved:**
- Document Workspace Screen (Screen 2) — toolbar, right panel, pages panel

**UI coverage:** ✅ Fully designed and implemented
- Delete button in toolbar and right panel, selection-based CanExecute

**Gap:** No confirmation dialog before destructive action (Phase 5 Screen 11 planned but not built).

### Feature 6: Reorder Pages (Drag-and-Drop)

**Screens involved:**
- Pages Panel (left sidebar)

**UI coverage:** ✅ Designed in Phase 5 (drag handles, insertion indicators)

**Gap:** No drag-and-drop reorder implementation. No service method for page move/reorder.

### Feature 7: Rotate Pages

**Screens involved:**
- Document Workspace Screen (Screen 2) — toolbar, right panel

**UI coverage:** ✅ Fully designed and implemented
- Rotate button, selection-based CanExecute, rotation tracking in PageInfo

**Gap:** Only 90° CW supported. Specification mentions 90°, 180°, 270° options.

### Feature 8: Compress with Presets

**Screens involved:**
- Compression Settings Dialog (Screen 6)

**UI coverage:** ✅ Fully designed in Phase 5
- 4 presets, quality preview, custom options, estimated output size

**Gap:** No compression service. No dialog View. PdfSharp has limited compression support — may need additional library.

### Feature 9: Export New File

**Screens involved:**
- Export Dialog (Screen 7)

**UI coverage:** ✅ Fully designed in Phase 5
- Format selector, page range, format-specific options, output config

**Gap:** No export service beyond basic Save/SaveAs. No dialog View.

---

## MVP Acceptance Criteria

### AC-1: Import and Preview PDFs

- [ ] User can open a PDF via file dialog (Ctrl+O)
- [ ] User can open a PDF via drag-and-drop onto the window
- [ ] Application displays page list in left sidebar with page numbers, sizes, and rotation
- [ ] Center workspace shows page thumbnails or preview (at minimum placeholder with document metadata)
- [ ] Right panel shows document info (filename, size, page count, dates, author)
- [ ] Recent files list populates and allows reopening
- [ ] Status bar shows operation feedback
- [ ] Invalid/missing files show clear error messages

### AC-2: Merge Multiple PDFs

- [ ] User can enter merge mode from Home or Workspace (menu, toolbar, or Ctrl+M)
- [ ] User can add multiple PDF files via file dialog
- [ ] Files display in a list with name, page count, and size
- [ ] User can reorder files via drag-and-drop
- [ ] User can remove individual files or clear all
- [ ] Merge executes and produces a valid combined PDF
- [ ] Output file opens automatically in workspace
- [ ] Errors (invalid files, permissions) show clear messages

### AC-3: Split by Range

- [ ] User can open split dialog from workspace (menu or Ctrl+Shift+M)
- [ ] User can enter custom page ranges (e.g., "1-3, 5, 7-10")
- [ ] Preview shows resulting files with page counts
- [ ] User can configure output folder and naming pattern
- [ ] Split executes and produces valid PDF files
- [ ] Invalid ranges show validation errors
- [ ] Success/failure reported via status message

### AC-4: Extract Pages

- [ ] User can open extract dialog with pages selected
- [ ] Dialog shows selected pages with thumbnails or page numbers
- [ ] User can choose copy (keep in original) or cut (remove from original)
- [ ] User can configure output filename and location
- [ ] Extract executes and produces a valid PDF with selected pages
- [ ] Original document updates if "cut" was chosen
- [ ] Success/failure reported via status message

### AC-5: Delete Pages

- [ ] User can select one or more pages in the pages panel
- [ ] Delete button enabled only when pages are selected
- [ ] Cannot delete all pages (at least 1 must remain)
- [ ] Confirmation dialog appears before deletion (Phase 5 Screen 11)
- [ ] Pages removed from document and UI list
- [ ] Page numbers re-index after deletion
- [ ] Document marked as modified
- [ ] Status bar shows result

### AC-6: Reorder Pages (Drag-and-Drop)

- [ ] User can drag a page thumbnail in the left panel
- [ ] Visual insertion indicator shows drop position
- [ ] Page moves to new position on drop
- [ ] Page numbers re-index after reorder
- [ ] Document marked as modified
- [ ] Multi-select drag moves all selected pages together

### AC-7: Rotate Pages

- [ ] User can rotate selected page(s) via toolbar, menu, or right panel
- [ ] Rotation options: 90° CW (primary), 90° CCW, 180°
- [ ] Rotation reflects in page info display
- [ ] Document marked as modified
- [ ] Status bar shows result

### AC-8: Compress with Presets

- [ ] User can open compression dialog from workspace
- [ ] Current file size displayed prominently
- [ ] 4 presets available: High Quality, Balanced, Maximum, Custom
- [ ] Estimated output size shown
- [ ] Compress executes and produces a smaller PDF
- [ ] User can save compressed file to chosen location
- [ ] Success/failure reported with size comparison

### AC-9: Export New File

- [ ] User can open export dialog from workspace (File > Export or Ctrl+E)
- [ ] Format options: PDF (primary), Images (PNG/JPEG), Text
- [ ] Page range selection: All, Current, Selection, Custom
- [ ] Format-specific options available
- [ ] Export executes and produces output file(s)
- [ ] Success/failure reported via status message

---

## Highest-Risk Feature Areas

### Risk 1: PDF Rendering (CRITICAL)

- **Impact**: Affects Features 1, 2, 3, 4, 6, 8
- **Problem**: PdfSharp does not include PDF page rendering. Without rendering, there are no thumbnails, no page previews, and no quality comparison for compression.
- **Mitigation**: Add SkiaSharp + PDFium wrapper (e.g., `Docnet.Core` or `PdfiumViewer`) for rasterizing PDF pages. Alternatively, use a minimal approach: render page 1 only for document preview, generate small thumbnails asynchronously.
- **Fallback**: Placeholder rectangles with page metadata (current state). Functional but significantly reduced UX.
- **Priority**: Must resolve before most MVP features feel complete.

### Risk 2: PDF Compression (HIGH)

- **Impact**: Feature 8
- **Problem**: PdfSharp has limited compression capabilities. True image downscaling, metadata stripping, and quality presets require deeper PDF manipulation than PdfSharp provides out of the box.
- **Mitigation**: Investigate `iText7` (AGPL), `QuestPDF`, or command-line `ghostscript` integration. Consider a simpler first pass: re-save with PdfSharp optimization flags, strip metadata, reduce image quality where possible.
- **Fallback**: MVP ships with basic "re-save optimized" only. Full preset compression deferred to post-MVP.

### Risk 3: Merge Implementation (MEDIUM-HIGH)

- **Impact**: Feature 2
- **Problem**: PdfSharp supports page-level import from multiple documents, but bookmark preservation, metadata merging, and large-file handling need careful implementation.
- **Mitigation**: Implement basic page-by-page merge first. Bookmark preservation as optional/deferred.
- **Fallback**: Basic merge without bookmark or metadata preservation.

### Risk 4: Split/Extract File I/O (MEDIUM)

- **Impact**: Features 3, 4
- **Problem**: Splitting creates multiple output files. Need safe temp-file workflow to avoid data loss. Current implementation modifies files in place.
- **Mitigation**: Implement temp-file copy workflow before any destructive operation. Write to temp, validate, then move to final destination.
- **Fallback**: Warn users prominently about in-place modification risk.

### Risk 5: Drag-and-Drop Page Reorder (MEDIUM)

- **Impact**: Feature 6
- **Problem**: Avalonia drag-and-drop within an ItemsControl requires careful event handling, hit testing, and visual feedback. The current page list uses ItemsControl, not ListBox.
- **Mitigation**: Use Avalonia's built-in drag-drop behaviors or switch to ListBox with custom drag adorners. Reference Avalonia samples for ItemsControl DnD.
- **Fallback**: Provide "Move Up" / "Move Down" buttons as simpler alternative. DnD as enhancement.

---

## MVP vs Post-MVP Classification

### MVP (First Release) — LOCKED

| Feature | Complexity | Dependencies |
|---------|-----------|-------------|
| Import and preview PDFs | Medium | PDF rendering (Risk 1) |
| Merge multiple PDFs | High | Merge service, dedicated screen |
| Split by range | Medium | Split service, dialog |
| Extract pages | Medium | Extract service, dialog |
| Delete pages | Low | ✅ Done (add confirmation dialog) |
| Reorder pages (drag-and-drop) | Medium | DnD implementation (Risk 5) |
| Rotate pages | Low | ✅ Done (add rotation options) |
| Compress with presets | High | Compression library (Risk 2) |
| Export new file | Medium | Export service, dialog |

### Supporting MVP Infrastructure

| Item | Status | Notes |
|------|--------|-------|
| Home/Start Screen | ✅ Implemented | Polish needed |
| Document Workspace Screen | ✅ Implemented | Preview placeholder |
| Pages Panel (left sidebar) | ✅ Implemented | Needs thumbnails, DnD |
| Properties Panel (right sidebar) | ✅ Implemented | Functional |
| Tools Panel (right sidebar) | ✅ Implemented | Functional |
| Menu Bar | ✅ Implemented | All commands wired |
| Toolbar | ✅ Implemented | All buttons wired |
| Status Bar | ✅ Implemented | Functional |
| Design System (tokens, styles) | ✅ Implemented | Complete |
| Confirmation Dialog | ❌ Not built | Needed for delete, close modified |
| Page selection (click, Ctrl, Shift) | ⚠️ Partial | Click works, Shift+Click missing |
| Keyboard shortcuts | ⚠️ Partial | Ctrl+O/S/W work via menu |

### Post-MVP (Deferred)

| Feature | Reason for Deferral |
|---------|-------------------|
| Watermark | Not in MVP spec; requires rendering |
| Page numbers / headers / footers | Not in MVP spec |
| Password protect / unlock | Not in MVP spec |
| Restrict permissions | Not in MVP spec |
| Redact content | Not in MVP spec; complex |
| Edit metadata | Nice-to-have; not core workflow |
| Bookmark editor | Not in MVP spec |
| OCR support | Requires external engine (Tesseract) |
| Deskew scanned pages | Requires image processing |
| Crop scan borders | Requires image processing |
| Auto orientation detection | Requires ML/heuristics |
| Batch scan cleanup | Requires image processing pipeline |
| Batch processing | Post-MVP automation feature |
| Saved presets | Post-MVP automation feature |
| Action pipelines | Post-MVP automation feature |
| Folder watcher | Post-MVP automation feature |
| PDF compare | Advanced feature |
| Duplicate page finder | Advanced feature |
| Form filler | Advanced feature |
| Signature support | Advanced feature |
| Extract attachments | Advanced feature |
| PDF to Word / Markdown | Ambitious; needs research |
| Images to PDF | Nice-to-have; not core |
| Undo/redo system | Desirable but complex; defer to post-MVP or late MVP |
| Settings/Preferences dialog | Defer to post-MVP (hardcode sensible defaults) |
| About dialog | Low priority; can ship without |
| Tabbed workspace (multiple docs) | Complex; single-document MVP is sufficient |
| Context menus | Enhancement; not blocking |
| Theme switching (Light/System) | Dark-only for MVP |

---

## Output/Export Expectations for First Release

### Save (Ctrl+S)
- Overwrites the currently open file with modifications (rotation, deletion, reorder)
- Shows "Document saved successfully" or error message
- Clears the modified flag

### Save As
- Saves a copy to a new location chosen by the user
- Updates the working file path to the new location
- Shows success/error status

### Export (Ctrl+E)
- **PDF export**: Save with optional page range selection
- **Image export (PNG/JPEG)**: Render selected pages as images (depends on rendering capability — Risk 1)
- **Text export**: Extract selectable text from pages
- If rendering is not available at MVP, image export is deferred and clearly communicated in the UI

### Merge Output
- Produces a single PDF combining all input files in user-specified order
- User chooses output filename and location

### Split Output
- Produces multiple PDF files based on split configuration
- User chooses output folder and naming pattern
- Files named with pattern: `{original}_part_{n}.pdf`

### Compress Output
- Produces a compressed copy of the current document
- User chooses output location
- Original file untouched

### Extract Output
- Produces a new PDF with selected pages
- User chooses output filename and location
- Original document updated only if "cut" mode selected

---

## Implementation Priority Order

Based on risk analysis and dependency mapping, the recommended implementation sequence is:

### Tier 1: Foundation (unblocks everything)
1. **PDF rendering / thumbnail generation** — Resolve Risk 1
2. **Temp-file workflow** — Safe file operations for all mutations
3. **Confirmation dialog** — Needed by delete, close-modified, and destructive actions

### Tier 2: Core Operations (high value, lower risk)
4. **Reorder pages (drag-and-drop)** — Core UX differentiator
5. **Rotate page options** — Add 90° CCW and 180° to existing implementation
6. **Page selection improvements** — Shift+Click range select

### Tier 3: Workflows (highest value, highest effort)
7. **Merge PDFs** — New screen, new service methods, file management
8. **Split PDF** — New dialog, new service methods, multi-file output
9. **Extract pages** — New dialog, leverages split/merge service patterns

### Tier 4: Advanced Operations
10. **Compress with presets** — Depends on library choice (Risk 2)
11. **Export dialog** — Multi-format export; image export depends on rendering

---

## Scope Lock Verification Checklist

- [x] Every MVP feature has a corresponding planned UI screen (Phase 5)
- [x] Every MVP feature has defined acceptance criteria
- [x] Highest-risk features identified with mitigation strategies
- [x] Non-MVP features explicitly listed and deferred
- [x] Output/export expectations defined for all file operations
- [x] Implementation priority order established
- [x] Supporting infrastructure gaps identified
- [x] No feature in MVP scope lacks a design specification

---

## Decision Log

| Decision | Rationale |
|----------|-----------|
| Single-document workspace for MVP | Multi-tab adds significant complexity; single doc covers all core workflows |
| Dark theme only for MVP | Consistent with Photoshop-inspired direction; reduces theming work |
| No undo/redo for MVP | Complex state management; temp-file workflow provides some safety |
| No settings dialog for MVP | Hardcode sensible defaults; settings add no core value |
| Bookmark preservation optional in merge | PdfSharp bookmark handling is fragile; basic merge is the priority |
| Compression may ship as basic re-save | True compression needs library evaluation; don't block MVP on this |
| Image export depends on rendering | If rendering solved, image export is straightforward; otherwise defer |

---

**Phase 6 Status**: ✅ **MVP SCOPE LOCKED**

The first implementation scope is frozen. All 9 MVP features are verified against planned UI, have acceptance criteria, and are risk-assessed. Non-MVP features are explicitly deferred. Implementation should proceed in the priority order defined above, starting with PDF rendering and safe file operations.
