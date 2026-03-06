using System;
using System.Collections;
using System.IO;
using System.Threading.Tasks;
using UnityEngine;

namespace FlashAndFriends.Photo
{
    /// <summary>
    /// Captures a screenshot at the end of the frame when a photo is taken and saves it to disk.
    /// Uses ScreenCapture.CaptureScreenshotAsTexture which is URP-compatible.
    /// Listens to PhotoCamera.OnPhotoTaken automatically.
    /// </summary>
    public class PhotoCaptureSystem : MonoBehaviour
    {
        private const string PhotoFolderName = "Photos";
        private const string FilePrefix      = "photo_";
        private const string FileExtension   = ".png";

        [SerializeField] private int captureWidth  = 1920;
        [SerializeField] private int captureHeight = 1080;

        /// <summary>Fired when a PNG has been successfully written to disk.</summary>
        public static event Action<string> OnPhotoCaptured;

        private string _photoFolderPath;
        private bool   _isCapturing;

        // ── Unity messages ─────────────────────────────────────────────────────

        private void Awake()
        {
            _photoFolderPath = Path.Combine(Application.persistentDataPath, PhotoFolderName);
            EnsurePhotoFolderExists();
        }

        private void OnEnable()  => FlashAndFriends.Camera.PhotoCamera.OnPhotoTaken += HandlePhotoTaken;
        private void OnDisable() => FlashAndFriends.Camera.PhotoCamera.OnPhotoTaken -= HandlePhotoTaken;

        // ── Capture pipeline ───────────────────────────────────────────────────

        private void HandlePhotoTaken(PhotoShotData _)
        {
            if (_isCapturing) return;
            StartCoroutine(CaptureEndOfFrame());
        }

        /// <summary>
        /// Waits for the end of the current frame so URP has finished rendering,
        /// then captures the screen and saves to disk asynchronously.
        /// </summary>
        private IEnumerator CaptureEndOfFrame()
        {
            _isCapturing = true;

            // Wait until the frame is fully rendered (required in URP).
            yield return new WaitForEndOfFrame();

            // Capture what is currently on screen.
            Texture2D screenshot = ScreenCapture.CaptureScreenshotAsTexture();

            // Scale down to the target resolution if needed.
            if (screenshot.width != captureWidth || screenshot.height != captureHeight)
            {
                RenderTexture rt = RenderTexture.GetTemporary(captureWidth, captureHeight, 0, RenderTextureFormat.ARGB32);
                Graphics.Blit(screenshot, rt);
                Destroy(screenshot);

                screenshot = new Texture2D(captureWidth, captureHeight, TextureFormat.RGB24, false);
                RenderTexture prev = RenderTexture.active;
                RenderTexture.active = rt;
                screenshot.ReadPixels(new Rect(0, 0, captureWidth, captureHeight), 0, 0);
                screenshot.Apply();
                RenderTexture.active = prev;
                RenderTexture.ReleaseTemporary(rt);
            }

            byte[] pngBytes = screenshot.EncodeToPNG();
            Destroy(screenshot);

            string filePath = GenerateFilePath();

            // Write to disk off the main thread.
            _ = WriteAndNotifyAsync(filePath, pngBytes);
        }

        private async Task WriteAndNotifyAsync(string filePath, byte[] bytes)
        {
            try
            {
                await Task.Run(() => File.WriteAllBytes(filePath, bytes));
                Debug.Log($"[PhotoCaptureSystem] Saved: {filePath}");
                OnPhotoCaptured?.Invoke(filePath);
            }
            catch (Exception ex)
            {
                Debug.LogError($"[PhotoCaptureSystem] Save failed: {ex.Message}");
            }
            finally
            {
                _isCapturing = false;
            }
        }

        // ── Helpers ────────────────────────────────────────────────────────────

        private void EnsurePhotoFolderExists()
        {
            if (!Directory.Exists(_photoFolderPath))
                Directory.CreateDirectory(_photoFolderPath);
        }

        private string GenerateFilePath()
        {
            string ts   = DateTime.Now.ToString("yyyyMMdd_HHmmss_fff");
            string name = $"{FilePrefix}{ts}{FileExtension}";
            return Path.Combine(_photoFolderPath, name);
        }

        /// <summary>Returns the path to the photos folder on disk.</summary>
        public string GetPhotoFolderPath() => _photoFolderPath;
    }
}
