using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ChristmasCouple.Combat;

#pragma warning disable UAL0010, UAL0013 // Gestion manuelle du lifecycle statique.

namespace ChristmasCouple.Enemies
{
    /// <summary>
    /// Santé des ennemis. Registre statique pour le comptage de vagues
    /// et le nettoyage de mission (ennemis poolés plus tard — voir DEV_STATUS).
    /// </summary>
    public sealed class EnemyHealth : MonoBehaviour, IDamageable
    {
        public static readonly List<EnemyHealth> Active = new List<EnemyHealth>();

        [SerializeField, Min(1f)] private float maxHealth = 30f;

        private float health;
        private bool dead;
        private bool flashing;

        public Faction Team => Faction.Enemy;
        public bool IsAlive => health > 0f && !dead;
        public float Health01 => maxHealth > 0f ? Mathf.Clamp01(health / maxHealth) : 0f;
        public float MaxHealth => maxHealth;

        public event Action<EnemyHealth> Died;

        private void OnEnable()
        {
            Active.Add(this);
        }

        private void OnDisable()
        {
            Active.Remove(this);
        }

        public void Configure(float maxHp)
        {
            maxHealth = maxHp;
            health = maxHp;
            dead = false;
        }

        public void TakeDamage(in DamageInfo damage)
        {
            if (!IsAlive || damage.Source != Faction.Player)
                return;

            ChristmasCouple.UI.WorldSpaceHUD.ShowDamage(transform.position + Vector3.up * 1.8f, damage.Amount, damage.Amount >= 30f);

            if (!flashing)
                StartCoroutine(FlashRoutine());

            health = Mathf.Max(0f, health - damage.Amount);

            if (health <= 0f)
                StartCoroutine(DeathRoutine());
        }

        private IEnumerator DeathRoutine()
        {
            dead = true;
            Died?.Invoke(this);

            if (ChristmasCouple.Core.AudioService.Instance != null)
                ChristmasCouple.Core.AudioService.Instance.Play("death", 0.7f);

            ChristmasCouple.Core.ImpactFX.Burst(transform.position + Vector3.up, ChristmasCouple.Core.MaterialFactory.WarmGold, 16, 0.18f);
            ChristmasCouple.Core.CoinPickup.Drop(transform.position, UnityEngine.Random.Range(1, 4));

            if (maxHealth >= 200f)
            {
                ChristmasCouple.Core.CoinPickup.DropValuable(transform.position, 25);
                ChristmasCouple.Core.HitStop.SlowMotion(1.4f, 0.25f);
            }

            if (ChristmasCouple.Core.ComboTracker.Instance != null)
                ChristmasCouple.Core.ComboTracker.Instance.RegisterKill();

            // Petite chute d'échelle avant suppression.
            float t = 0f;
            Vector3 startScale = transform.localScale;
            while (t < 0.35f)
            {
                t += Time.deltaTime;
                transform.localScale = Vector3.Lerp(startScale, startScale * 0.1f, t / 0.35f);
                yield return null;
            }

            Destroy(gameObject);
        }

        private IEnumerator FlashRoutine()
        {
            flashing = true;

            Renderer[] renderers = GetComponentsInChildren<Renderer>();
            Color[] originals = new Color[renderers.Length];

            for (int i = 0; i < renderers.Length; i++)
            {
                originals[i] = renderers[i].material.color;
                renderers[i].material.color = Color.white;
            }

            yield return new WaitForSeconds(0.06f);

            for (int i = 0; i < renderers.Length; i++)
            {
                if (renderers[i] != null)
                    renderers[i].material.color = originals[i];
            }

            flashing = false;
        }

        public static void ClearAll()
        {
            for (int i = Active.Count - 1; i >= 0; i--)
            {
                if (Active[i] != null)
                    Destroy(Active[i].gameObject);
            }

            Active.Clear();
        }
    }
}
