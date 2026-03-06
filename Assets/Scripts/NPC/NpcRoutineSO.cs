using UnityEngine;

namespace FlashAndFriends.NPC
{
    /// <summary>
    /// Data asset that defines an NPC's daily routine as an ordered list of POIs.
    /// Create instances via Assets > Create > FlashAndFriends > NPC Routine.
    /// </summary>
    [CreateAssetMenu(fileName = "Routine_New", menuName = "FlashAndFriends/NPC Routine")]
    public class NpcRoutineSO : ScriptableObject
    {
        [Tooltip("Ordered list of Points of Interest this NPC visits in a loop.")]
        [SerializeField] private PointOfInterest[] waypoints = System.Array.Empty<PointOfInterest>();

        [Tooltip("NPC reaction type when spotted by the player's camera.")]
        [SerializeField] private NpcReactionType reactionType = NpcReactionType.Pose;

        [Tooltip("Distance (metres) within which the NPC notices the player's camera.")]
        [SerializeField] private float awarenessRadius = 6f;

        [Tooltip("How long the NPC stays in its reaction state before resuming its routine.")]
        [SerializeField] private float reactionDuration = 4f;

        public PointOfInterest[] Waypoints => waypoints;
        public NpcReactionType ReactionType => reactionType;
        public float AwarenessRadius => awarenessRadius;
        public float ReactionDuration => reactionDuration;
    }

    public enum NpcReactionType
    {
        /// <summary>Stops and strikes a pose when the camera is aimed at them.</summary>
        Pose,
        /// <summary>Turns away or tries to hide their face.</summary>
        Shy,
        /// <summary>Walks quickly away from the player.</summary>
        Flee,
        /// <summary>Continues routine without reacting.</summary>
        Ignore
    }
}
