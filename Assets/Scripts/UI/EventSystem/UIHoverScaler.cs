using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;

namespace FlashAndFriends.UI.EventSystem
{
    /// <summary>
    /// Scales the GameObject slightly up on pointer enter and back on pointer exit.
    /// Drop onto any UI element for a soft hover feel.
    /// </summary>
    public class UIHoverScaler : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        private const float TargetScale = 1.05f;
        private const float AnimDuration = 0.12f;

        private Vector3 _originalScale;
        private Coroutine _currentAnim;

        private void Awake()
        {
            _originalScale = transform.localScale;
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            AnimateTo(_originalScale * TargetScale);
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            AnimateTo(_originalScale);
        }

        private void AnimateTo(Vector3 target)
        {
            if (_currentAnim != null)
                StopCoroutine(_currentAnim);
            _currentAnim = StartCoroutine(ScaleTo(target));
        }

        private IEnumerator ScaleTo(Vector3 target)
        {
            Vector3 start = transform.localScale;
            float elapsed = 0f;

            while (elapsed < AnimDuration)
            {
                elapsed += Time.unscaledDeltaTime;
                transform.localScale = Vector3.Lerp(start, target, elapsed / AnimDuration);
                yield return null;
            }

            transform.localScale = target;
            _currentAnim = null;
        }
    }
}
