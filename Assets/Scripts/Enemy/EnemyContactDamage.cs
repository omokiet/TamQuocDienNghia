using TamQuoc.Player;
using UnityEngine;

namespace TamQuoc.Enemy
{
    public class EnemyContactDamage : MonoBehaviour
    {
        [SerializeField] private int damage = 2;
        [SerializeField] private float stompYieldHeightOffset = 0.25f;

        private EnemyHealth enemyHealth;

        private void Awake()
        {
            enemyHealth = GetComponentInParent<EnemyHealth>();
        }

        private void OnCollisionEnter2D(Collision2D collision) => TryDamage(collision.collider);
        private void OnCollisionStay2D(Collision2D collision) => TryDamage(collision.collider);
        private void OnTriggerEnter2D(Collider2D other) => TryDamage(other);
        private void OnTriggerStay2D(Collider2D other) => TryDamage(other);

        private void TryDamage(Collider2D other)
        {
            if (enemyHealth != null && enemyHealth.IsDead)
            {
                return;
            }

            if (!other.CompareTag("Player"))
            {
                return;
            }

            Rigidbody2D playerRb = other.GetComponent<Rigidbody2D>();
            if (playerRb != null &&
                playerRb.linearVelocity.y < -0.1f &&
                other.transform.position.y > transform.position.y + stompYieldHeightOffset)
            {
                return;
            }

            PlayerHealth playerHealth = other.GetComponent<PlayerHealth>();
            if (playerHealth != null)
            {
                playerHealth.TakeDamage(damage);
            }
        }
    }
}
