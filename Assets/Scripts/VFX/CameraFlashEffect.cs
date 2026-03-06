using System.Collections;
using FlashAndFriends.Camera;
using UnityEngine;
using UnityEngine.UI;

namespace FlashAndFriends.VFX
{
    /// <summary>
    /// Displays a brief white flash overlay on the screen when a photo is taken.
    /// Attach to any persistent GameObject. Requires a full-screen UI Image assigned.
    /// </summary>
    public class CameraFlashEffect : MonoBehaviour
    {
        [Header("Flash")]
        [Tooltip("Full-screen UI Image used as the flash overlay (alpha driven by this script).")]
        [SerializeField] private Image flashOverlay;
        [SerializeField] private float flashInDuration  = 0.04f;
        [SerializeField] private float flashOutDuration = 0.25f;

        private Coroutine _flashCoroutine;

        private void Awake()
        {
            if (flashOverlay != null)
                SetAlpha(0f);
        }

        private void OnEnable()  => PhotoCamera.OnPhotoTaken += _ => TriggerFlash();
        private void OnDisable() => PhotoCamera.OnPhotoTaken -= _ => TriggerFlash();

        /// <summary>Triggers the flash animation.</summary>
        public void TriggerFlash()
        {
            if (flashOverlay == null) return;
            if (_flashCoroutine != null) StopCoroutine(_flashCoroutine);
            _flashCoroutine = StartCoroutine(FlashRoutine());
        }

        private IEnumerator FlashRoutine()
        {
            // Fade in to fully white.
            float t = 0f;
            while (t < 1f)
            {
                t += Time.deltaTime / flashInDuration;
                SetAlpha(Mathf.Clamp01(t));
                yield return null;
            }

            // Fade out.
            t = 0f;
            while (t < 1f)
            {
                t += Time.deltaTime / flashOutDuration;
                SetAlpha(Mathf.Clamp01(1f - t));
                yield return null;
            }

            SetAlpha(0f);
        }

        private void SetAlpha(float alpha)
        {
            Color c = flashOverlay.color;
            c.a = alpha;
            flashOverlay.color = c;
        }
    }
}
