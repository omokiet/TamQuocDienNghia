using TamQuoc.Player;
using UnityEngine;

namespace TamQuoc.World
{
    [RequireComponent(typeof(Collider2D))]
    public class HeartPickup : MonoBehaviour
    {
        [SerializeField] private int healAmount = 1;
        [SerializeField] private float bobAmplitude = 0.12f;
        [SerializeField] private float bobSpeed = 3f;

        private Vector3 startPosition;
        private bool collected;

        private void Start()
        {
            startPosition = transform.position;
        }

        private void Update()
        {
            float offset = Mathf.Sin(Time.time * bobSpeed + startPosition.x) * bobAmplitude;
            transform.position = startPosition + Vector3.up * offset;
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (collected || !other.CompareTag("Player"))
            {
                return;
            }

            PlayerHealth health = other.GetComponent<PlayerHealth>();
            if (health == null || health.IsDead)
            {
                return;
            }

            collected = true;
            health.Heal(healAmount);
            Destroy(gameObject);
        }
    }
}
