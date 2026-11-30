using TamQuoc.World;
using UnityEngine;

namespace TamQuoc.Player
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class PlayerController2D : MonoBehaviour
    {
        [Header("Movement")]
        [SerializeField] private float walkSpeed = 4.5f;
        [SerializeField] private float runSpeed = 7.5f;
        [SerializeField] private float jumpForce = 13.5f;
        [SerializeField] private float jumpCutMultiplier = 0.5f;
        [SerializeField] private float coyoteTime = 0.1f;
        [SerializeField] private float jumpBufferTime = 0.1f;

        [Header("Ground Check")]
        [SerializeField] private LayerMask groundLayer;

        [Header("References")]
        [SerializeField] private GameInputReader inputReader;

        private static readonly int SpeedHash = Animator.StringToHash("Speed");
        private static readonly int IsRunningHash = Animator.StringToHash("IsRunning");
        private static readonly int IsGroundedHash = Animator.StringToHash("IsGrounded");
        private static readonly int VelocityYHash = Animator.StringToHash("VelocityY");
        private static readonly int IsShieldingHash = Animator.StringToHash("IsShielding");

        private readonly Collider2D[] groundHitBuffer = new Collider2D[8];

        private Rigidbody2D rb;
        private Collider2D bodyCollider;
        private Animator animator;
        private PlayerHealth health;

        private bool isGrounded;
        private float coyoteCounter;
        private float jumpBufferCounter;
        private int facingDirection = 1;

        public bool IsShielding { get; private set; }
        public int FacingDirection => facingDirection;

        private void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
            bodyCollider = GetComponent<Collider2D>();
            animator = GetComponent<Animator>();
            health = GetComponent<PlayerHealth>();

            if (inputReader == null)
            {
                inputReader = GetComponent<GameInputReader>();
            }
        }

        private void OnEnable()
        {
            if (inputReader != null)
            {
                inputReader.JumpPressed += HandleJumpPressed;
                inputReader.JumpReleased += HandleJumpReleased;
            }
        }

        private void OnDisable()
        {
            if (inputReader != null)
            {
                inputReader.JumpPressed -= HandleJumpPressed;
                inputReader.JumpReleased -= HandleJumpReleased;
            }
        }

        private void Update()
        {
            if (health != null && health.IsDead)
            {
                return;
            }

            UpdateGroundState();
            UpdateTimers();
            UpdateShieldState();
            UpdateFacing();
            UpdateAnimator();
        }

        private void FixedUpdate()
        {
            if (health != null && health.IsDead)
            {
                rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
                return;
            }

            float moveInput = inputReader != null ? inputReader.MoveX : 0f;
            bool running = inputReader != null && inputReader.IsRunHeld;
            float targetSpeed = IsShielding ? 0f : moveInput * (running ? runSpeed : walkSpeed);

            if (ForwardCameraController.Instance != null)
            {
                float minAllowedX = ForwardCameraController.Instance.LeftWorldEdge + 0.38f;
                if (transform.position.x <= minAllowedX && targetSpeed < 0f)
                {
                    targetSpeed = 0f;
                }
                if (transform.position.x < minAllowedX)
                {
                    transform.position = new Vector3(minAllowedX, transform.position.y, transform.position.z);
                }
            }

            rb.linearVelocity = new Vector2(targetSpeed, rb.linearVelocity.y);

            if (jumpBufferCounter > 0f && coyoteCounter > 0f && !IsShielding)
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
                jumpBufferCounter = 0f;
                coyoteCounter = 0f;
            }

            if (ForwardCameraController.Instance != null)
            {
                float maxAllowedY = ForwardCameraController.Instance.TopWorldEdge - 0.35f;
                if (transform.position.y >= maxAllowedY)
                {
                    transform.position = new Vector3(transform.position.x, maxAllowedY, transform.position.z);
                    if (rb.linearVelocity.y > 0f)
                    {
                        rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0f);
                    }
                }
            }
        }

        public void Bounce(float force)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, force);
            coyoteCounter = 0f;
        }

        private void HandleJumpPressed()
        {
            if (health != null && health.IsDead)
            {
                return;
            }

            jumpBufferCounter = jumpBufferTime;
        }

        private void HandleJumpReleased()
        {
            if (rb.linearVelocity.y > 0f)
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, rb.linearVelocity.y * jumpCutMultiplier);
            }
        }

        private void UpdateGroundState()
        {
            if (bodyCollider == null)
            {
                isGrounded = false;
                return;
            }

            if (rb != null && rb.linearVelocity.y > 0.5f)
            {
                isGrounded = false;
                return;
            }

            Bounds b = bodyCollider.bounds;
            Vector2 boxCenter = new Vector2(b.center.x, b.min.y - 0.04f);
            Vector2 boxSize = new Vector2(Mathf.Max(0.1f, b.size.x * 0.85f), 0.1f);

            ContactFilter2D filter = new ContactFilter2D
            {
                useLayerMask = groundLayer.value != 0,
                layerMask = groundLayer,
                useTriggers = false
            };

            int count = Physics2D.OverlapBox(boxCenter, boxSize, 0f, filter, groundHitBuffer);
            isGrounded = false;
            for (int i = 0; i < count; i++)
            {
                Collider2D hit = groundHitBuffer[i];
                if (hit != null && hit != bodyCollider && !hit.CompareTag("Enemy"))
                {
                    isGrounded = true;
                    break;
                }
            }
        }

        private void UpdateTimers()
        {
            coyoteCounter = isGrounded ? coyoteTime : Mathf.Max(0f, coyoteCounter - Time.deltaTime);
            jumpBufferCounter = Mathf.Max(0f, jumpBufferCounter - Time.deltaTime);
        }

        private void UpdateShieldState()
        {
            IsShielding = isGrounded && inputReader != null && inputReader.IsShieldHeld;
        }

        private void UpdateFacing()
        {
            if (inputReader == null)
            {
                return;
            }

            if (inputReader.MoveX > 0.05f && facingDirection < 0)
            {
                Flip(1);
            }
            else if (inputReader.MoveX < -0.05f && facingDirection > 0)
            {
                Flip(-1);
            }
        }

        private void Flip(int newDirection)
        {
            facingDirection = newDirection;
            Vector3 scale = transform.localScale;
            scale.x = Mathf.Abs(scale.x) * facingDirection;
            transform.localScale = scale;
        }

        private void UpdateAnimator()
        {
            if (animator == null)
            {
                return;
            }

            float horizontalSpeed = Mathf.Abs(rb.linearVelocity.x);
            animator.SetFloat(SpeedHash, horizontalSpeed);
            animator.SetBool(IsRunningHash, inputReader != null && inputReader.IsRunHeld && horizontalSpeed > 0.1f);
            animator.SetBool(IsGroundedHash, isGrounded);
            animator.SetFloat(VelocityYHash, rb.linearVelocity.y);
            animator.SetBool(IsShieldingHash, IsShielding);
        }

        private void OnDrawGizmosSelected()
        {
            Collider2D col = bodyCollider != null ? bodyCollider : GetComponent<Collider2D>();
            if (col == null)
            {
                return;
            }

            Bounds b = col.bounds;
            Gizmos.color = Color.green;
            Gizmos.DrawWireCube(new Vector3(b.center.x, b.min.y - 0.04f, 0f), new Vector3(b.size.x * 0.85f, 0.1f, 0f));
        }
    }
}
