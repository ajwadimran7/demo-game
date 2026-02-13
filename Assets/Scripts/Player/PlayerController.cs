using UnityEngine;
using SurvivalGame.Core;

namespace SurvivalGame.Player
{
    [RequireComponent(typeof(CharacterController))]
    public class PlayerController : MonoBehaviour
    {
        [Header("Movement")]
        [SerializeField] private float walkSpeed = 4f;
        [SerializeField] private float sprintSpeed = 7f;
        [SerializeField] private float jumpForce = 8f;
        [SerializeField] private float gravity = -20f;
        [SerializeField] private float rotationSmoothing = 0.1f;

        [Header("Camera")]
        [SerializeField] private Transform cameraTarget;
        [SerializeField] private float cameraSensitivity = 2f;
        [SerializeField] private float minPitch = -30f;
        [SerializeField] private float maxPitch = 60f;
        [SerializeField] private float cameraDistance = 5f;
        [SerializeField] private float cameraHeight = 2f;
        [SerializeField] private LayerMask cameraCollisionMask;

        [Header("Ground Check")]
        [SerializeField] private float groundCheckRadius = 0.3f;
        [SerializeField] private LayerMask groundMask;

        private CharacterController _controller;
        private Camera _mainCamera;
        private Vector3 _velocity;
        private float _yaw;
        private float _pitch;
        private float _rotationVelocity;
        private bool _isSprinting;
        private bool _isGrounded;

        public bool IsSprinting => _isSprinting;
        public bool IsMoving { get; private set; }
        public Vector3 Position => transform.position;

        private void Awake()
        {
            _controller = GetComponent<CharacterController>();
            _mainCamera = Camera.main;
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        private void OnEnable()
        {
            GameEvents.OnGameOver += OnGameOver;
            GameEvents.OnGamePaused += OnPaused;
            GameEvents.OnGameResumed += OnResumed;
        }

        private void OnDisable()
        {
            GameEvents.OnGameOver -= OnGameOver;
            GameEvents.OnGamePaused -= OnPaused;
            GameEvents.OnGameResumed -= OnResumed;
        }

        // Movement requires per-frame input polling - one of the few justified Update uses
        private void Update()
        {
            if (GameManager.Instance.State != GameState.Playing) return;

            HandleCamera();
            HandleMovement();
        }

        private void HandleCamera()
        {
            float mouseX = Input.GetAxis("Mouse X") * cameraSensitivity;
            float mouseY = Input.GetAxis("Mouse Y") * cameraSensitivity;

            _yaw += mouseX;
            _pitch = Mathf.Clamp(_pitch - mouseY, minPitch, maxPitch);

            if (_mainCamera == null) return;

            Quaternion rotation = Quaternion.Euler(_pitch, _yaw, 0f);
            Vector3 targetPos = cameraTarget != null ? cameraTarget.position : transform.position + Vector3.up * cameraHeight;
            Vector3 desiredPos = targetPos - rotation * Vector3.forward * cameraDistance;

            if (Physics.Linecast(targetPos, desiredPos, out RaycastHit hit, cameraCollisionMask))
                desiredPos = hit.point + hit.normal * 0.2f;

            _mainCamera.transform.position = desiredPos;
            _mainCamera.transform.LookAt(targetPos);
        }

        private void HandleMovement()
        {
            _isGrounded = _controller.isGrounded;
            if (_isGrounded && _velocity.y < 0f)
                _velocity.y = -2f;

            float h = Input.GetAxisRaw("Horizontal");
            float v = Input.GetAxisRaw("Vertical");

            Vector3 camForward = _mainCamera.transform.forward;
            Vector3 camRight = _mainCamera.transform.right;
            camForward.y = 0f;
            camRight.y = 0f;
            camForward.Normalize();
            camRight.Normalize();

            Vector3 moveDir = (camForward * v + camRight * h).normalized;
            IsMoving = moveDir.sqrMagnitude > 0.01f;

            _isSprinting = Input.GetKey(KeyCode.LeftShift) && IsMoving;
            float speed = _isSprinting ? sprintSpeed : walkSpeed;

            if (IsMoving)
            {
                float targetAngle = Mathf.Atan2(moveDir.x, moveDir.z) * Mathf.Rad2Deg;
                float angle = Mathf.SmoothDampAngle(transform.eulerAngles.y, targetAngle, ref _rotationVelocity, rotationSmoothing);
                transform.rotation = Quaternion.Euler(0f, angle, 0f);
            }

            _controller.Move(moveDir * speed * Time.deltaTime);

            if (Input.GetButtonDown("Jump") && _isGrounded)
                _velocity.y = jumpForce;

            _velocity.y += gravity * Time.deltaTime;
            _controller.Move(_velocity * Time.deltaTime);

            if (_isSprinting)
                GameEvents.FireStaminaChanged(-Time.deltaTime);

            GameEvents.FirePlayerMoved(transform.position);
        }

        private void OnGameOver(string reason)
        {
            enabled = false;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        private void OnPaused()
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        private void OnResumed()
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }
}
