# PDF Toolbox Project To-Do Phases

## Purpose

This document organizes the PDF Toolbox work into phased milestones.

The project should begin with **UI/UX planning and design first**, and only after that move into feature implementation.

This is a planning document only. No code should be written until the relevant design and planning phases are complete.

## Planning Principles

- Start with the product experience and workspace design
- Define the Photoshop-inspired dark desktop UX before building features
- Validate screen structure, user flows, and interactions early
- Implement features only after the UI foundation is clear
- Build in layers: shell, workflows, core PDF operations, then advanced tools

## Phase 1: Product UX Foundation

### Goals
- Define the overall desktop app experience
- Establish the visual and interaction direction
- Clarify how users move through the workspace

### To-Do
- Define the primary product goals for the first release
- Confirm the main user types such as students, office workers, and scan-heavy users
- Define the app positioning as a PDF toolbox focused on scanned documents and productivity workflows
- Finalize the design direction inspired by Photoshop-style dark desktop software
- Define core UX principles such as speed, clarity, workspace focus, and professional feel
- Decide how much of the interface should resemble creative tools versus office utilities
- Identify the most important workflows for the first release

### Deliverables
- Product direction summary
- UX principles list
- First-release user workflow list
- Confirmed design style direction

## Phase 2: Information Architecture and Navigation

### Goals
- Plan the overall app structure before implementation
- Define where tools, previews, pages, and file actions live

### To-Do
- Define the main application shell layout
- Plan the top toolbar structure
- Plan the left thumbnail/sidebar behavior
- Plan the central preview/workspace area
- Plan the right-side properties and tool settings panel
- Plan the bottom status and progress area
- Define tabbed workspace behavior for multiple open documents
- Define recent files behavior
- Define drag-and-drop entry points
- Define command grouping for page tools, file tools, export tools, and automation tools

### Deliverables
- Application layout map
- Navigation model
- Workspace panel definitions
- Tool grouping structure

## Phase 3: Visual Design System

### Goals
- Establish a consistent visual language for the entire application
- Create the Photoshop-like dark theme and premium desktop feel

### To-Do
- Define dark mode palette
- Define accent colors and semantic colors for actions, warnings, errors, and success states
- Define typography scale for titles, panels, controls, status text, and metadata
- Define spacing rules and panel density
- Define icon style and toolbar icon behavior
- Define button hierarchy for primary, secondary, destructive, and subtle actions
- Define input styling for forms, ranges, and settings panels
- Define card and panel appearance for files, previews, and tool sections
- Define hover, focus, selected, active, and disabled states
- Define loading, processing, and progress visuals
- Define empty states for no document loaded and no page selected

### Deliverables
- Visual design tokens list
- Theme guidance
- Component state rules
- Desktop dark mode styling direction

## Phase 4: Interaction Design and UX Flows

### Goals
- Define how users interact with documents and tools
- Reduce friction before implementation starts

### To-Do
- Define import flow for single and multiple PDFs
- Define drag-and-drop behavior for files and pages
- Define selection behavior for pages, including multi-select
- Define reorder interaction for thumbnail grids
- Define rotate, delete, and extract interactions
- Define split-by-range flow and validation behavior
- Define merge workflow from file import to export
- Define compression preset selection flow
- Define export flow and save destination behavior
- Define undo and redo expectations for page operations
- Define progress and cancellation behavior for long-running actions
- Define error handling UX for invalid files, password-protected files, and failed exports

### Deliverables
- User flow list
- Interaction rules
- Operation state definitions
- Error and progress UX guidance

## Phase 5: Screen and View Planning

### Goals
- Plan each major screen or workspace view before implementation

### To-Do
- Define the home/start screen
- Define the main document workspace screen
- Define the merge workflow screen or mode
- Define split and extract workflow screens or panels
- Define compression settings panel
- Define export confirmation dialog or flow
- Define settings/preferences screen
- Define recent files view if included in MVP
- Define placeholder screens or states for future premium tools

### Deliverables
- Screen inventory
- Screen purpose descriptions
- View-level responsibilities
- Dialog and panel map

## Phase 6: MVP Scope Lock

### Goals
- Freeze the first implementation scope after design planning is complete

### MVP Features
- Import and preview PDFs
- Merge multiple PDFs
- Split by range
- Extract pages
- Delete pages
- Reorder pages with drag-and-drop
- Rotate pages
- Compress with presets
- Export new file

### To-Do
- Confirm each MVP feature is reflected in the planned UI
- Remove or defer non-essential features from the first build
- Identify what is required for MVP versus post-MVP
- Define acceptance criteria for each MVP feature
- Identify the highest-risk feature areas
- Confirm the output/export expectations for first release

### Deliverables
- Locked MVP scope
- MVP acceptance criteria list
- Deferred features list

## Phase 7: Technical Architecture Planning

### Goals
- Plan the application architecture before coding begins
- Ensure the UI structure supports future expansion

### To-Do
- Define solution structure for Avalonia UI application
- Define MVVM boundaries using CommunityToolkit.Mvvm
- Define how views, view models, services, and models should be separated
- Define document state management approach
- Define page thumbnail and preview loading strategy
- Define command handling approach for toolbar and contextual actions
- Define dialog and modal strategy
- Define theming approach using Avalonia Material Design
- Define future extension points for OCR, batch processing, and automation
- Define how long-running PDF operations should report progress

### Deliverables
- High-level architecture outline
- Module responsibility map
- MVVM structure plan
- Service boundary definitions

## Phase 8: Application Shell Implementation Preparation

### Goals
- Prepare the first implementation phase without building feature logic yet

### To-Do
- Prepare the list of views required for the app shell
- Prepare the list of view models required for the app shell
- Define initial command list for navigation and shell actions
- Prepare theme setup requirements
- Define panel resizing and docking expectations if needed
- Define what mock data or placeholder states are needed for early UI development

### Deliverables
- App shell implementation checklist
- Initial UI component inventory
- View/view model mapping

## Phase 9: Core PDF Workflow Implementation Order

### Goals
- Sequence the actual implementation work after UI/UX planning is complete

### To-Do
- Implement import and file intake flow
- Implement document preview foundation
- Implement page thumbnail rendering strategy
- Implement merge workflow
- Implement split-by-range workflow
- Implement extract pages workflow
- Implement delete pages workflow
- Implement page reorder workflow
- Implement rotation workflow
- Implement compression preset workflow
- Implement export workflow

### Deliverables
- Ordered core implementation roadmap
- Feature dependency sequence
- Core workflow milestone list

## Phase 10: Post-MVP Features

### Goals
- Organize follow-up work after the first release foundation is stable

### Post-MVP Feature Groups

#### Office and Productivity
- Add watermark
- Add page numbers
- Add header/footer
- Edit metadata
- Password protect PDFs
- Restrict permissions
- Images to PDF

#### Scanned Document Tools
- OCR support
- Deskew scanned pages
- Crop scan borders
- Auto orientation detection
- Batch scan cleanup
- Grayscale cleanup improvements

#### Automation and Power Features
- Batch processing
- Saved presets
- Action pipelines
- Folder watcher

#### Advanced Features
- PDF compare
- Duplicate page finder
- Annotation viewer
- Bookmark editor
- Form filler
- Signature support
- Extract attachments
- Markdown export
- PDF to Word exploration

### Deliverables
- Post-MVP roadmap
- Feature prioritization list
- Expansion path by product direction

## Phase 11: Quality, Testing, and UX Validation Planning

### Goals
- Ensure the product experience remains strong as features are added

### To-Do
- Define usability testing scenarios for core workflows
- Define manual test scenarios for merge, split, extract, reorder, rotate, compress, and export
- Define visual consistency checks for dark theme and workspace layout
- Define performance expectations for medium and large PDF files
- Define accessibility expectations for keyboard navigation and focus visibility
- Define error recovery expectations for failed operations
- Define acceptance review process before release

### Deliverables
- UX validation checklist
- Manual testing checklist
- Release readiness criteria

## Suggested Execution Order

1. Phase 1: Product UX Foundation
2. Phase 2: Information Architecture and Navigation
3. Phase 3: Visual Design System
4. Phase 4: Interaction Design and UX Flows
5. Phase 5: Screen and View Planning
6. Phase 6: MVP Scope Lock
7. Phase 7: Technical Architecture Planning
8. Phase 8: Application Shell Implementation Preparation
9. Phase 9: Core PDF Workflow Implementation Order
10. Phase 10: Post-MVP Features
11. Phase 11: Quality, Testing, and UX Validation Planning

## Immediate Next Focus

Before coding begins, the next work should be:
- finalize the workspace layout
- define the dark theme direction in detail
- map the main user flows
- lock the MVP feature set
- prepare the technical architecture plan

## Important Note

This project should **not** begin by implementing PDF feature logic.

It should begin with:
- UI/UX definition
- workspace planning
- screen design
- interaction planning
- architecture planning

Only after those are clear should implementation start.
