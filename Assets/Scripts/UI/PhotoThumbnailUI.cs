using System;
using UnityEngine;
using UnityEngine.UI;

namespace FlashAndFriends.UI
{
    /// <summary>
    /// Represents a single photo thumbnail in the Album UI.
    /// Loads a PNG from disk into a Texture2D and displays it in a RawImage.
    /// Properly releases the Texture2D when destroyed.
    /// </summary>
    public class PhotoThumbnailUI : MonoBehaviour
    {
        [SerializeField] private RawImage thumbnailImage;
        [SerializeField] private Button   selectButton;

        private Texture2D _loadedTexture;

        /// <summary>Fired when the user clicks this thumbnail. Passes the file path.</summary>
        public event Action<string> OnSelected;

        private void Awake()
        {
            if (selectButton != null)
                selectButton.onClick.AddListener(HandleClick);
        }

        private void OnDestroy()
        {
            ReleaseTexture();
        }

        // -------------------------------------------------------------------------
        // Public API
        // -------------------------------------------------------------------------

        /// <summary>
        /// Loads the PNG at the given path and displays it.
        /// </summary>
        public void Load(string filePath)
        {
            ReleaseTexture();
            FilePath = filePath;

            if (!System.IO.File.Exists(filePath))
            {
                Debug.LogWarning($"[PhotoThumbnailUI] File not found: {filePath}");
                return;
            }

            byte[] bytes = System.IO.File.ReadAllBytes(filePath);

            _loadedTexture = new Texture2D(2, 2, TextureFormat.RGBA32, false);
            if (!_loadedTexture.LoadImage(bytes))
            {
                Debug.LogWarning($"[PhotoThumbnailUI] Failed to decode: {filePath}");
                ReleaseTexture();
                return;
            }

            if (thumbnailImage != null)
                thumbnailImage.texture = _loadedTexture;
        }

        public string FilePath { get; private set; }

        // -------------------------------------------------------------------------
        // Private helpers
        // -------------------------------------------------------------------------

        private void HandleClick()
        {
            OnSelected?.Invoke(FilePath);
        }

        private void ReleaseTexture()
        {
            if (thumbnailImage != null)
                thumbnailImage.texture = null;

            if (_loadedTexture != null)
            {
                Destroy(_loadedTexture);
                _loadedTexture = null;
            }
        }
    }
}
