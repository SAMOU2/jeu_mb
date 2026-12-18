using System.Collections;
using UnityEngine;
using ChristmasCouple.Combat;
using ChristmasCouple.Core;
using ChristmasCouple.Enemies;

namespace ChristmasCouple.Player
{
    /// <summary>
    /// Compétence spéciale « Nova de givre » (GDD §6) :
    /// dégâts de zone + ralentissement des ennemis proches.
    /// </summary>
    public sealed class PlayerAbilityController : MonoBehaviour
    {
        [SerializeField, Min(0f)] private float cooldownDuration = 10f;
        [SerializeField, Min(0f)] private float radius = 5f;
        [SerializeField, Min(0f)] private float damage = 30f;
        [SerializeField, Range(0.05f, 1f)] private float slowMultiplier = 0.35f;
        [SerializeField, Min(0f)] private float slowDuration = 3f;

        private PlayerInputRouter input;
        private readonly CooldownController cooldown = new CooldownController();

        public float Cooldown01 => cooldown.IsReady ? 0f : cooldown.Remaining01(cooldownDuration);

        private void Awake()
        {
            input = GetComponent<PlayerInputRouter>();
        }

        private void Update()
        {
            if (input != null && input.AbilityPressed && cooldown.IsReady)
                Cast();
        }

        private void Cast()
        {
            cooldown.Start(cooldownDuration * Perks.AbilityCooldownMultiplier);
            StartCoroutine(VisualPulse());

            if (AudioService.Instance != null)
                AudioService.Instance.Play("nova", 0.9f);

            ChristmasCouple.CameraSystem.ThirdPersonCamera.Shake(0.22f, 0.3f);

            for (int i = EnemyHealth.Active.Count - 1; i >= 0; i--)
            {
                EnemyHealth enemy = EnemyHealth.Active[i];
                if (enemy == null || !enemy.IsAlive)
                    continue;

                if ((enemy.transform.position - transform.position).sqrMagnitude > radius * radius)
                    continue;

                enemy.TakeDamage(new DamageInfo(damage, Faction.Player, enemy.transform.position, gameObject));

                EnemyBrain brain = enemy.GetComponent<EnemyBrain>();
                if (brain != null)
                    brain.ApplySlow(slowMultiplier, slowDuration);
            }
        }

        private IEnumerator VisualPulse()
        {
            GameObject pulse = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            Object.Destroy(pulse.GetComponent<Collider>());
            pulse.transform.position = transform.position + Vector3.up * 0.5f;
            pulse.transform.localScale = Vector3.one * 0.5f;

            Renderer renderer = pulse.GetComponent<Renderer>();
            if (renderer != null)
                renderer.sharedMaterial = MaterialFactory.Create(
                    MaterialFactory.MagicCyan, 0.8f, MaterialFactory.MagicCyan);

            float duration = 0.45f;
            float t = 0f;
            while (t < duration)
            {
                t += Time.deltaTime;
                float scale = Mathf.Lerp(0.5f, radius * 2f, t / duration);
                pulse.transform.localScale = Vector3.one * scale;
                yield return null;
            }

            Object.Destroy(pulse);
        }
    }
}
