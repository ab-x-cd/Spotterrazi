using UnityEngine;

namespace FlashAndFriends.Quests
{
    /// <summary>
    /// Data asset defining the conditions a photo must meet to validate a quest.
    /// Create instances via Assets > Create > FlashAndFriends > Photo Quest.
    /// </summary>
    [CreateAssetMenu(fileName = "Quest_New", menuName = "FlashAndFriends/Photo Quest")]
    public class PhotoQuestSO : ScriptableObject
    {
        [Header("Identity")]
        [Tooltip("Unique identifier used by the QuestManager to track state.")]
        [SerializeField] private string questId;

        [Tooltip("Display name shown in the quest journal UI.")]
        [SerializeField] private string questTitle;

        [TextArea(2, 5)]
        [SerializeField] private string questDescription;

        [Header("Photo Conditions")]
        [Tooltip("The tag the photographed target must have.")]
        [SerializeField] private string requiredTag;

        [Tooltip("Maximum allowed distance in metres. Set to 0 to ignore.")]
        [SerializeField] private float maxDistance;

        [Tooltip("Minimum centering score [0-1] required. 0 = any position in frame.")]
        [SerializeField] [Range(0f, 1f)] private float minCenteringScore;

        [Tooltip("Whether a clear line of sight is mandatory.")]
        [SerializeField] private bool requireLineOfSight = true;

        [Header("Reward")]
        [SerializeField] private int goodVibesReward = 100;

        // -------------------------------------------------------------------------
        // Public read-only accessors
        // -------------------------------------------------------------------------

        public string QuestId => questId;
        public string QuestTitle => questTitle;
        public string QuestDescription => questDescription;
        public string RequiredTag => requiredTag;
        public float MaxDistance => maxDistance;
        public float MinCenteringScore => minCenteringScore;
        public bool RequireLineOfSight => requireLineOfSight;
        public int GoodVibesReward => goodVibesReward;

        /// <summary>
        /// Evaluates a PhotoShotData against this quest's conditions.
        /// Returns true if all mandatory criteria are met.
        /// </summary>
        public bool Evaluate(Photo.PhotoShotData shot, out QuestEvaluationResult result)
        {
            result = new QuestEvaluationResult { QuestId = questId };

            if (!shot.HitTarget)
            {
                result.Reason = "No target in frame.";
                return false;
            }

            if (!string.IsNullOrEmpty(requiredTag) && shot.TargetTag != requiredTag)
            {
                result.Reason = $"Wrong target. Expected tag '{requiredTag}', got '{shot.TargetTag}'.";
                return false;
            }

            if (maxDistance > 0f && shot.Distance > maxDistance)
            {
                result.Reason = $"Too far. Max: {maxDistance:F1}m, actual: {shot.Distance:F1}m.";
                return false;
            }

            if (shot.CenteringScore < minCenteringScore)
            {
                result.Reason = $"Not centred enough. Min: {minCenteringScore:F2}, actual: {shot.CenteringScore:F2}.";
                return false;
            }

            if (requireLineOfSight && !shot.HasLineOfSight)
            {
                result.Reason = "Line of sight obstructed.";
                return false;
            }

            result.Success = true;
            result.Reward = goodVibesReward;
            result.Reason = "Quest completed!";
            return true;
        }
    }

    /// <summary>Holds the outcome of a single quest evaluation attempt.</summary>
    public class QuestEvaluationResult
    {
        public string QuestId { get; set; }
        public bool Success { get; set; }
        public int Reward { get; set; }
        public string Reason { get; set; }
    }
}
