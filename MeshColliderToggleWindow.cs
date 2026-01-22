using UnityEditor;
using UnityEngine;
using System.Collections.Generic;

public class MeshColliderControlWindow : EditorWindow
{
    static bool disableMeshColliders = false;

    // Store original enabled states for restore
    static Dictionary<MeshCollider, bool> originalStates =
        new Dictionary<MeshCollider, bool>();

    [MenuItem("Tools/Color Picker/MeshCollider Control")]
    static void Open()
    {
        GetWindow<MeshColliderControlWindow>("MeshCollider Control");
    }

    void OnGUI()
    {
        EditorGUILayout.LabelField(
            "MeshCollider Management",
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

    // ---------------- LOGIC ----------------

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

        Debug.Log($"Disabled {colliders.Length} MeshColliders");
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
        Debug.Log("Restored MeshCollider states");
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

        Debug.Log($"Deleted {count} MeshColliders");
    }
}
