# MeshCollider Control Window (Editor Tool)

**Script file:** `MeshColliderToggleWindow.cs`

This Unity Editor window provides a quick way to **temporarily disable** (and later restore) all `MeshCollider` components in the current context, and also includes a **dangerous** button to delete all `MeshCollider`s.

## Open the window
In Unity, go to:

`Tools > Color Picker > MeshCollider Control`

This opens the editor window titled **MeshCollider Control**.

## Features
### 1) Disable / restore MeshColliders (safe-ish)
- Toggle **Disable all MeshColliders** to set every `MeshCollider.enabled = false`.
- The tool records each collider’s previous `enabled` state, so when you toggle back off it restores each collider to its original value.

Notes:
- It searches using `FindObjectsOfType<MeshCollider>(true)`, so it includes **inactive** GameObjects as well.
- It marks modified components as dirty (`EditorUtility.SetDirty`) so changes will persist if you save.

### 2) Delete all MeshColliders (danger zone)
- Click **Delete ALL MeshColliders in Scene** to remove every `MeshCollider` it finds (also including inactive objects).
- A confirmation dialog appears before deletion.

Important:
- This removes `MeshCollider` components from scene objects and prefab instances in the open scene.
- The implementation uses `Undo.DestroyObjectImmediate`, so you *may* be able to undo in some cases (Ctrl+Z), but **do not rely on it**—treat this as destructive.

## Common use cases
- Temporarily disabling mesh colliders to improve scene interaction/selection performance.
- Quickly stripping mesh colliders when they interfere with editor workflows (e.g., raycast-based tools).

## Limitations / gotchas
- The “restore” state is stored in a **static dictionary** while the editor domain is alive. If Unity recompiles scripts, reloads the domain, or the editor restarts, the saved original states are lost.
- Colliders created/added *after* disabling won’t have an “original state” entry and therefore won’t be restored.
- If a collider gets destroyed while disabled, it’s skipped during restore.

## Safety checklist
- Prefer **Disable/Restore** over **Delete**.
- If using Delete: commit/checkpoint in version control first, or duplicate the scene.
- After changes, save the scene/prefabs as needed.
