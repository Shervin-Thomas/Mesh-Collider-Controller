# Mesh Collider Controller (Editor Tool)

**Script file:** `MeshColliderToggleWindow.cs`

This Unity Editor window provides a quick way to:
- **Disable** all `MeshCollider`s (and later **restore** their previous enabled states)
- **Add** missing `MeshCollider`s to renderable objects
- **Delete** all `MeshCollider`s (destructive)

It operates on objects currently loaded in the Editor (including inactive objects).

## Open the window
In Unity, go to:

`Tools > Mesh Collider Controller > Open`

This opens the editor window titled **Mesh Collider Controller**.

## Features
### 1) Disable / restore MeshColliders (safe-ish)
- Toggle **Disable all MeshColliders** to set every `MeshCollider.enabled = false`.
- When you toggle it back, the tool restores each collider to the enabled state it had when you first disabled.

Notes:
- It searches using `FindObjectsOfType<MeshCollider>(true)`, so it includes **inactive** GameObjects.
- It calls `EditorUtility.SetDirty` so changes persist when you save.

### 2) Add MeshColliders to the scene
- Click **Add MeshColliders to Scene** to add a `MeshCollider` to each GameObject that has:
	- a `MeshRenderer`
	- a `MeshFilter` with a non-null `sharedMesh`
	- **no existing** `MeshCollider`

Notes:
- Uses `Undo.AddComponent<MeshCollider>` so the add operation is generally undoable.
- Sets `mc.sharedMesh = mf.sharedMesh` and `mc.convex = false`.
- Includes inactive objects (`FindObjectsOfType<MeshRenderer>(true)`).

### 3) Delete all MeshColliders (danger zone)
- Click **Delete ALL MeshColliders in Scene** to remove every `MeshCollider` it finds (including inactive objects).
- A confirmation dialog appears before deletion.

Important:
- This removes `MeshCollider` components from objects in your currently loaded context (scene, and prefab instances within that scene).
- The implementation uses `Undo.DestroyObjectImmediate`, but the UI warns this is not reliably undoable across all cases—treat this as destructive.

## Common use cases
- Temporarily disabling mesh colliders to improve scene navigation / selection performance.
- Adding colliders in bulk for testing physics interactions.
- Removing colliders in bulk when they interfere with editor workflows (e.g., raycast-based tools).

## Limitations / gotchas
- The “restore” state is stored in a **static dictionary** while the editor domain is alive. If Unity recompiles scripts, reloads domain, or the editor restarts, the saved original states are lost.
- Colliders added *after* disabling won’t have an “original state” entry and therefore won’t be restored.
- If a collider is destroyed while disabled, it’s skipped during restore.

## Safety checklist
- Prefer **Disable/Restore** over **Delete**.
- Before using **Delete**: checkpoint in version control or duplicate the scene.
- After changes, save the scene (and any prefab overrides) as needed.
