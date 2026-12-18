using UnityEngine;
using ChristmasCouple.Core;

#pragma warning disable UAL0010, UAL0013 // Gestion manuelle du lifecycle statique.

namespace ChristmasCouple.Combat
{
    /// <summary>
    /// Boule de neige / projectile. Détection d'impact par OverlapSphere
    /// (pas de dégâts entre alliés, pas de dégâts aux alliés de l'attaquant).
    /// </summary>
    public sealed class Projectile : MonoBehaviour
    {
        [SerializeField, Min(0.05f)] private float hitRadius = 0.45f;

        private static readonly Collider[] OverlapBuffer = new Collider[8];

        private Faction faction;
        private float damage;
        private float speed;
        private Vector3 direction;
        private GameObject sourcePrefab;
        private float deathTime;
        private bool launched;

        public void Launch(Faction firedBy, float amount, Vector3 dir, float projectileSpeed, float life, GameObject prefab)
        {
            faction = firedBy;
            damage = amount;
            direction = dir.sqrMagnitude > 0.001f ? dir.normalized : Vector3.forward;
            speed = projectileSpeed;
            sourcePrefab = prefab;
            deathTime = Time.time + life;
            launched = true;

            transform.rotation = Quaternion.LookRotation(direction);
        }

        private void Update()
        {
            if (!launched)
                return;

            transform.position += direction * (speed * Time.deltaTime);

            int hits = Physics.OverlapSphereNonAlloc(transform.position, hitRadius, OverlapBuffer);
            for (int i = 0; i < hits; i++)
            {
                IDamageable damageable = OverlapBuffer[i].GetComponentInParent<IDamageable>();
                if (damageable == null || !damageable.IsAlive)
                    continue;

                if (damageable.Team == faction)
                    continue;

                if (AudioService.Instance != null)
                    AudioService.Instance.Play("hit", 0.8f);

                ImpactFX.Burst(transform.position, MaterialFactory.MagicCyan, 8, 0.12f);

                damageable.TakeDamage(new DamageInfo(damage, faction, transform.position, gameObject));
                Despawn();
                return;
            }

            if (Time.time >= deathTime)
                Despawn();
        }

        private void Despawn()
        {
            launched = false;

            if (ObjectPool.Instance != null && sourcePrefab != null)
                ObjectPool.Instance.Release(sourcePrefab, gameObject);
            else
                Destroy(gameObject);
        }
    }
}
