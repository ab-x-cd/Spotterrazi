using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

namespace FlashAndFriends.UI
{
    /// <summary>
    /// Controls the main menu scene: Play button loads the game, Quit exits the application.
    /// Handles animated entry of the title card and buttons.
    /// </summary>
    public class MainMenuUI : MonoBehaviour
    {
        [Header("Panels")]
        [SerializeField] private CanvasGroup titleGroup;
        [SerializeField] private CanvasGroup buttonsGroup;

        [Header("Buttons")]
        [SerializeField] private Button playButton;
        [SerializeField] private Button quitButton;

        [Header("Settings")]
        [SerializeField] private string gameSceneName = "SampleScene";
        [SerializeField] private float fadeInDuration = 0.6f;
        [SerializeField] private float buttonsDelay = 0.4f;

        private const float HoverScaleFactor = 1.05f;
        private const float AnimDuration = 0.15f;

        private void Start()
        {
            titleGroup.alpha = 0f;
            buttonsGroup.alpha = 0f;

            playButton.onClick.AddListener(OnPlayClicked);
            quitButton.onClick.AddListener(OnQuitClicked);

            AddHoverScaleEffect(playButton);
            AddHoverScaleEffect(quitButton);

            StartCoroutine(AnimateEntry());
        }

        private IEnumerator AnimateEntry()
        {
            yield return FadeGroup(titleGroup, 0f, 1f, fadeInDuration);
            titleGroup.interactable = true;
            titleGroup.blocksRaycasts = true;

            yield return new WaitForSeconds(buttonsDelay);

            yield return FadeGroup(buttonsGroup, 0f, 1f, fadeInDuration);
            buttonsGroup.interactable = true;
            buttonsGroup.blocksRaycasts = true;
        }

        private IEnumerator FadeGroup(CanvasGroup group, float from, float to, float duration)
        {
            float elapsed = 0f;
            group.alpha = from;
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                group.alpha = Mathf.Lerp(from, to, elapsed / duration);
                yield return null;
            }
            group.alpha = to;
        }

        private void OnPlayClicked()
        {
            StartCoroutine(FadeOutAndLoad());
        }

        private IEnumerator FadeOutAndLoad()
        {
            yield return FadeGroup(buttonsGroup, 1f, 0f, fadeInDuration * 0.5f);
            yield return FadeGroup(titleGroup, 1f, 0f, fadeInDuration);
            SceneManager.LoadScene(gameSceneName);
        }

        private void OnQuitClicked()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        private void OnDestroy()
        {
            playButton.onClick.RemoveAllListeners();
            quitButton.onClick.RemoveAllListeners();
        }

        /// <summary>Adds a simple scale-up-on-hover effect to a button.</summary>
        private void AddHoverScaleEffect(Button button)
        {
            var trigger = button.gameObject.GetComponent<FlashAndFriends.UI.EventSystem.UIHoverScaler>();
            if (trigger == null)
                button.gameObject.AddComponent<FlashAndFriends.UI.EventSystem.UIHoverScaler>();
        }
    }
}
