using System;
using System.Collections.Generic;
using FlashAndFriends.Photo;
using UnityEngine;

namespace FlashAndFriends.Quests
{
    /// <summary>
    /// Manages all active quests. Receives PhotoShotData from PhotoCamera.OnPhotoTaken,
    /// evaluates each active quest, and broadcasts results.
    /// </summary>
    public class QuestManager : MonoBehaviour
    {
        [Header("Quest Catalogue")]
        [Tooltip("All quests available in this level. Drag PhotoQuestSO assets here.")]
        [SerializeField] private List<PhotoQuestSO> availableQuests = new();

        /// <summary>Fired when a quest is successfully completed. Passes the result.</summary>
        public static event Action<QuestEvaluationResult> OnQuestCompleted;

        /// <summary>Fired when a photo is taken but no quest condition is met. Passes the failure reason.</summary>
        public static event Action<string> OnQuestFailed;

        /// <summary>Total "Good Vibes" score accumulated this session.</summary>
        public int TotalScore { get; private set; }

        private readonly HashSet<string> _completedQuestIds = new();
        private readonly List<PhotoQuestSO> _activeQuests = new();

        private void Awake()
        {
            RefreshActiveQuests();
        }

        private void OnEnable()
        {
            Camera.PhotoCamera.OnPhotoTaken += EvaluatePhoto;
        }

        private void OnDisable()
        {
            Camera.PhotoCamera.OnPhotoTaken -= EvaluatePhoto;
        }

        // -------------------------------------------------------------------------
        // Core evaluation
        // -------------------------------------------------------------------------

        private void EvaluatePhoto(PhotoShotData shot)
        {
            if (_activeQuests.Count == 0)
            {
                OnQuestFailed?.Invoke("No active quests.");
                return;
            }

            bool anySuccess = false;

            foreach (PhotoQuestSO quest in _activeQuests)
            {
                if (quest.Evaluate(shot, out QuestEvaluationResult result))
                {
                    CompleteQuest(result);
                    anySuccess = true;
                }
                else
                {
                    Debug.Log($"[QuestManager] '{quest.QuestTitle}' — {result.Reason}");
                }
            }

            if (!anySuccess)
                OnQuestFailed?.Invoke("Photo did not meet any quest conditions.");
        }

        private void CompleteQuest(QuestEvaluationResult result)
        {
            _completedQuestIds.Add(result.QuestId);
            TotalScore += result.Reward;

            RefreshActiveQuests();

            Debug.Log($"[QuestManager] Quest '{result.QuestId}' completed! " +
                      $"+{result.Reward} Good Vibes. Total: {TotalScore}");

            OnQuestCompleted?.Invoke(result);
        }

        // -------------------------------------------------------------------------
        // Quest state management
        // -------------------------------------------------------------------------

        /// <summary>Rebuilds the active quest list by excluding already completed quests.</summary>
        private void RefreshActiveQuests()
        {
            _activeQuests.Clear();

            foreach (PhotoQuestSO quest in availableQuests)
            {
                if (quest == null) continue;
                if (!_completedQuestIds.Contains(quest.QuestId))
                    _activeQuests.Add(quest);
            }
        }

        /// <summary>Returns true if the given quest ID has been completed.</summary>
        public bool IsCompleted(string questId) => _completedQuestIds.Contains(questId);

        /// <summary>Returns a read-only view of currently active quests.</summary>
        public IReadOnlyList<PhotoQuestSO> GetActiveQuests() => _activeQuests;

        /// <summary>Adds a quest at runtime (e.g. unlocked by a story event).</summary>
        public void UnlockQuest(PhotoQuestSO quest)
        {
            if (quest == null || availableQuests.Contains(quest)) return;
            availableQuests.Add(quest);
            RefreshActiveQuests();
            Debug.Log($"[QuestManager] Quest unlocked: {quest.QuestTitle}");
        }
    }
}
