using System.Collections.Generic;
using FlashAndFriends.Quests;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace FlashAndFriends.UI
{
    /// <summary>
    /// Displays active quests in a cotton-candy styled journal panel.
    /// Toggle with J. Integrates with UIManager for cursor / player look lock.
    /// </summary>
    public class QuestJournalUI : MonoBehaviour
    {
        // -------------------------------------------------------------------------
        // Serialised fields
        // -------------------------------------------------------------------------

        [Header("Panels")]
        [SerializeField] private CanvasGroup journalCanvasGroup;
        [SerializeField] private GameObject  journalPanel;

        [Header("Header")]
        [SerializeField] private TextMeshProUGUI titleLabel;
        [SerializeField] private Button          closeButton;

        [Header("Quest Entry Template")]
        [Tooltip("Prefab with a QuestEntryUI component.")]
        [SerializeField] private QuestEntryUI questEntryPrefab;
        [SerializeField] private Transform    questListContainer;

        [Header("Empty State")]
        [SerializeField] private GameObject emptyStateLabel;

        // -------------------------------------------------------------------------
        // Private state
        // -------------------------------------------------------------------------

        private QuestManager                _questManager;
        private readonly List<QuestEntryUI> _entries = new();
        private bool                        _isOpen;
        private InputAction                 _toggleAction;

        // -------------------------------------------------------------------------
        // Unity lifecycle
        // -------------------------------------------------------------------------

        private void Awake()
        {
            _questManager = FindAnyObjectByType<QuestManager>();
            if (_questManager == null)
                Debug.LogError("[QuestJournalUI] No QuestManager found in scene.");

            // Build action at runtime so the binding is never lost to serialisation.
            _toggleAction = new InputAction("ToggleJournal", InputActionType.Button, "<Keyboard>/j");

            if (titleLabel != null)
                titleLabel.text = "📋 Journal";

            if (closeButton != null)
                closeButton.onClick.AddListener(() => SetPanelOpen(false));

            SetPanelOpen(false);
        }

        private void OnEnable()
        {
            _toggleAction.performed           += _ => TogglePanel();
            QuestManager.OnQuestCompleted     += _ => RefreshIfOpen();
            _toggleAction.Enable();
        }

        private void OnDisable()
        {
            _toggleAction.performed           -= _ => TogglePanel();
            QuestManager.OnQuestCompleted     -= _ => RefreshIfOpen();
            _toggleAction.Disable();
        }

        private void OnDestroy()
        {
            if (closeButton != null)
                closeButton.onClick.RemoveAllListeners();
        }

        // -------------------------------------------------------------------------
        // Panel toggle
        // -------------------------------------------------------------------------

        private void TogglePanel() => SetPanelOpen(!_isOpen);

        private void SetPanelOpen(bool open)
        {
            _isOpen = open;

            if (journalPanel != null)
                journalPanel.SetActive(open);

            if (journalCanvasGroup != null)
            {
                journalCanvasGroup.alpha          = open ? 1f : 0f;
                journalCanvasGroup.interactable   = open;
                journalCanvasGroup.blocksRaycasts = open;
            }

            if (open)
            {
                RefreshEntries();
                UIManager.Instance?.RegisterOpen();
            }
            else
            {
                UIManager.Instance?.RegisterClose();
            }
        }

        // -------------------------------------------------------------------------
        // Quest entries
        // -------------------------------------------------------------------------

        private void RefreshIfOpen()
        {
            if (_isOpen) RefreshEntries();
        }

        private void RefreshEntries()
        {
            foreach (QuestEntryUI entry in _entries)
                if (entry != null) Destroy(entry.gameObject);
            _entries.Clear();

            if (_questManager == null || questEntryPrefab == null || questListContainer == null)
                return;

            IReadOnlyList<PhotoQuestSO> active = _questManager.GetActiveQuests();
            bool hasQuests = active.Count > 0;

            if (emptyStateLabel != null)
                emptyStateLabel.SetActive(!hasQuests);

            foreach (PhotoQuestSO quest in active)
            {
                QuestEntryUI entry = Instantiate(questEntryPrefab, questListContainer);
                entry.Populate(quest.QuestTitle, quest.QuestDescription, completed: false);
                _entries.Add(entry);
            }
        }
    }
}
