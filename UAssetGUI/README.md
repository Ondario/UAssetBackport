# UAssetGUI (Project Folder)

This folder contains the Windows Forms application for UAssetGUI.

## New: Diff Tool

- Access: `Utils -> Open Diff Tool...`
- Purpose: Load two `.uasset`/`.umap`/`.json` assets and compare them in real time.
- Reuse: Embeds two instances of the existing editor (`Form1`) to leverage the same parsing and visualization logic.
- Highlights:
  - Left-only nodes: removed on right
  - Right-only nodes: added on right
  - Present on both but different serialized value: changed
- Options:
  - Sync selection between left/right trees
  - Auto-reload when files change on disk

## Files Added

- `DiffToolForm.cs`: Logic for the diff viewer, selection sync, auto-reload, and difference computation.
- `DiffToolForm.Designer.cs`: UI layout (toolbar and split panels) for the diff tool.
- `DiffToolForm.resx`: Designer resource file.

## Implementation Notes

- Each side uses a full `Form1` instance (menu hidden) for maximum reuse of parsing, tree building, JSON/byte views, and theming.
- Differences are computed by building stable tree paths and comparing serialized pointers for nodes created via `PointingTreeNode`.
- The diff respects the current mappings/engine version by passing the main form’s parsing settings into the diff form on open.


## Collision Copier (New)

- Access: `Utils -> Open Collision Copier...`
- Purpose: Copy collision data from Season3 maps into corresponding Season2 assets/maps. v1 focuses on StaticMesh collision (UBodySetup.AggGeom & key flags) and per-actor collision components.

### UI Overview

- Top row: `txtSourceMapPath` (file picker), `txtTargetRoot` (folder picker), `btnScan`.
- Main (left→right): two embedded editors (`editorSource`, `editorTarget`), `treeCollisionItems` grouped into Static Mesh, Actor Component, BSP (disabled), Landscape (experimental/disabled), and `panelOptions` with toggles.
- Bottom: `btnSelectAll`, `btnSelectChanged`, `btnPreviewDiff`, `btnExportReport`, `btnApply`, and a `logPane`.

### Options (defaults)

- Auto-copy missing assets: ON
- Auto-copy dependencies: OFF
- Copy object flags: OFF
- Replace metadata: OFF
- Replace arrays/structs entirely: ON
- Include BSP: OFF
- Include Landscape (Experimental): OFF
- Non-destructive (write-to-copy): ON

When non-destructive: writes suffixed `_backported` files; preserves a single backup of prior `_backported` as `.bak` when overwriting.

### Reports

- Saves JSON report next to target map by default (or `txtOutputFolder` if provided).
- Includes items, actions, statuses, warnings, validation, and write operations.

Note: v1 introduces scaffolding for the pipeline and UI; deeper collision parsing and apply semantics are implemented incrementally.

### Backup policy

- Overwriting an existing `_backported` will preserve one backup as `_backported.uasset.bak`.

## Planned: Backport Tool

- Access: `Utils -> Open Backport Tool...` (planned)
- Purpose: Load a newer “source” asset (e.g., S3) and an older “target” asset (e.g., S2), visualize differences, and selectively apply chosen changes from source → target.
- Reuse: Embeds two `Form1` instances (like the Diff Tool) to reuse parsing, tree building, JSON/byte views, theming, and saving.

### High-level UX

- Split view: Left = Source (newer), Right = Target (older)
- Diff overlay: Same coloring model as Diff Tool (Added/Removed/Changed)
- Selection model:
  - Per-node checkboxes for changed/added/missing nodes
  - Bulk actions: Select All, Only Changed Properties, Only Missing Exports
  - Filter by text and by node type (Exports, Properties, Arrays/Structs, Raw exports)
- Apply toolbar:
  - Preview count of selections and a dry-run report
  - Apply Selected → updates the right/target asset in memory
  - Save/Save As… with automatic .bak backup (respects existing settings)

### Apply semantics (initial scope)

- NormalExport properties:
  - Add missing properties
  - Replace changed scalar properties
  - Arrays and Structs: support full-property replace; granular merge can be a follow-up
- RawExport (byte blobs): full replacement
- Name map: missing names are auto-added during save (existing save loop handles `NameMapOutOfRangeException`)
- Imports: add missing imports when referenced by copied properties/exports
- Object flags and metadata: preserve target unless explicitly replaced (opt-in toggle)

### Safety and compatibility

- Same parsing configuration on both sides (engine version + mappings)
- Backup before save; dry-run preview with a concise report (what will be created/replaced)
- Log panel with warnings for unresolved references or type mismatches

### Architecture notes

- Diff foundation: reuse Diff Tool’s path mapping and fingerprint approach to detect change candidates
- Path → object mapping: leverage `PointingTreeNode.Pointer` and `ExportNum` metadata for source/target correspondence
- Deep copy helpers for `PropertyData` trees (arrays/structs) and for `NormalExport` vs `RawExport`
- Import/name resolution utilities that add missing names/imports to the target on demand

### Out-of-scope for v1 (can be phased later)

- Granular merges inside arrays/structs (per-element diff/merge)
- Blueprint/Kismet graph merges beyond raw property replacement
- Bulk folder backport with auto-matching (can be a separate batch UI)

### Open questions

1. Scope of changes: Do you want v1 to only handle standard `NormalExport` properties + `RawExport` replacements, or should we include DataTable row-level merges?
2. Conflict strategy: Overwrite target on differences, or allow per-node merge strategies (e.g., for arrays/structs)? Any fields to always skip (GUIDs, timestamps, editor-only)?
3. Matching: Will source and target assets always be the same asset (same object names), or do we need heuristics for renamed exports/properties?
4. Mappings/engine: Will both seasons use the same usmap/engine version per session, or do we need dual controls? Preference is to force a single configuration for both.
5. Imports: When a copied property references a new import, should we auto-add imports to target silently, or prompt?
6. Save policy: In-place with .bak always, or default to Save As…? Any desired file naming conventions for backported outputs?
7. Batch mode: Needed now (pair of folders, auto-match by filename/object name), or later?
8. Audit trail: Do you want an exportable report (JSON/markdown) listing applied changes for each session?
9. Undo/redo: Is an in-memory single-level undo sufficient for v1, or should we rely on .bak + re-open?
10. Performance: Typical asset sizes/classes to target? Any time constraints (e.g., apply under N seconds)?

