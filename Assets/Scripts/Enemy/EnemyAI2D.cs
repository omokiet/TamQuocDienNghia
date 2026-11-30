using System.Collections;
using TamQuoc.Player;
using UnityEngine;

namespace TamQuoc.Enemy
{
    public enum EnemyBehaviorMode
    {
        RandomPatrol,
        ChaseWhenNear,
        PatrolAndChase
    }

    [RequireComponent(typeof(Rigidbody2D))]
    public class EnemyAI2D : MonoBehaviour
    {
        [Header("Behavior")]
        [SerializeField] private EnemyBehaviorMode behaviorMode = EnemyBehaviorMode.PatrolAndChase;
        [SerializeField] private float patrolSpeed = 1.4f;
        [SerializeField] private float chaseSpeed = 2.3f;
        [SerializeField] private float detectionRange = 2.8f;
        [SerializeField] private float attackRange = 0.85f;
        [SerializeField] private int attackDamage = 2;
        [SerializeField] private float attackHitDelay = 0.15f;
        [SerializeField] private float attackCooldown = 1.2f;

        [Header("Random Patrol")]
        [SerializeField] private float patrolRadius = 4f;
        [SerializeField] private Vector2 moveDurationRange = new Vector2(1.2f, 2.8f);
        [SerializeField] private Vector2 pauseDurationRange = new Vector2(0.5f, 1.4f);

        [Header("Environment Checks")]
        [SerializeField] private Transform ledgeCheckPoint;
        [SerializeField] private Transform wallCheckPoint;
        [SerializeField] private float checkDistance = 0.6f;
        [SerializeField] private LayerMask groundLayer;

        private static readonly int SpeedHash = Animator.StringToHash("Speed");
        private static readonly int IsRunningHash = Animator.StringToHash("IsRunning");
        private static readonly int IsGroundedHash = Animator.StringToHash("IsGrounded");
        private static readonly int AttackHash = Animator.StringToHash("Attack");
        private static readonly int AttackIndexHash = Animator.StringToHash("AttackIndex");

        private Rigidbody2D rb;
        private Collider2D bodyCollider;
        private Animator animator;
        private EnemyHealth health;
        private Transform playerTransform;

        private float spawnX;
        private int moveDirection = -1;
        private float stateTimer;
        private bool isPaused;
        private float nextAttackTime;
        private float currentHorizontalVelocity;
        private bool isChasing;

        private void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
            bodyCollider = GetComponent<Collider2D>();
            animator = GetComponent<Animator>();
            health = GetComponent<EnemyHealth>();
            spawnX = transform.position.x;
        }

        private void Start()
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null)
            {
                playerTransform = playerObj.transform;
            }

            PickNextPatrolSegment();
        }

        private void Update()
        {
            if (health != null && health.IsDead)
            {
                currentHorizontalVelocity = 0f;
                return;
            }

            bool playerNearby = IsPlayerInRange(detectionRange);
            bool shouldChase = playerNearby &&
                (behaviorMode == EnemyBehaviorMode.ChaseWhenNear || behaviorMode == EnemyBehaviorMode.PatrolAndChase);

            isChasing = shouldChase;

            if (shouldChase)
            {
                UpdateChase();
            }
            else if (behaviorMode == EnemyBehaviorMode.RandomPatrol || behaviorMode == EnemyBehaviorMode.PatrolAndChase)
            {
                UpdateRandomPatrol();
            }
            else
            {
                currentHorizontalVelocity = 0f;
            }

            UpdateAnimator();
        }

        private void FixedUpdate()
        {
            if (health != null && health.IsDead)
            {
                rb.linearVelocity = Vector2.zero;
                return;
            }

            rb.linearVelocity = new Vector2(currentHorizontalVelocity, rb.linearVelocity.y);
        }

        private void UpdateChase()
        {
            float dx = playerTransform.position.x - transform.position.x;
            float absDx = Mathf.Abs(dx);
            int dirToPlayer = dx >= 0f ? 1 : -1;
            SetFacing(dirToPlayer);

            if (absDx <= attackRange)
            {
                currentHorizontalVelocity = 0f;
                if (Time.time >= nextAttackTime)
                {
                    nextAttackTime = Time.time + attackCooldown;
                    if (animator != null)
                    {
                        animator.SetInteger(AttackIndexHash, Random.Range(1, 4));
                        animator.SetTrigger(AttackHash);
                    }
                    StartCoroutine(DeliverAttackDamageRoutine());
                }
                return;
            }

            if (ShouldTurnAround())
            {
                currentHorizontalVelocity = 0f;
                return;
            }

            currentHorizontalVelocity = dirToPlayer * chaseSpeed;
        }

        private IEnumerator DeliverAttackDamageRoutine()
        {
            yield return new WaitForSeconds(attackHitDelay);

            if (health != null && health.IsDead || playerTransform == null)
            {
                yield break;
            }

            float dx = playerTransform.position.x - transform.position.x;
            float dist = Vector2.Distance(transform.position, playerTransform.position);
            if (dist <= attackRange + 0.35f && dx * moveDirection >= -0.1f)
            {
                PlayerHealth playerHealth = playerTransform.GetComponent<PlayerHealth>();
                if (playerHealth != null)
                {
                    playerHealth.TakeDamage(attackDamage);
                }
            }
        }

        private void UpdateRandomPatrol()
        {
            stateTimer -= Time.deltaTime;
            if (stateTimer <= 0f)
            {
                if (isPaused)
                {
                    PickNextPatrolSegment();
                }
                else
                {
                    isPaused = true;
                    stateTimer = Random.Range(pauseDurationRange.x, pauseDurationRange.y);
                }
            }

            if (isPaused)
            {
                currentHorizontalVelocity = 0f;
                return;
            }

            float offsetFromSpawn = transform.position.x - spawnX;
            if ((moveDirection > 0 && offsetFromSpawn >= patrolRadius) ||
                (moveDirection < 0 && offsetFromSpawn <= -patrolRadius) ||
                ShouldTurnAround())
            {
                moveDirection = -moveDirection;
                SetFacing(moveDirection);
            }

            currentHorizontalVelocity = moveDirection * patrolSpeed;
        }

        private void PickNextPatrolSegment()
        {
            isPaused = false;
            moveDirection = Random.value < 0.5f ? -1 : 1;
            SetFacing(moveDirection);
            stateTimer = Random.Range(moveDurationRange.x, moveDurationRange.y);
        }

        private bool ShouldTurnAround()
        {
            if (bodyCollider == null)
            {
                return false;
            }

            Bounds b = bodyCollider.bounds;
            int mask = groundLayer.value != 0 ? groundLayer.value : Physics2D.DefaultRaycastLayers;

            Vector2 underFoot = new Vector2(b.center.x, b.min.y - 0.08f);
            Collider2D supportGround = Physics2D.OverlapCircle(underFoot, 0.12f, mask);
            if (supportGround != null && supportGround != bodyCollider && !supportGround.isTrigger)
            {
                Bounds gb = supportGround.bounds;
                const float edgeMargin = 0.38f;
                if (moveDirection > 0 && b.center.x >= gb.max.x - edgeMargin)
                {
                    return true;
                }
                if (moveDirection < 0 && b.center.x <= gb.min.x + edgeMargin)
                {
                    return true;
                }
            }

            Vector2 ledgeOrigin = ledgeCheckPoint != null
                ? (Vector2)ledgeCheckPoint.position
                : new Vector2(b.center.x + moveDirection * (b.extents.x + 0.22f), b.min.y + 0.05f);

            RaycastHit2D[] groundHits = Physics2D.RaycastAll(ledgeOrigin, Vector2.down, checkDistance, mask);
            bool hasGroundAhead = false;
            for (int i = 0; i < groundHits.Length; i++)
            {
                Collider2D hitCol = groundHits[i].collider;
                if (hitCol != null && hitCol != bodyCollider && !hitCol.isTrigger && !hitCol.CompareTag("Enemy") && !hitCol.CompareTag("Player"))
                {
                    hasGroundAhead = true;
                    break;
                }
            }

            if (!hasGroundAhead)
            {
                return true;
            }

            Vector2 wallOrigin = wallCheckPoint != null
                ? (Vector2)wallCheckPoint.position
                : new Vector2(b.center.x + moveDirection * (b.extents.x + 0.06f), b.center.y);

            RaycastHit2D[] wallHits = Physics2D.RaycastAll(wallOrigin, Vector2.right * moveDirection, 0.2f, mask);
            for (int i = 0; i < wallHits.Length; i++)
            {
                Collider2D hitCol = wallHits[i].collider;
                if (hitCol != null && hitCol != bodyCollider && !hitCol.isTrigger && !hitCol.CompareTag("Enemy") && !hitCol.CompareTag("Player"))
                {
                    return true;
                }
            }

            return false;
        }

        private bool IsPlayerInRange(float range)
        {
            if (playerTransform == null)
            {
                GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
                if (playerObj == null)
                {
                    return false;
                }
                playerTransform = playerObj.transform;
            }

            float dx = Mathf.Abs(playerTransform.position.x - transform.position.x);
            float dy = Mathf.Abs(playerTransform.position.y - transform.position.y);
            return dx <= range && dy <= 1.35f;
        }

        private void SetFacing(int dir)
        {
            moveDirection = dir;
            Vector3 scale = transform.localScale;
            scale.x = Mathf.Abs(scale.x) * dir;
            transform.localScale = scale;
        }

        private void UpdateAnimator()
        {
            if (animator == null)
            {
                return;
            }

            float speed = Mathf.Abs(currentHorizontalVelocity);
            animator.SetFloat(SpeedHash, speed);
            animator.SetBool(IsRunningHash, isChasing && speed > 0.1f);
            animator.SetBool(IsGroundedHash, true);
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, detectionRange);

            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, attackRange);
        }
    }
}
