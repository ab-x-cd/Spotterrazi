using FlashAndFriends.Camera;
using FlashAndFriends.Photo;
using FlashAndFriends.Quests;
using UnityEngine;

namespace FlashAndFriends.VFX
{
    /// <summary>
    /// Spawns "Good Vibes" particle bursts when a scored photo is taken or a quest is completed.
    /// Attach to any persistent GameObject.
    /// The particle system should be configured as a one-shot burst (Stop Action = Destroy or Disable).
    /// </summary>
    public class GoodVibesEffect : MonoBehaviour
    {
        [Header("Particles")]
        [Tooltip("Prefab containing a ParticleSystem configured as a one-shot burst.")]
        [SerializeField] private ParticleSystem goodVibesPrefab;

        [Tooltip("World-space offset from the camera when spawning the effect.")]
        [SerializeField] private Vector3 spawnOffset = new(0f, 0f, 1.5f);

        [Header("Thresholds")]
        [Tooltip("Minimum centering score [0-1] to trigger a particle burst on a photo.")]
        [SerializeField] private float minScoreForBurst = 0.4f;

        private Transform _cameraTransform;

        private void Awake()
        {
            // Resolve the player camera at startup.
            UnityEngine.Camera cam = UnityEngine.Camera.main;
            if (cam != null)
                _cameraTransform = cam.transform;
        }

        private void OnEnable()
        {
            PhotoCamera.OnPhotoTaken       += HandlePhotoTaken;
            QuestManager.OnQuestCompleted  += HandleQuestCompleted;
        }

        private void OnDisable()
        {
            PhotoCamera.OnPhotoTaken       -= HandlePhotoTaken;
            QuestManager.OnQuestCompleted  -= HandleQuestCompleted;
        }

        // ── Event handlers ─────────────────────────────────────────────────────

        private void HandlePhotoTaken(PhotoShotData shot)
        {
            if (!shot.HitTarget) return;
            if (shot.CenteringScore < minScoreForBurst) return;
            SpawnBurst();
        }

        private void HandleQuestCompleted(QuestEvaluationResult _)
        {
            // Always burst on quest completion.
            SpawnBurst();
            SpawnBurst(); // Double burst for quests.
        }

        // ── Spawn ──────────────────────────────────────────────────────────────

        private void SpawnBurst()
        {
            if (goodVibesPrefab == null || _cameraTransform == null) return;

            Vector3 worldPos = _cameraTransform.TransformPoint(spawnOffset);
            ParticleSystem ps = Instantiate(goodVibesPrefab, worldPos, _cameraTransform.rotation);
            ps.Play();

            // Auto-destroy after the system finishes.
            float lifetime = ps.main.duration + ps.main.startLifetime.constantMax;
            Destroy(ps.gameObject, lifetime + 0.5f);
        }
    }
}
