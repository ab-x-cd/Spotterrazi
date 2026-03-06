using UnityEngine;

namespace FlashAndFriends.World
{
    /// <summary>
    /// Adds a MeshCollider to every child GameObject that has a MeshFilter but no Collider.
    /// Attach this to the root Akihabara GameObject.
    /// Right-click the component in the Inspector and choose "Add Mesh Colliders" to run it once in Edit Mode.
    /// The component disables itself at runtime after setup so it has no per-frame cost.
    /// </summary>
    [DisallowMultipleComponent]
    public class CityColliderSetup : MonoBehaviour
    {
        [Tooltip("If true, the colliders will be marked as convex (cheaper but less precise). " +
                 "Leave false for buildings so the player cannot clip through walls.")]
        [SerializeField] private bool useConvex = false;

        // ── Context menu (Edit Mode) ────────────────────────────────────────────

        /// <summary>Run this once from the Inspector context menu to bake all colliders.</summary>
        [ContextMenu("Add Mesh Colliders")]
        public void AddMeshColliders()
        {
            int added = 0;

            MeshFilter[] filters = GetComponentsInChildren<MeshFilter>(includeInactive: true);

            foreach (MeshFilter mf in filters)
            {
                if (mf.sharedMesh == null)                   continue;
                if (mf.GetComponent<Collider>() != null)     continue;  // already has one

                MeshCollider mc = mf.gameObject.AddComponent<MeshCollider>();
                mc.sharedMesh  = mf.sharedMesh;
                mc.convex      = useConvex;
                added++;
            }

            Debug.Log($"[CityColliderSetup] Added {added} MeshCollider(s) under '{name}'.");

#if UNITY_EDITOR
            UnityEditor.EditorUtility.SetDirty(gameObject);
            UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(gameObject.scene);
#endif
        }

        // ── Runtime guard ──────────────────────────────────────────────────────

        private void Awake()
        {
            // Fast path: check only the first child with a MeshFilter.
            // If it already has a collider, assume the bake was done in Edit Mode.
            MeshFilter first = GetComponentInChildren<MeshFilter>(includeInactive: true);
            if (first != null && first.GetComponent<Collider>() != null)
            {
                enabled = false;
                return;
            }

            // Slow path: colliders were never baked — add them now.
            Debug.LogWarning("[CityColliderSetup] Colliders not pre-baked — adding at runtime. " +
                             "Use the 'Add Mesh Colliders' context menu in Edit Mode for better performance.");
            AddMeshColliders();
            enabled = false;
        }
    }
}
