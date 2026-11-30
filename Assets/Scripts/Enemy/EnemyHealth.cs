using TamQuoc.Core;
using UnityEngine;

namespace TamQuoc.Enemy
{
    public class EnemyHealth : MonoBehaviour
    {
        [SerializeField] private float destroyDelay = 0.55f;

        private static readonly int DeadHash = Animator.StringToHash("Dead");
        private static readonly int IsDeadHash = Animator.StringToHash("IsDead");

        private Animator animator;
        private Rigidbody2D rb;

        public bool IsDead { get; private set; }

        private void Awake()
        {
            animator = GetComponent<Animator>();
            rb = GetComponent<Rigidbody2D>();
        }

        public void Die(bool killedByStomp)
        {
            if (IsDead)
            {
                return;
            }

            IsDead = true;

            if (rb != null)
            {
                rb.linearVelocity = Vector2.zero;
                rb.bodyType = RigidbodyType2D.Kinematic;
            }

            foreach (Collider2D col in GetComponentsInChildren<Collider2D>())
            {
                col.enabled = false;
            }

            if (animator != null)
            {
                animator.SetBool(IsDeadHash, true);
                animator.SetTrigger(DeadHash);
            }

            GameEvents.RaiseEnemyKilled(transform.position);
            Destroy(gameObject, destroyDelay);
        }
    }
}
