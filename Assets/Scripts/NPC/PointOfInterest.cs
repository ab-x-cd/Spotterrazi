using UnityEngine;

namespace FlashAndFriends.NPC
{
    /// <summary>
    /// Marks a location in the world as a Point of Interest (POI) for NPC routines.
    /// NPCs navigate to POIs and wait there for a configurable duration.
    /// </summary>
    public class PointOfInterest : MonoBehaviour
    {
        [Header("POI Settings")]
        [Tooltip("Human-readable name for this POI (used in debug and routines).")]
        [SerializeField] private string poiName = "POI";

        [Tooltip("Minimum wait time in seconds once the NPC arrives.")]
        [SerializeField] private float minWaitTime = 3f;

        [Tooltip("Maximum wait time in seconds once the NPC arrives.")]
        [SerializeField] private float maxWaitTime = 8f;

        public string PoiName => poiName;

        /// <summary>Returns a randomised wait duration between the configured min/max.</summary>
        public float GetRandomWaitTime() => Random.Range(minWaitTime, maxWaitTime);

        private void OnDrawGizmos()
        {
            Gizmos.color = new Color(0f, 1f, 0.5f, 0.6f);
            Gizmos.DrawSphere(transform.position, 0.3f);
            Gizmos.DrawLine(transform.position, transform.position + Vector3.up * 1.5f);
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, 0.5f);

#if UNITY_EDITOR
            UnityEditor.Handles.Label(transform.position + Vector3.up * 1.8f, poiName);
#endif
        }
    }
}
