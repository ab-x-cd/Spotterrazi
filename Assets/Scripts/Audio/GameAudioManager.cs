using FlashAndFriends.Camera;
using FlashAndFriends.Photo;
using FlashAndFriends.Quests;
using UnityEngine;
using UnityEngine.Audio;

namespace FlashAndFriends.Audio
{
    /// <summary>
    /// Central audio manager.
    /// Plays the shutter sound on photo, a success jingle on quest completion,
    /// and loops ambient festival audio.
    /// Relies on an AudioMixer for channel separation (Master > SFX / Music / Ambiance).
    /// </summary>
    public class GameAudioManager : MonoBehaviour
    {
        [Header("Audio Mixer")]
        [SerializeField] private AudioMixer audioMixer;

        [Header("SFX")]
        [Tooltip("Camera shutter click sound.")]
        [SerializeField] private AudioClip shutterClip;
        [Tooltip("Played when a quest is completed.")]
        [SerializeField] private AudioClip questCompleteClip;
        [Tooltip("Short positive jingle on a well-scored photo.")]
        [SerializeField] private AudioClip goodVibesClip;

        [Header("Ambiance")]
        [Tooltip("Festival ambient loop (crowd, music, etc.).")]
        [SerializeField] private AudioClip ambianceClip;

        [Header("Volume")]
        [Range(0f, 1f)] [SerializeField] private float sfxVolume    = 1f;
        [Range(0f, 1f)] [SerializeField] private float musicVolume   = 0.6f;
        [Range(0f, 1f)] [SerializeField] private float ambianceVolume= 0.4f;

        [Tooltip("Minimum centering score [0-1] to play the goodVibesClip on a photo.")]
        [SerializeField] private float minScoreForGoodVibes = 0.5f;

        // ── Private sources ────────────────────────────────────────────────────

        private AudioSource _sfxSource;
        private AudioSource _ambianceSource;

        // ── Unity messages ─────────────────────────────────────────────────────

        private void Awake()
        {
            _sfxSource      = CreateSource("SFX_Source",      false, sfxVolume);
            _ambianceSource = CreateSource("Ambiance_Source", true,  ambianceVolume);

            if (ambianceClip != null)
            {
                _ambianceSource.clip = ambianceClip;
                _ambianceSource.Play();
            }
        }

        private void OnEnable()
        {
            PhotoCamera.OnPhotoTaken      += HandlePhotoTaken;
            QuestManager.OnQuestCompleted += HandleQuestCompleted;
        }

        private void OnDisable()
        {
            PhotoCamera.OnPhotoTaken      -= HandlePhotoTaken;
            QuestManager.OnQuestCompleted -= HandleQuestCompleted;
        }

        // ── Event handlers ─────────────────────────────────────────────────────

        private void HandlePhotoTaken(PhotoShotData shot)
        {
            PlaySFX(shutterClip);

            if (shot.HitTarget && shot.CenteringScore >= minScoreForGoodVibes)
                PlaySFX(goodVibesClip);
        }

        private void HandleQuestCompleted(QuestEvaluationResult _)
        {
            PlaySFX(questCompleteClip);
        }

        // ── Public API ─────────────────────────────────────────────────────────

        /// <summary>Plays a one-shot SFX clip.</summary>
        public void PlaySFX(AudioClip clip)
        {
            if (clip == null || _sfxSource == null) return;
            _sfxSource.PlayOneShot(clip, sfxVolume);
        }

        /// <summary>Sets the AudioMixer exposed parameter (dB) by name.</summary>
        public void SetMixerVolume(string parameterName, float normalised01)
        {
            if (audioMixer == null) return;
            float db = normalised01 > 0.001f
                ? Mathf.Log10(normalised01) * 20f
                : -80f;
            audioMixer.SetFloat(parameterName, db);
        }

        // ── Helpers ────────────────────────────────────────────────────────────

        private AudioSource CreateSource(string goName, bool loop, float volume)
        {
            GameObject go = new(goName);
            go.transform.SetParent(transform, false);
            AudioSource src = go.AddComponent<AudioSource>();
            src.loop                  = loop;
            src.volume                = volume;
            src.playOnAwake           = false;
            src.spatialBlend          = 0f; // 2D (UI / ambient)
            return src;
        }
    }
}
