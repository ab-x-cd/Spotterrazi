using System.Collections;
using FlashAndFriends.Camera;
using FlashAndFriends.Photo;
using FlashAndFriends.Quests;
using TMPro;
using UnityEngine;

namespace FlashAndFriends.UI
{
    /// <summary>
    /// Drives all persistent HUD elements:
    /// - Good Vibes score counter (top-left)
    /// - Photo quality feedback panel (centre, auto-hides after a delay)
    /// - Camera-mode indicator (crosshair + slight vignette hint are handled by PhotoCamera)
    ///
    /// Requires a QuestManager and PhotoCamera in the scene.
    /// </summary>
    public class HUDController : MonoBehaviour
    {
        // -------------------------------------------------------------------------
        // Serialised fields
        // -------------------------------------------------------------------------

        [Header("Score")]
        [SerializeField] private TextMeshProUGUI scoreLabel;
        [Tooltip("Format string for the score. Use {0} for the score value.")]
        [SerializeField] private string scoreFormat = "✦ {0} Good Vibes";

        [Header("Photo Feedback")]
        [SerializeField] private GameObject feedbackPanel;
        [SerializeField] private TextMeshProUGUI feedbackQualityLabel;
        [SerializeField] private TextMeshProUGUI feedbackQuestLabel;
        [SerializeField] private float feedbackDisplayDuration = 2.5f;

        [Header("Camera Mode")]
        [SerializeField] private GameObject cameraActiveIndicator;
        [Tooltip("Reference to the PhotoCamera in the scene.")]
        [SerializeField] private PhotoCamera photoCamera;

        // -------------------------------------------------------------------------
        // Private state
        // -------------------------------------------------------------------------

        private QuestManager _questManager;
        private Coroutine    _feedbackCoroutine;

        // -------------------------------------------------------------------------
        // Unity lifecycle
        // -------------------------------------------------------------------------

        private void Awake()
        {
            _questManager = FindAnyObjectByType<QuestManager>();
            if (_questManager == null)
                Debug.LogError("[HUDController] No QuestManager found in scene.");

            SetFeedbackVisible(false);
            UpdateScore(0);
        }

        private void OnEnable()
        {
            PhotoCamera.OnPhotoTaken   += HandlePhotoTaken;
            QuestManager.OnQuestCompleted += HandleQuestCompleted;
        }

        private void OnDisable()
        {
            PhotoCamera.OnPhotoTaken   -= HandlePhotoTaken;
            QuestManager.OnQuestCompleted -= HandleQuestCompleted;
        }

        private void Update()
        {
            if (photoCamera != null && cameraActiveIndicator != null)
                cameraActiveIndicator.SetActive(photoCamera.IsCameraActive);
        }

        // -------------------------------------------------------------------------
        // Event handlers
        // -------------------------------------------------------------------------

        private void HandlePhotoTaken(PhotoShotData shot)
        {
            float quality = ScoreEvaluator.Evaluate(shot, out string label);
            ShowFeedback(label, string.Empty);
        }

        private void HandleQuestCompleted(QuestEvaluationResult result)
        {
            if (_questManager != null)
                UpdateScore(_questManager.TotalScore);

            // Show a dedicated quest completion header instead of a quality label.
            ShowFeedback("Quête accomplie !", $"+{result.Reward} ✦ Good Vibes");
        }

        // -------------------------------------------------------------------------
        // Helpers
        // -------------------------------------------------------------------------

        private void UpdateScore(int score)
        {
            if (scoreLabel != null)
                scoreLabel.text = string.Format(scoreFormat, score);
        }

        private void ShowFeedback(string qualityText, string questText)
        {
            if (feedbackQualityLabel != null) feedbackQualityLabel.text = qualityText;
            if (feedbackQuestLabel != null)   feedbackQuestLabel.text   = questText;

            SetFeedbackVisible(true);

            if (_feedbackCoroutine != null)
                StopCoroutine(_feedbackCoroutine);

            _feedbackCoroutine = StartCoroutine(HideFeedbackAfterDelay());
        }

        private IEnumerator HideFeedbackAfterDelay()
        {
            yield return new WaitForSeconds(feedbackDisplayDuration);
            SetFeedbackVisible(false);
        }

        private void SetFeedbackVisible(bool visible)
        {
            if (feedbackPanel != null)
                feedbackPanel.SetActive(visible);
        }
    }
}
