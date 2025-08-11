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


