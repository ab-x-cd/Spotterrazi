using System.IO;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace FlashAndFriends.UI
{
    /// <summary>
    /// Manages the Photo Album panel.
    /// - Press TAB in-game to open / close the album.
    /// - Scans Application.persistentDataPath/Photos for PNG files.
    /// - Instantiates a PhotoThumbnailUI prefab per photo found.
    /// - Clicking a thumbnail opens a full-screen preview; Escape closes it.
    /// - Integrates with UIManager to lock/unlock cursor and player look.
    /// </summary>
    public class PhotoAlbumUI : MonoBehaviour
    {
        private const string PhotoFolder = "Photos";

        // -------------------------------------------------------------------------
        // Serialised fields
        // -------------------------------------------------------------------------

        [Header("Album Panel")]
        [SerializeField] private CanvasGroup albumCanvasGroup;
        [SerializeField] private GameObject  albumPanel;
        [SerializeField] private TextMeshProUGUI photoCountLabel;
        [SerializeField] private Button          closeAlbumButton;

        [Header("Grid")]
        [Tooltip("Prefab with a PhotoThumbnailUI component.")]
        [SerializeField] private PhotoThumbnailUI thumbnailPrefab;
        [SerializeField] private Transform        gridContainer;

        [Header("Preview Panel")]
        [SerializeField] private CanvasGroup previewCanvasGroup;
        [SerializeField] private GameObject  previewPanel;
        [SerializeField] private RawImage    previewImage;
        [SerializeField] private Button      closePreviewButton;


        // -------------------------------------------------------------------------
        // Private state
        // -------------------------------------------------------------------------

        private bool        _isOpen;
        private Texture2D   _previewTexture;
        private InputAction _toggleAction;
        private InputAction _closeAction;

        // -------------------------------------------------------------------------
        // Unity lifecycle
        // -------------------------------------------------------------------------

        private void Awake()
        {
            // Build actions at runtime so bindings are never lost to serialisation.
            _toggleAction = new InputAction("ToggleAlbum",  InputActionType.Button, "<Keyboard>/tab");
            _closeAction  = new InputAction("ClosePreview", InputActionType.Button, "<Keyboard>/escape");

            SetAlbumOpen(false);
            SetPreviewVisible(false);

            if (closeAlbumButton != null)
                closeAlbumButton.onClick.AddListener(() => SetAlbumOpen(false));

            if (closePreviewButton != null)
                closePreviewButton.onClick.AddListener(() => SetPreviewVisible(false));
        }

        private void OnEnable()
        {
            _toggleAction.performed += _ => ToggleAlbum();
            _closeAction.performed  += _ => HandleEscape();
            _toggleAction.Enable();
            _closeAction.Enable();
        }

        private void OnDisable()
        {
            _toggleAction.performed -= _ => ToggleAlbum();
            _closeAction.performed  -= _ => HandleEscape();
            _toggleAction.Disable();
            _closeAction.Disable();
        }

        private void OnDestroy()
        {
            ReleasePreviewTexture();

            if (closeAlbumButton   != null) closeAlbumButton.onClick.RemoveAllListeners();
            if (closePreviewButton != null) closePreviewButton.onClick.RemoveAllListeners();
        }

        // -------------------------------------------------------------------------
        // Album open / close
        // -------------------------------------------------------------------------

        private void ToggleAlbum() => SetAlbumOpen(!_isOpen);

        private void SetAlbumOpen(bool open)
        {
            _isOpen = open;

            if (albumPanel != null)
                albumPanel.SetActive(open);

            if (albumCanvasGroup != null)
            {
                albumCanvasGroup.alpha          = open ? 1f : 0f;
                albumCanvasGroup.interactable   = open;
                albumCanvasGroup.blocksRaycasts = open;
            }

            if (open)
            {
                PopulateGrid();
                UIManager.Instance?.RegisterOpen();
            }
            else
            {
                SetPreviewVisible(false);
                ClearGrid();
                UIManager.Instance?.RegisterClose();
            }
        }

        private void HandleEscape()
        {
            if (previewPanel != null && previewPanel.activeSelf)
                SetPreviewVisible(false);
            else if (_isOpen)
                SetAlbumOpen(false);
        }

        // -------------------------------------------------------------------------
        // Grid population
        // -------------------------------------------------------------------------

        private void PopulateGrid()
        {
            ClearGrid();

            string folder = Path.Combine(Application.persistentDataPath, PhotoFolder);

            if (!Directory.Exists(folder))
            {
                UpdatePhotoCount(0);
                Debug.Log("[PhotoAlbumUI] No photo folder found yet.");
                return;
            }

            string[] files = Directory.GetFiles(folder, "*.png");

            // Most recent first.
            System.Array.Sort(files, (a, b) =>
                File.GetCreationTimeUtc(b).CompareTo(File.GetCreationTimeUtc(a)));

            UpdatePhotoCount(files.Length);

            foreach (string file in files)
            {
                if (thumbnailPrefab == null || gridContainer == null) break;

                PhotoThumbnailUI thumb = Instantiate(thumbnailPrefab, gridContainer);
                thumb.Load(file);
                thumb.OnSelected += ShowPreview;
            }
        }

        private void ClearGrid()
        {
            if (gridContainer == null) return;

            for (int i = gridContainer.childCount - 1; i >= 0; i--)
                Destroy(gridContainer.GetChild(i).gameObject);
        }

        private void UpdatePhotoCount(int count)
        {
            if (photoCountLabel != null)
                photoCountLabel.text = $"{count} photo{(count > 1 ? "s" : string.Empty)}";
        }

        // -------------------------------------------------------------------------
        // Preview
        // -------------------------------------------------------------------------

        private void ShowPreview(string filePath)
        {
            ReleasePreviewTexture();

            if (!File.Exists(filePath)) return;

            byte[] bytes = File.ReadAllBytes(filePath);
            _previewTexture = new Texture2D(2, 2, TextureFormat.RGBA32, false);

            if (!_previewTexture.LoadImage(bytes))
            {
                ReleasePreviewTexture();
                return;
            }

            if (previewImage != null)
                previewImage.texture = _previewTexture;

            SetPreviewVisible(true);
        }

        private void SetPreviewVisible(bool visible)
        {
            if (previewPanel != null)
                previewPanel.SetActive(visible);

            if (previewCanvasGroup != null)
            {
                previewCanvasGroup.alpha          = visible ? 1f : 0f;
                previewCanvasGroup.interactable   = visible;
                previewCanvasGroup.blocksRaycasts = visible;
            }

            if (!visible)
                ReleasePreviewTexture();
        }

        private void ReleasePreviewTexture()
        {
            if (previewImage != null)
                previewImage.texture = null;

            if (_previewTexture != null)
            {
                Destroy(_previewTexture);
                _previewTexture = null;
            }
        }
    }
}
