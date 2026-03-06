using UnityEngine;
using UnityEngine.InputSystem;

namespace FlashAndFriends.Player
{
    /// <summary>
    /// Handles FPS player movement using CharacterController and the new Input System.
    /// </summary>
    [RequireComponent(typeof(CharacterController))]
    public class PlayerController : MonoBehaviour
    {
        [Header("Movement Settings")]
        [SerializeField] private float walkSpeed = 4f;
        [SerializeField] private float gravity = -9.81f;

        [Header("Ground Check")]
        [SerializeField] private Transform groundCheck;
        [SerializeField] private float groundCheckRadius = 0.3f;
        [SerializeField] private LayerMask groundMask;

        private CharacterController _characterController;
        private Vector2 _moveInput;
        private Vector3 _velocity;
        private bool _isGrounded;

        private void Awake()
        {
            _characterController = GetComponent<CharacterController>();
        }

        /// <summary>Called by the Player Input component when the Move action fires.</summary>
        public void OnMove(InputValue value)
        {
            _moveInput = value.Get<Vector2>();
        }

        private void Update()
        {
            CheckGround();
            ApplyGravity();
            Move();
        }

        private void CheckGround()
        {
            _isGrounded = Physics.CheckSphere(
                groundCheck.position,
                groundCheckRadius,
                groundMask
            );

            if (_isGrounded && _velocity.y < 0f)
                _velocity.y = -2f;
        }

        private void ApplyGravity()
        {
            _velocity.y += gravity * Time.deltaTime;
            _characterController.Move(_velocity * Time.deltaTime);
        }

        private void Move()
        {
            Vector3 direction = transform.right * _moveInput.x + transform.forward * _moveInput.y;
            _characterController.Move(direction * (walkSpeed * Time.deltaTime));
        }

        private void OnDrawGizmosSelected()
        {
            if (groundCheck == null) return;
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
        }
    }
}
