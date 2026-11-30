using TamQuoc.Player;
using UnityEngine;

namespace TamQuoc.Enemy
{
    [RequireComponent(typeof(Collider2D))]
    public class EnemyHeadStomp : MonoBehaviour
    {
        [SerializeField] private float playerBounceForce = 11f;
        [SerializeField] private float maxUpwardVelocityForStomp = -0.05f;

        private EnemyHealth enemyHealth;

        private void Awake()
        {
            enemyHealth = GetComponentInParent<EnemyHealth>();
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (enemyHealth == null || enemyHealth.IsDead || other.transform.root == transform.root)
            {
                return;
            }

            if (!other.CompareTag("Player"))
            {
                return;
            }

            PlayerController2D playerController = other.GetComponent<PlayerController2D>();
            Rigidbody2D playerRb = other.GetComponent<Rigidbody2D>();
            if (playerController == null || playerRb == null)
            {
                return;
            }

            if (playerRb.linearVelocity.y > -0.15f)
            {
                return;
            }

            Collider2D enemyBodyCol = enemyHealth.GetComponent<Collider2D>();
            float minFootHeight = enemyBodyCol != null
                ? enemyBodyCol.bounds.center.y
                : enemyHealth.transform.position.y;

            if (other.bounds.min.y < minFootHeight)
            {
                return;
            }

            enemyHealth.Die(true);
            playerController.Bounce(playerBounceForce);
        }
    }
}
