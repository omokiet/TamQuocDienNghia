using System.Collections;
using TamQuoc.Core;
using UnityEngine;

namespace TamQuoc.Player
{
    public class PlayerHealth : MonoBehaviour
    {
        [SerializeField] private int maxHp = 10;
        [SerializeField] private float invulnerabilityDuration = 0.8f;
        [SerializeField] private float blinkInterval = 0.08f;

        private static readonly int HurtHash = Animator.StringToHash("Hurt");
        private static readonly int DeadHash = Animator.StringToHash("Dead");
        private static readonly int IsDeadHash = Animator.StringToHash("IsDead");

        private Animator animator;
        private SpriteRenderer spriteRenderer;
        private PlayerController2D controller;
        private bool isInvulnerable;

        public int MaxHp => maxHp;
        public int CurrentHp { get; private set; }
        public bool IsDead { get; private set; }

        private void Awake()
        {
            animator = GetComponent<Animator>();
            spriteRenderer = GetComponent<SpriteRenderer>();
            controller = GetComponent<PlayerController2D>();
            CurrentHp = maxHp;
        }

        private void Start()
        {
            GameEvents.RaisePlayerHealthChanged(CurrentHp, maxHp);
        }

        public void TakeDamage(int amount)
        {
            if (IsDead || isInvulnerable || amount <= 0)
            {
                return;
            }

            if (controller != null && controller.IsShielding)
            {
                return;
            }

            CurrentHp = Mathf.Max(0, CurrentHp - amount);
            GameEvents.RaisePlayerHealthChanged(CurrentHp, maxHp);
            GameEvents.RaisePlayerDamaged(transform.position);

            if (CurrentHp <= 0)
            {
                Die();
                return;
            }

            if (animator != null)
            {
                animator.SetTrigger(HurtHash);
            }

            StartCoroutine(InvulnerabilityRoutine());
        }

        public void Heal(int amount)
        {
            if (IsDead || amount <= 0)
            {
                return;
            }

            int previousHp = CurrentHp;
            CurrentHp = Mathf.Min(maxHp, CurrentHp + amount);
            if (CurrentHp != previousHp)
            {
                GameEvents.RaisePlayerHealthChanged(CurrentHp, maxHp);
            }

            GameEvents.RaisePlayerHealed(transform.position);
        }

        public void InstantKill()
        {
            if (IsDead)
            {
                return;
            }

            CurrentHp = 0;
            GameEvents.RaisePlayerHealthChanged(CurrentHp, maxHp);
            Die();
        }

        private void Die()
        {
            IsDead = true;
            isInvulnerable = false;

            if (spriteRenderer != null)
            {
                spriteRenderer.enabled = true;
            }

            if (animator != null)
            {
                animator.SetBool(IsDeadHash, true);
                animator.SetTrigger(DeadHash);
            }

            GameEvents.RaisePlayerDied();
        }

        private IEnumerator InvulnerabilityRoutine()
        {
            isInvulnerable = true;
            float elapsed = 0f;

            while (elapsed < invulnerabilityDuration && !IsDead)
            {
                if (spriteRenderer != null)
                {
                    spriteRenderer.enabled = !spriteRenderer.enabled;
                }

                yield return new WaitForSeconds(blinkInterval);
                elapsed += blinkInterval;
            }

            if (spriteRenderer != null)
            {
                spriteRenderer.enabled = true;
            }

            isInvulnerable = false;
        }
    }
}
