

// ####### Done By Shervin Thomas #######
// Assisted by Savio Baby



using UnityEditor;
using UnityEngine;
using System.Collections.Generic;

public class MeshColliderControlWindow : EditorWindow
{
    static bool disableMeshColliders = false;

    // Store original enabled states for restore
    static Dictionary<MeshCollider, bool> originalStates =
        new Dictionary<MeshCollider, bool>();

    // ---------- MENU ----------
    [MenuItem("Tools/Mesh Collider Controller/Open")]
    static void Open()
    {
        GetWindow<MeshColliderControlWindow>("Mesh Collider Controller");
    }

    // ---------- UI ----------
    void OnGUI()
    {
        EditorGUILayout.LabelField(
            "Mesh Collider Controller",
            EditorStyles.boldLabel
        );

        EditorGUILayout.Space();

        // ---------- DISABLE / ENABLE ----------
        bool newDisableValue = EditorGUILayout.Toggle(
            "Disable all MeshColliders",
            disableMeshColliders
        );

        if (newDisableValue != disableMeshColliders)
        {
            disableMeshColliders = newDisableValue;

            if (disableMeshColliders)
                DisableAllMeshColliders();
            else
                RestoreMeshColliders();
        }

        EditorGUILayout.Space();
        EditorGUILayout.Space();

        // ---------- ADD ----------
        EditorGUILayout.LabelField(
            "Add MeshColliders",
            EditorStyles.boldLabel
        );

        EditorGUILayout.HelpBox(
            "Adds a MeshCollider to every GameObject in the scene\n" +
            "that has a MeshRenderer + MeshFilter and no MeshCollider.",
            MessageType.Info
        );

        if (GUILayout.Button("Add MeshColliders to Scene"))
        {
            AddMeshCollidersToScene();
        }

        EditorGUILayout.Space();
        EditorGUILayout.Space();

        // ---------- DELETE ----------
        EditorGUILayout.LabelField(
            "Danger Zone",
            EditorStyles.boldLabel
        );

        EditorGUILayout.HelpBox(
            "Deleting MeshColliders is permanent.\n" +
            "This cannot be undone unless you revert the scene or prefab.",
            MessageType.Warning
        );

        GUI.backgroundColor = Color.red;
        if (GUILayout.Button("Delete ALL MeshColliders in Scene"))
        {
            ConfirmAndDeleteMeshColliders();
        }
        GUI.backgroundColor = Color.white;
    }

    // ---------- LOGIC ----------

    static void DisableAllMeshColliders()
    {
        originalStates.Clear();

        MeshCollider[] colliders =
            Object.FindObjectsOfType<MeshCollider>(true);

        foreach (MeshCollider mc in colliders)
        {
            originalStates[mc] = mc.enabled;
            mc.enabled = false;
            EditorUtility.SetDirty(mc);
        }

        Debug.Log($"[MeshColliderController] Disabled {colliders.Length} MeshColliders");
    }

    static void RestoreMeshColliders()
    {
        foreach (var kvp in originalStates)
        {
            if (kvp.Key != null)
            {
                kvp.Key.enabled = kvp.Value;
                EditorUtility.SetDirty(kvp.Key);
            }
        }

        originalStates.Clear();
        Debug.Log("[MeshColliderController] Restored MeshCollider states");
    }

    static void AddMeshCollidersToScene()
    {
        MeshRenderer[] renderers =
            Object.FindObjectsOfType<MeshRenderer>(true);

        int addedCount = 0;

        foreach (MeshRenderer mr in renderers)
        {
            GameObject go = mr.gameObject;

            // Skip if already has MeshCollider
            if (go.GetComponent<MeshCollider>() != null)
                continue;

            MeshFilter mf = go.GetComponent<MeshFilter>();
            if (mf == null || mf.sharedMesh == null)
                continue;

            MeshCollider mc = Undo.AddComponent<MeshCollider>(go);
            mc.sharedMesh = mf.sharedMesh;
            mc.convex = false;

            EditorUtility.SetDirty(go);
            addedCount++;
        }

        Debug.Log($"[MeshColliderController] Added MeshColliders to {addedCount} objects");
    }

    static void ConfirmAndDeleteMeshColliders()
    {
        bool confirm = EditorUtility.DisplayDialog(
            "Delete ALL MeshColliders?",
            "This will permanently remove ALL MeshColliders\n" +
            "from the current scene and prefab instances.\n\n" +
            "This action CANNOT be undone.\n\n" +
            "Are you absolutely sure?",
            "Delete",
            "Cancel"
        );

        if (!confirm)
            return;

        MeshCollider[] colliders =
            Object.FindObjectsOfType<MeshCollider>(true);

        int count = colliders.Length;

        foreach (MeshCollider mc in colliders)
        {
            Undo.DestroyObjectImmediate(mc);
        }

        Debug.Log($"[MeshColliderController] Deleted {count} MeshColliders");
    }
}
