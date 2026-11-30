using System.Collections.Generic;
using TamQuoc.Core;
using TamQuoc.Enemy;
using UnityEngine;

namespace TamQuoc.Player
{
    public class PlayerCombat : MonoBehaviour
    {
        [SerializeField] private GameInputReader inputReader;
        [SerializeField] private Transform attackPoint;
        [SerializeField] private float attackRange = 1.1f;
        [SerializeField] private float attackCooldown = 0.3f;
        [SerializeField] private float activeHitboxWindow = 0.16f;
        [SerializeField] private float comboResetTime = 0.9f;
        [SerializeField] private LayerMask enemyLayer;

        private static readonly int AttackHash = Animator.StringToHash("Attack");
        private static readonly int AttackIndexHash = Animator.StringToHash("AttackIndex");

        private readonly HashSet<EnemyHealth> hitEnemies = new HashSet<EnemyHealth>();
        private readonly Collider2D[] hitBuffer = new Collider2D[12];

        private Animator animator;
        private PlayerHealth health;
        private PlayerController2D controller;

        private float nextAttackTime;
        private float hitboxActiveUntil;
        private float lastAttackTime;
        private int currentComboIndex;

        private void Awake()
        {
            animator = GetComponent<Animator>();
            health = GetComponent<PlayerHealth>();
            controller = GetComponent<PlayerController2D>();

            if (inputReader == null)
            {
                inputReader = GetComponent<GameInputReader>();
            }
        }

        private void OnEnable()
        {
            if (inputReader != null)
            {
                inputReader.AttackPressed += HandleAttackPressed;
            }
        }

        private void OnDisable()
        {
            if (inputReader != null)
            {
                inputReader.AttackPressed -= HandleAttackPressed;
            }
        }

        private void Update()
        {
            if (Time.time <= hitboxActiveUntil)
            {
                ScanMeleeHits();
            }
        }

        private void HandleAttackPressed()
        {
            if (health != null && health.IsDead)
            {
                return;
            }

            if (controller != null && controller.IsShielding)
            {
                return;
            }

            if (Time.time < nextAttackTime)
            {
                return;
            }

            if (Time.time - lastAttackTime > comboResetTime)
            {
                currentComboIndex = 0;
            }

            currentComboIndex = (currentComboIndex % 3) + 1;
            lastAttackTime = Time.time;
            nextAttackTime = Time.time + attackCooldown;
            hitboxActiveUntil = Time.time + activeHitboxWindow;

            hitEnemies.Clear();

            if (animator != null)
            {
                animator.SetInteger(AttackIndexHash, currentComboIndex);
                animator.SetTrigger(AttackHash);
            }

            Vector3 origin = GetAttackOrigin();
            GameEvents.RaisePlayerAttacked(origin);
            ScanMeleeHits();
        }

        private void ScanMeleeHits()
        {
            Vector2 origin = GetAttackOrigin();
            ContactFilter2D filter = new ContactFilter2D
            {
                useLayerMask = enemyLayer.value != 0,
                layerMask = enemyLayer,
                useTriggers = true
            };

            int count = Physics2D.OverlapCircle(origin, attackRange, filter, hitBuffer);
            for (int i = 0; i < count; i++)
            {
                Collider2D col = hitBuffer[i];
                if (col == null)
                {
                    continue;
                }

                EnemyHealth enemy = col.GetComponentInParent<EnemyHealth>();
                if (enemy == null || enemy.IsDead)
                {
                    continue;
                }

                if (!hitEnemies.Add(enemy))
                {
                    continue;
                }

                enemy.Die(false);
            }
        }

        private Vector3 GetAttackOrigin()
        {
            if (attackPoint != null)
            {
                return attackPoint.position;
            }

            float dir = controller != null ? controller.FacingDirection : 1f;
            Collider2D col = GetComponent<Collider2D>();
            Vector3 center = col != null ? col.bounds.center : transform.position + Vector3.up * 0.45f;
            return center + Vector3.right * (dir * 0.65f);
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(GetAttackOrigin(), attackRange);
        }
    }
}
