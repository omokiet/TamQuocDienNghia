using TamQuoc.Core;
using UnityEngine;

namespace TamQuoc.World
{
    [RequireComponent(typeof(Collider2D))]
    public class CoinPickup : MonoBehaviour
    {
        [SerializeField] private int coinValue = 1;
        [SerializeField] private float bobAmplitude = 0.12f;
        [SerializeField] private float bobSpeed = 3.5f;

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

            collected = true;
            GameEvents.RaiseCoinCollected(coinValue, transform.position);
            Destroy(gameObject);
        }
    }
}
