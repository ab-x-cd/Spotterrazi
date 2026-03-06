using FlashAndFriends.Photo;
using UnityEngine;

namespace FlashAndFriends.UI
{
    /// <summary>
    /// Stateless utility that computes a normalized photo quality score [0-1]
    /// and a human-readable label from a PhotoShotData, independently of quest logic.
    /// </summary>
    public static class ScoreEvaluator
    {
        // -------------------------------------------------------------------------
        // Constants
        // -------------------------------------------------------------------------

        private const float IdealDistance     = 4f;
        private const float MaxUsableDistance = 18f;
        private const float WeightCentering   = 0.5f;
        private const float WeightDistance    = 0.3f;
        private const float WeightLineOfSight = 0.2f;

        // -------------------------------------------------------------------------
        // Public API
        // -------------------------------------------------------------------------

        /// <summary>
        /// Returns a quality score in [0, 1] and a display label.
        /// Score of 0 when HitTarget is false.
        /// </summary>
        public static float Evaluate(PhotoShotData shot, out string label)
        {
            if (shot == null || !shot.HitTarget)
            {
                label = "Raté !";
                return 0f;
            }

            float centeringPart = shot.CenteringScore * WeightCentering;

            float distanceScore = ComputeDistanceScore(shot.Distance);
            float distancePart  = distanceScore * WeightDistance;

            float losPart = shot.HasLineOfSight ? WeightLineOfSight : 0f;

            float total = Mathf.Clamp01(centeringPart + distancePart + losPart);
            label = GetLabel(total);
            return total;
        }

        // -------------------------------------------------------------------------
        // Private helpers
        // -------------------------------------------------------------------------

        private static float ComputeDistanceScore(float distance)
        {
            if (distance <= 0f) return 0f;
            if (distance <= IdealDistance) return 1f;
            return Mathf.Clamp01(1f - (distance - IdealDistance) / (MaxUsableDistance - IdealDistance));
        }

        private static string GetLabel(float score)
        {
            if (score >= 0.85f) return "Parfait !";
            if (score >= 0.65f) return "Super !";
            if (score >= 0.45f) return "Bien !";
            if (score >= 0.25f) return "Pas terrible...";
            return "Raté !";
        }
    }
}
