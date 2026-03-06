using UnityEngine;

namespace FlashAndFriends.UI
{
    /// <summary>
    /// Central coordinator for all overlay panels.
    /// Locks / unlocks the cursor and disables player look when any panel is open.
    /// </summary>
    public class UIManager : MonoBehaviour
    {
        public static UIManager Instance { get; private set; }

        private int _openPanelCount;

        /// <summary>True when at least one UI panel is open.</summary>
        public bool AnyPanelOpen => _openPanelCount > 0;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        /// <summary>Call when a panel opens.</summary>
        public void RegisterOpen()
        {
            _openPanelCount++;
            ApplyCursorState();
        }

        /// <summary>Call when a panel closes.</summary>
        public void RegisterClose()
        {
            _openPanelCount = Mathf.Max(0, _openPanelCount - 1);
            ApplyCursorState();
        }

        private void ApplyCursorState()
        {
            if (AnyPanelOpen)
            {
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible   = true;
            }
            else
            {
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible   = false;
            }
        }
    }
}
