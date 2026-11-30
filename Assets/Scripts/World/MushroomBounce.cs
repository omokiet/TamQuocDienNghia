using System.Collections;
using TamQuoc.Player;
using UnityEngine;

namespace TamQuoc.World
{
    [RequireComponent(typeof(Collider2D))]
    public class MushroomBounce : MonoBehaviour
    {
        [SerializeField] private float bounceForce = 12.8f;
        [SerializeField] private float squashDuration = 0.14f;

        private Vector3 originalScale;
        private Coroutine squashRoutine;

        private void Awake()
        {
            originalScale = transform.localScale;
        }

        private void OnCollisionEnter2D(Collision2D collision)
        {
            TryBounce(collision.collider);
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            TryBounce(other);
        }

        private void TryBounce(Collider2D other)
        {
            if (!other.CompareTag("Player"))
            {
                return;
            }

            Rigidbody2D rb = other.GetComponent<Rigidbody2D>();
            if (rb == null || rb.linearVelocity.y > 0.25f)
            {
                return;
            }

            PlayerController2D player = other.GetComponent<PlayerController2D>();
            if (player != null)
            {
                player.Bounce(bounceForce);
                if (squashRoutine != null)
                {
                    StopCoroutine(squashRoutine);
                }
                squashRoutine = StartCoroutine(SquashFeedback());
            }
        }

        private IEnumerator SquashFeedback()
        {
            transform.localScale = new Vector3(originalScale.x * 1.25f, originalScale.y * 0.72f, originalScale.z);
            yield return new WaitForSeconds(squashDuration);
            transform.localScale = originalScale;
            squashRoutine = null;
        }
    }
}
