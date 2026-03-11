# PDF Toolbox Avalonia MVVM Workflow

Every time you choose to apply a rule(s), explicitly state the rule(s) in the output. You can abbreviate the rule description to a single word or phrase.

## Project Context
Desktop PDF workflow application built with C# and Avalonia.
- Focused on fast document operations (open, save, rotate, delete, split, merge).
- Uses CommunityToolkit.MVVM for predictable ViewModel state and command wiring.
- Uses Material.Avalonia and project design tokens for consistent UI styling.
- Targets maintainable MVVM separation with testable service and ViewModel layers.

## Code Style and Structure
- Write concise, technical C# code with accurate examples.
- Use MVVM and declarative bindings; avoid business logic in code-behind.
- Prefer composition and modularization over duplication.
- Use descriptive names with auxiliary verbs (for example: `isLoading`, `hasSelection`, `canSave`).
- Structure repository files as follows:
```text
PdfToolbox/
├── Models/             # Domain and UI models (DocumentInfo, PageInfo)
├── ViewModels/         # MVVM ViewModels and state orchestration
├── Views/              # Avalonia XAML views and minimal code-behind
├── Services/           # PDF, storage, and app service abstractions/implementations
├── Commands/           # Custom command helpers when toolkit command types are not enough
├── Themes/             # Design tokens, styles, and theme resources
├── Assets/             # Static assets/icons
├── Tests/              # Unit/integration tests
└── Docs/               # Architecture notes and workflow documentation
```

## Tech Stack
- C# (.NET)
- Avalonia UI
- CommunityToolkit.MVVM
- Material.Avalonia
- XAML
- xUnit (testing)

## Naming Conventions
- Use `PascalCase` for files, classes, properties, and methods.
- Use `camelCase` for local variables and parameters.
- Use `_camelCase` for private fields.
- Favor clear named methods over overloaded ambiguous names.
- Use named resources for styles/brushes/tokens (`SelectionBorderBrush`, `FontSizeBodyTiny`).

## C# and MVVM Usage
- Use C# for all app logic; enable nullable reference types.
- Prefer interfaces for service contracts (`IPdfService`, `IStorageService`).
- Use `ObservableObject` and `[ObservableProperty]` for bindable state.
- Use `RelayCommand`/`AsyncRelayCommand` from CommunityToolkit.MVVM for command handling.
- Use explicit return types for public methods.
- Use `Task`-based async APIs; avoid blocking calls on UI thread.
- Avoid broad `try/catch`; catch where context-specific handling or user messaging is needed.

## Avalonia-Specific Guidelines
- Keep code-behind minimal and interaction-focused (pointer/drag events only when needed).
- Prefer bindings, styles, and resources over imperative UI updates.
- Use compiled bindings where possible (`x:DataType`).
- Keep app-wide colors/spacing/typography in `Themes/DesignTokens.axaml`.
- Keep control styles in dedicated style dictionaries (`Themes/ButtonStyles.axaml`, etc.).

## State Management
- Keep screen state in ViewModels (`IsHomeVisible`, `IsWorkspaceVisible`, `HasRecentFiles`).
- Use `ObservableCollection<T>` for lists bound to UI.
- Keep command CanExecute state synchronized with ViewModel state transitions.
- Persist user-level local app state through dedicated services (for example recent files/settings).

## Syntax and Formatting
- Use expression-bodied members when it improves readability.
- Keep methods focused and small.
- Use guard clauses to reduce nesting.
- Avoid unnecessary comments; add concise comments only for complex logic.
- Keep XAML readable with consistent indentation and grouped sections.

## UI and Styling
- Use Material.Avalonia components where appropriate.
- Use project token resources for color/spacing/typography consistency.
- Design for both desktop and small-window layouts.
- Clearly define and style hover, focus, selected, active, disabled, empty, and loading states.
- Keep quick actions and workflow actions visually distinguishable.

## Error Handling
- Provide user-friendly status updates (`StatusMessage`) for operation outcomes.
- Log exceptions with enough context for debugging.
- Handle file IO and parsing failures gracefully.
- Validate file type/path before attempting PDF operations.

## Testing
- Write unit tests for services and ViewModel state transitions.
- Add regression tests for command CanExecute and selection logic.
- Validate key user flows: open, save, drag-drop, rotate, delete, recent files.
- Verify behavior across Linux/Windows/macOS where applicable.

## Security
- Validate and sanitize file inputs/paths.
- Avoid unsafe path assumptions and external file trust.
- Do not store secrets in source control.
- Follow least-privilege principles for file and OS interactions.

## Git Usage
Commit Message Prefixes:
- `fix:` for bug fixes
- `feat:` for new features
- `perf:` for performance improvements
- `docs:` for documentation changes
- `style:` for formatting changes
- `refactor:` for refactoring
- `test:` for tests
- `chore:` for maintenance tasks

Rules:
- Use lowercase commit summaries.
- Keep summary concise and scoped.
- Add body text for non-obvious changes.
- Reference issue/task IDs when available.
- Commit at phase boundaries when requested.

## Documentation
- Maintain clear README setup and run instructions.
- Document architecture boundaries (View/ViewModel/Service responsibilities).
- Document UX flows and phase deliverables.
- Keep design token and style documentation aligned with implementation.
- Avoid noisy comments; document intent in markdown docs instead.

## Development Workflow
- Implement features phase-by-phase with explicit verification milestones.
- Build after each milestone (`dotnet build`, optionally `--no-incremental`).
- Manually verify critical workflows before commit.
- Use PR/code-review checklists for regressions and UX consistency.
- Keep changelog/release notes for user-facing behavior changes.
