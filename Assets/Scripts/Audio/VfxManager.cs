using TamQuoc.Core;
using UnityEngine;

namespace TamQuoc.Audio
{
    public class VfxManager : MonoBehaviour
    {
        [Header("Particle Prefabs")]
        [SerializeField] private ParticleSystem coinVfxPrefab;
        [SerializeField] private ParticleSystem attackVfxPrefab;
        [SerializeField] private ParticleSystem hitEnemyVfxPrefab;
        [SerializeField] private ParticleSystem playerHurtVfxPrefab;
        [SerializeField] private ParticleSystem healVfxPrefab;

        private Material particleMaterial;

        private void Awake()
        {
            Shader shader = Shader.Find("Universal Render Pipeline/2D/Sprite-Unlit-Default");
            if (shader == null)
            {
                shader = Shader.Find("Sprites/Default");
            }

            if (shader != null)
            {
                particleMaterial = new Material(shader);
            }
        }

        private void OnDestroy()
        {
            if (particleMaterial != null)
            {
                Destroy(particleMaterial);
            }
        }

        private void OnEnable()
        {
            GameEvents.CoinCollected += HandleCoinCollected;
            GameEvents.PlayerAttacked += HandlePlayerAttacked;
            GameEvents.EnemyKilled += HandleEnemyKilled;
            GameEvents.PlayerDamaged += HandlePlayerDamaged;
            GameEvents.PlayerHealed += HandlePlayerHealed;
        }

        private void OnDisable()
        {
            GameEvents.CoinCollected -= HandleCoinCollected;
            GameEvents.PlayerAttacked -= HandlePlayerAttacked;
            GameEvents.EnemyKilled -= HandleEnemyKilled;
            GameEvents.PlayerDamaged -= HandlePlayerDamaged;
            GameEvents.PlayerHealed -= HandlePlayerHealed;
        }

        private void HandleCoinCollected(int _, Vector3 pos) => SpawnEffect(coinVfxPrefab, pos, new Color(1f, 0.85f, 0.2f), 14, 3.2f);
        private void HandlePlayerAttacked(Vector3 pos) => SpawnEffect(attackVfxPrefab, pos, new Color(0.8f, 0.95f, 1f), 10, 4.2f);
        private void HandleEnemyKilled(Vector3 pos) => SpawnEffect(hitEnemyVfxPrefab, pos, new Color(1f, 0.28f, 0.18f), 20, 4.8f);
        private void HandlePlayerDamaged(Vector3 pos) => SpawnEffect(playerHurtVfxPrefab, pos, new Color(0.95f, 0.1f, 0.25f), 16, 4.0f);
        private void HandlePlayerHealed(Vector3 pos) => SpawnEffect(healVfxPrefab, pos, new Color(0.3f, 1f, 0.55f), 14, 3.0f);

        private void SpawnEffect(ParticleSystem prefab, Vector3 position, Color color, int count, float speed)
        {
            if (prefab != null)
            {
                ParticleSystem instance = Instantiate(prefab, position, Quaternion.identity);
                Destroy(instance.gameObject, 2f);
                return;
            }

            CreateBurst(position, color, count, speed);
        }

        private void CreateBurst(Vector3 position, Color color, int count, float speed)
        {
            GameObject vfxObj = new GameObject("VFX_Burst");
            vfxObj.transform.position = position;

            ParticleSystem ps = vfxObj.AddComponent<ParticleSystem>();
            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

            ParticleSystem.MainModule main = ps.main;
            main.duration = 0.45f;
            main.loop = false;
            main.startLifetime = new ParticleSystem.MinMaxCurve(0.2f, 0.42f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(speed * 0.45f, speed);
            main.startSize = new ParticleSystem.MinMaxCurve(0.08f, 0.18f);
            main.startColor = color;
            main.gravityModifier = 0.7f;
            main.simulationSpace = ParticleSystemSimulationSpace.World;

            ParticleSystem.EmissionModule emission = ps.emission;
            emission.enabled = true;
            emission.rateOverTime = 0f;
            emission.SetBursts(new[] { new ParticleSystem.Burst(0f, (short)count) });

            ParticleSystem.ShapeModule shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Circle;
            shape.radius = 0.15f;

            ParticleSystemRenderer renderer = vfxObj.GetComponent<ParticleSystemRenderer>();
            if (particleMaterial != null)
            {
                renderer.sharedMaterial = particleMaterial;
            }
            renderer.sortingOrder = 25;

            ps.Play();
            Destroy(vfxObj, 1f);
        }
    }
}
