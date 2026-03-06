using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

namespace FlashAndFriends.NPC
{
    /// <summary>
    /// Instantiates NPC prefabs at random valid NavMesh positions around this transform.
    /// Assign the four NPC prefabs (Pose, Shy, Flee, Ignore) in the Inspector.
    /// The spawner distributes them evenly and respects a minimum spacing between instances.
    /// </summary>
    public class NpcSpawner : MonoBehaviour
    {
        // ── Serialised fields ────────────────────────────────────────────────

        [Header("Prefabs")]
        [Tooltip("Pool of NPC prefabs to spawn. They are picked in round-robin order.")]
        [SerializeField] private GameObject[] npcPrefabs;

        [Header("Spawn Settings")]
        [Tooltip("Total number of NPCs to instantiate on Start.")]
        [SerializeField] private int   spawnCount  = 8;
        [Tooltip("Radius around this transform in which NPCs may spawn.")]
        [SerializeField] private float spawnRadius = 30f;
        [Tooltip("Minimum distance between two spawned NPCs.")]
        [SerializeField] private float minSpacing  = 3f;

        // ── Private state ────────────────────────────────────────────────────

        private readonly List<Vector3> _usedPositions = new();

        // ── Lifecycle ────────────────────────────────────────────────────────

        private void Start()
        {
            if (npcPrefabs == null || npcPrefabs.Length == 0)
            {
                Debug.LogWarning("[NpcSpawner] No NPC prefabs assigned — nothing to spawn.");
                return;
            }

            int spawned     = 0;
            int maxAttempts = spawnCount * 20;
            int prefabIndex = 0;

            for (int attempt = 0; attempt < maxAttempts && spawned < spawnCount; attempt++)
            {
                if (!TryGetValidPosition(out Vector3 pos)) continue;

                GameObject prefab   = npcPrefabs[prefabIndex % npcPrefabs.Length];
                float      yaw      = Random.Range(0f, 360f);
                Quaternion rotation = Quaternion.Euler(0f, yaw, 0f);

                Instantiate(prefab, pos, rotation, transform);
                _usedPositions.Add(pos);
                prefabIndex++;
                spawned++;
            }

            if (spawned < spawnCount)
                Debug.LogWarning($"[NpcSpawner] Spawned {spawned}/{spawnCount} NPCs. Bake the NavMesh or increase Spawn Radius.");
        }

        // ── Helpers ──────────────────────────────────────────────────────────

        private bool TryGetValidPosition(out Vector3 result)
        {
            Vector2 rand2D    = Random.insideUnitCircle * spawnRadius;
            Vector3 candidate = transform.position + new Vector3(rand2D.x, 0f, rand2D.y);

            if (!NavMesh.SamplePosition(candidate, out NavMeshHit hit, 3f, NavMesh.AllAreas))
            {
                result = Vector3.zero;
                return false;
            }

            if (IsTooClose(hit.position))
            {
                result = Vector3.zero;
                return false;
            }

            result = hit.position;
            return true;
        }

        /// <summary>Returns true if <paramref name="pos"/> is within minSpacing of any already-used position.</summary>
        private bool IsTooClose(Vector3 pos)
        {
            foreach (Vector3 used in _usedPositions)
            {
                if (Vector3.Distance(pos, used) < minSpacing)
                    return true;
            }
            return false;
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = new Color(0f, 1f, 0.4f, 0.2f);
            Gizmos.DrawWireSphere(transform.position, spawnRadius);
        }
    }
}
