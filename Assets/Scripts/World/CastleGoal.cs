using TamQuoc.Core;
using UnityEngine;

namespace TamQuoc.World
{
    [RequireComponent(typeof(Collider2D))]
    public class CastleGoal : MonoBehaviour
    {
        private bool triggered;

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (triggered || !other.CompareTag("Player"))
            {
                return;
            }

            triggered = true;
            GameEvents.RaiseVictoryReached();
        }
    }
}
