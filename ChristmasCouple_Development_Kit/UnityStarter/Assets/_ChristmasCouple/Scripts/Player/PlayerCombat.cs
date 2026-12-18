using UnityEngine;
using ChristmasCouple.Combat;
using ChristmasCouple.Core;
using ChristmasCouple.Enemies;

namespace ChristmasCouple.Player
{
    /// <summary>
    /// Lancer de boules de neige (GDD §6). Tap = tir rapide,
    /// maintien = tir chargé. Visée douce vers l'ennemi le plus proche.
    /// </summary>
    public sealed class PlayerCombat : MonoBehaviour
    {
        [Header("Tir")]
        [SerializeField, Min(0f)] private float damage = 12f;
        [SerializeField, Min(0f)] private float projectileSpeed = 14f;
        [SerializeField, Min(0f)] private float fireCooldown = 0.55f;

        [Header("Tir chargé")]
        [SerializeField, Min(0.1f)] private float chargeDuration = 1f;
        [SerializeField, Min(1f)] private float maxChargeMultiplier = 2.2f;

        [Header("Visée douce")]
        [SerializeField, Min(0f)] private float aimRange = 30f;
        [SerializeField, Range(5f, 60f)] private float aimConeAngle = 35f;

        private PlayerInputRouter input;
        private readonly CooldownController cooldown = new CooldownController();
        private float chargeTime;
        private GameObject projectilePrefab;

        public float Charge01 => Mathf.Clamp01(chargeTime / chargeDuration);
        public float Cooldown01 => cooldown.IsReady ? 0f : cooldown.Remaining01(fireCooldown);

        public void SetProjectilePrefab(GameObject prefab)
        {
            projectilePrefab = prefab;
        }

        private void Awake()
        {
            input = GetComponent<PlayerInputRouter>();
        }

        private void Update()
        {
            if (input == null)
                return;

            if (input.AttackHeld)
                chargeTime += Time.deltaTime;
            else
                chargeTime = 0f;

            if (input.AttackPressed && cooldown.IsReady)
            {
                Fire(1f);
            }
            else if (input.AttackHeld && chargeTime >= chargeDuration && cooldown.IsReady)
            {
                Fire(maxChargeMultiplier);
                chargeTime = 0f;
            }
        }

        private void Fire(float multiplier)
        {
            cooldown.Start(fireCooldown / Perks.FireRateMultiplier);

            if (AudioService.Instance != null)
                AudioService.Instance.Play("throw", 0.7f);

            if (multiplier > 1f)
            {
                ChristmasCouple.CameraSystem.ThirdPersonCamera.Shake(0.14f, 0.18f);
                ChristmasCouple.CameraSystem.ThirdPersonCamera.KickFOV(6f);
            }

            if (projectilePrefab == null || ObjectPool.Instance == null)
                return;

            Transform cam = Camera.main != null ? Camera.main.transform : transform;
            Vector3 origin = transform.position + Vector3.up * 1.2f + transform.forward * 0.6f;
            Vector3 direction = cam.forward;

            // Visée douce : verrouillage sur l'ennemi le plus proche dans un cône.
            EnemyHealth target = FindAimTarget(origin, direction);
            if (target != null)
                direction = (target.transform.position + Vector3.up * 1f - origin).normalized;

            GameObject projectile = ObjectPool.Instance.Get(projectilePrefab);
            projectile.transform.position = origin;

            Projectile ball = projectile.GetComponent<Projectile>();
            if (ball != null)
                ball.Launch(Faction.Player, damage * multiplier * Perks.DamageMultiplier, direction, projectileSpeed, 3f, projectilePrefab);
        }

        private EnemyHealth FindAimTarget(Vector3 origin, Vector3 direction)
        {
            EnemyHealth best = null;
            float bestSqr = aimRange * aimRange;

            for (int i = 0; i < EnemyHealth.Active.Count; i++)
            {
                EnemyHealth enemy = EnemyHealth.Active[i];
                if (enemy == null || !enemy.IsAlive)
                    continue;

                Vector3 toEnemy = enemy.transform.position + Vector3.up * 1f - origin;
                if (toEnemy.sqrMagnitude > bestSqr)
                    continue;

                if (Vector3.Angle(direction, toEnemy) > aimConeAngle)
                    continue;

                bestSqr = toEnemy.sqrMagnitude;
                best = enemy;
            }

            return best;
        }
    }
}
