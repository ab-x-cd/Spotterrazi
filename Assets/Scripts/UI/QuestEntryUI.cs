using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace FlashAndFriends.UI
{
    /// <summary>
    /// A single quest card in the journal. Shows an icon, title, and description.
    /// Completed quests are visually dimmed with a strikethrough title.
    /// </summary>
    public class QuestEntryUI : MonoBehaviour
    {
        private const string PendingIcon   = "📷";
        private const string CompletedIcon = "✅";

        [SerializeField] private TextMeshProUGUI iconLabel;
        [SerializeField] private TextMeshProUGUI titleLabel;
        [SerializeField] private TextMeshProUGUI descriptionLabel;
        [SerializeField] private Image           accentBar;

        // Cotton candy pink for active, mint for completed.
        private static readonly Color ActiveAccent    = new Color(0.99f, 0.60f, 0.80f);
        private static readonly Color CompletedAccent = new Color(0.70f, 0.99f, 0.80f);

        /// <summary>
        /// Populates the card with quest data.
        /// </summary>
        public void Populate(string title, string description, bool completed)
        {
            if (iconLabel != null)
                iconLabel.text = completed ? CompletedIcon : PendingIcon;

            if (titleLabel != null)
                titleLabel.text = completed ? $"<s>{title}</s>" : $"<b>{title}</b>";

            if (descriptionLabel != null)
            {
                descriptionLabel.text  = description;
                descriptionLabel.alpha = completed ? 0.5f : 1f;
            }

            if (accentBar != null)
                accentBar.color = completed ? CompletedAccent : ActiveAccent;
        }
    }
}
