using System;
using FlashAndFriends.Photo;
using UnityEngine;
using UnityEngine.InputSystem;

namespace FlashAndFriends.Camera
{
    /// <summary>
    /// Manages the player's photo camera.
    /// - Right-click : raises / lowers the camera (zoom + crosshair).
    /// - Left-click  : takes a photo only while the camera is raised.
    /// Detects all NPCs visible inside the viewport and picks the most centred one.
    /// </summary>
    [RequireComponent(typeof(UnityEngine.Camera))]
    public class PhotoCamera : MonoBehaviour
    {
        // ── Detection ──────────────────────────────────────────────────────────
        [Header("Detection")]
        [SerializeField] private LayerMask npcLayerMask      = ~0;
        [SerializeField] private LayerMask obstacleLayerMask = ~0;
        [SerializeField] private float     maxPhotoDistance  = 20f;

        [Header("Frame")]
        [Tooltip("Normalised viewport margin [0–0.5] that defines the in-frame zone.")]
        [SerializeField] private float frameMargin = 0.05f;

        // ── Zoom ───────────────────────────────────────────────────────────────
        [Header("Zoom")]
        [SerializeField] private float defaultFov = 55f;
        [SerializeField] private float zoomedFov  = 40f;
        [SerializeField] private float zoomSpeed  = 10f;

        // ── UI ─────────────────────────────────────────────────────────────────
        [Header("UI")]
        [SerializeField] private GameObject crosshair;

        // ── Input ──────────────────────────────────────────────────────────────
        [Header("Input")]
        [SerializeField] private InputAction toggleCameraAction = new(
            "ToggleCamera", InputActionType.Button, "<Mouse>/rightButton");
        [SerializeField] private InputAction takePhotoAction = new(
            "TakePhoto", InputActionType.Button, "<Mouse>/leftButton");

        // ── Public API ─────────────────────────────────────────────────────────

        /// <summary>Fired every time a photo is taken. HitTarget may be false.</summary>
        public static event Action<PhotoShotData> OnPhotoTaken;

        /// <summary>True while the player has the camera raised.</summary>
        public bool IsCameraActive { get; private set; }

        // ── Private state ──────────────────────────────────────────────────────

        private UnityEngine.Camera _camera;
        private float              _targetFov;

        // Stored delegates — mandatory so OnDisable removes the exact same reference.
        private Action<InputAction.CallbackContext> _onToggle;
        private Action<InputAction.CallbackContext> _onPhoto;

        // ── Unity messages ─────────────────────────────────────────────────────

        private void Awake()
        {
            _camera    = GetComponent<UnityEngine.Camera>();
            _targetFov = defaultFov;
            SetCrosshairVisible(false);
        }

        private void OnEnable()
        {
            _onToggle = _ => ToggleCamera();
            _onPhoto  = _ => TryTakePhoto();

            toggleCameraAction.performed += _onToggle;
            takePhotoAction.performed    += _onPhoto;

            toggleCameraAction.Enable();
            takePhotoAction.Enable();
        }

        private void OnDisable()
        {
            toggleCameraAction.performed -= _onToggle;
            takePhotoAction.performed    -= _onPhoto;

            toggleCameraAction.Disable();
            takePhotoAction.Disable();
        }

        private void Update()
        {
            _camera.fieldOfView = Mathf.Lerp(
                _camera.fieldOfView, _targetFov, Time.deltaTime * zoomSpeed);
        }

        // ── Camera toggle ──────────────────────────────────────────────────────

        private void ToggleCamera()
        {
            IsCameraActive = !IsCameraActive;
            _targetFov     = IsCameraActive ? zoomedFov : defaultFov;
            SetCrosshairVisible(IsCameraActive);
        }

        private void SetCrosshairVisible(bool visible)
        {
            if (crosshair != null)
                crosshair.SetActive(visible);
        }

        // ── Photo capture ──────────────────────────────────────────────────────

        private void TryTakePhoto()
        {
            if (!IsCameraActive) return;
            TakePhoto();
        }

        /// <summary>Evaluates the current frame and broadcasts the result.</summary>
        public void TakePhoto()
        {
            PhotoShotData data = EvaluateFrame();
            OnPhotoTaken?.Invoke(data);

            Debug.Log($"[PhotoCamera] Photo — Hit:{data.HitTarget}  Tag:{data.TargetTag}  " +
                      $"Dist:{data.Distance:F1}m  Centering:{data.CenteringScore:F2}  LoS:{data.HasLineOfSight}");
        }

        // ── Frame evaluation ───────────────────────────────────────────────────

        private PhotoShotData EvaluateFrame()
        {
            Collider[]    hits = Physics.OverlapSphere(transform.position, maxPhotoDistance, npcLayerMask);
            PhotoShotData best = null;

            foreach (Collider col in hits)
            {
                Vector3 vp = _camera.WorldToViewportPoint(col.bounds.center);
                if (!IsInFrame(vp)) continue;

                float centering = ComputeCenteringScore(vp);
                bool  los       = CheckLineOfSight(col);
                float dist      = Vector3.Distance(transform.position, col.bounds.center);

                var candidate = new PhotoShotData
                {
                    HitTarget      = true,
                    Target         = col.gameObject,
                    TargetTag      = col.tag,
                    Distance       = dist,
                    CenteringScore = centering,
                    HasLineOfSight = los,
                    HitPoint       = col.bounds.center
                };

                if (best == null || centering > best.CenteringScore)
                    best = candidate;
            }

            return best ?? new PhotoShotData();
        }

        private bool IsInFrame(Vector3 vp)
            => vp.z > 0f
            && vp.x >= frameMargin       && vp.x <= 1f - frameMargin
            && vp.y >= frameMargin       && vp.y <= 1f - frameMargin;

        private float ComputeCenteringScore(Vector3 vp)
        {
            float dx = vp.x - 0.5f;
            float dy = vp.y - 0.5f;
            return Mathf.Clamp01(1f - Mathf.Sqrt(dx * dx + dy * dy) * 2f);
        }

        private bool CheckLineOfSight(Collider target)
        {
            Vector3 origin = transform.position;
            Vector3 dir    = (target.bounds.center - origin).normalized;
            float   dist   = Vector3.Distance(origin, target.bounds.center);

            if (Physics.Raycast(origin, dir, out RaycastHit hit, dist, obstacleLayerMask))
                return hit.collider == target;

            return true;
        }

        // ── Editor helpers ─────────────────────────────────────────────────────

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, maxPhotoDistance);
        }
    }
}
