using System;
using System.Collections;
using UnityEngine;
using ChristmasCouple.Combat;
using ChristmasCouple.Core;

#pragma warning disable UAL0010, UAL0013 // Gestion manuelle du lifecycle statique.

namespace ChristmasCouple.Player
{
    /// <summary>
    /// Santé du joueur. Pas de dégâts entre joueurs : seuls les ennemis blessent.
    /// Réapparition après un délai tant qu'il reste des vies (GDD : accessibilité).
    /// </summary>
    public sealed class PlayerHealth : MonoBehaviour, IDamageable
    {
        public static PlayerHealth Instance { get; private set; }

        [SerializeField, Min(1f)] private float maxHealth = 100f;
        [SerializeField, Min(0f)] private float respawnDelay = 4f;

        private float health;
        private Vector3 spawnPosition;
        private bool respawning;
        private float lastHurtAt = -9f;

        public Faction Team => Faction.Player;
        public bool IsAlive => health > 0f;
        public float Health01 => maxHealth > 0f ? Mathf.Clamp01(health / maxHealth) : 0f;
        public float CurrentHealth => health;
        public float MaxHealth => maxHealth;

        /// <summary>Invulnérabilité temporaire (esquive).</summary>
        public bool Invulnerable { get; set; }

        /// <summary>Horodatage du dernier dégât (vignette HUD).</summary>
        public float LastHurtAt => lastHurtAt;

        public event Action<float> HealthChanged;

        private void Awake()
        {
            Instance = this;
            health = maxHealth;
            spawnPosition = transform.position;
        }

        public void TakeDamage(in DamageInfo damage)
        {
            if (!IsAlive || respawning || Invulnerable || damage.Source != Faction.Enemy)
                return;

            health = Mathf.Max(0f, health - damage.Amount);
            lastHurtAt = Time.time;
            HealthChanged?.Invoke(Health01);

            if (AudioService.Instance != null)
                AudioService.Instance.Play("hurt", 0.9f);

            ChristmasCouple.UI.WorldSpaceHUD.ShowDamage(transform.position + Vector3.up * 2f, damage.Amount, false);
            ImpactFX.Burst(transform.position + Vector3.up, new Color(1f, 0.35f, 0.3f), 10, 0.14f);

            PlayerAnimator animator = GetComponent<PlayerAnimator>();
            if (animator != null)
                animator.PlayHit();

            if (health <= 0f)
                StartCoroutine(DeathRoutine());
        }

        /// <summary>Augmente la vie maximale (perk « Vitalité ») et soigne d'autant.</summary>
        public void AddMaxHealth(float amount)
        {
            maxHealth += amount;
            health = Mathf.Min(maxHealth, health + amount);
            HealthChanged?.Invoke(Health01);
        }

        public void Heal(float amount)
        {
            if (!IsAlive)
                return;

            health = Mathf.Min(maxHealth, health + amount);
            HealthChanged?.Invoke(Health01);
        }

        public void ResetToSpawn()
        {
            StopAllCoroutines();
            respawning = false;
            health = maxHealth;
            HealthChanged?.Invoke(Health01);

            PlayerMotor motor = GetComponent<PlayerMotor>();
            if (motor != null)
                motor.Teleport(spawnPosition);
        }

        private IEnumerator DeathRoutine()
        {
            respawning = true;

            GameManager manager = GameManager.Instance;
            if (manager != null)
                manager.RegisterDeath();

            if (manager != null && manager.LivesLeft <= 0)
            {
                manager.Defeat();
                yield break;
            }

            yield return new WaitForSeconds(respawnDelay);

            respawning = false;
            health = maxHealth;
            HealthChanged?.Invoke(Health01);

            PlayerMotor motor = GetComponent<PlayerMotor>();
            if (motor != null)
                motor.Teleport(spawnPosition);
        }
    }
}
