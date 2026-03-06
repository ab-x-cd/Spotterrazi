using UnityEngine;
using UnityEngine.InputSystem;

namespace FlashAndFriends.Player
{
    /// <summary>
    /// Handles FPS camera rotation via mouse/gamepad Look input.
    /// Rotates the player body horizontally and the camera vertically.
    /// </summary>
    public class PlayerLook : MonoBehaviour
    {
        [Header("Look Settings")]
        [SerializeField] private Transform playerBody;
        [SerializeField] private float mouseSensitivity = 0.1f;
        [SerializeField] private float verticalClampAngle = 80f;

        private Vector2 _lookInput;
        private float _verticalRotation;

        private void Start()
        {
            LockCursor(true);
        }

        /// <summary>Called by the Player Input component when the Look action fires.</summary>
        public void OnLook(InputValue value)
        {
            _lookInput = value.Get<Vector2>();
        }

        private void Update()
        {
            ApplyLook();
        }

        private void ApplyLook()
        {
            float mouseX = _lookInput.x * mouseSensitivity;
            float mouseY = _lookInput.y * mouseSensitivity;

            _verticalRotation -= mouseY;
            _verticalRotation = Mathf.Clamp(_verticalRotation, -verticalClampAngle, verticalClampAngle);

            transform.localRotation = Quaternion.Euler(_verticalRotation, 0f, 0f);
            playerBody.Rotate(Vector3.up * mouseX);
        }

        /// <summary>Locks or unlocks and hides the cursor.</summary>
        public void LockCursor(bool locked)
        {
            Cursor.lockState = locked ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible = !locked;
        }
    }
}
