using UnityEngine;

namespace FlashAndFriends.Photo
{
    /// <summary>
    /// Data produced by a single photo shot. Passed to the QuestManager and ScoreManager.
    /// </summary>
    public class PhotoShotData
    {
        /// <summary>Whether the shot hit any target on the NPC layer.</summary>
        public bool HitTarget { get; set; }

        /// <summary>The GameObject that was hit (null if none).</summary>
        public GameObject Target { get; set; }

        /// <summary>Tag of the hit target (empty string if none).</summary>
        public string TargetTag { get; set; }

        /// <summary>Distance in metres between the camera and the target.</summary>
        public float Distance { get; set; }

        /// <summary>
        /// How centred the target is in the frame [0 = edge, 1 = perfectly centred].
        /// Computed from the angle between the camera forward and the direction to target.
        /// </summary>
        public float CenteringScore { get; set; }

        /// <summary>True if nothing blocked the line of sight between camera and target.</summary>
        public bool HasLineOfSight { get; set; }

        /// <summary>World position of the hit point.</summary>
        public Vector3 HitPoint { get; set; }
    }
}
