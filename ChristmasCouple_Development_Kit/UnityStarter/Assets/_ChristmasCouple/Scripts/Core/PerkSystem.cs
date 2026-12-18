using System.Collections;
using System.Collections.Generic;
using UnityEngine;

#pragma warning disable UAL0010, UAL0013 // Gestion manuelle du lifecycle statique.

namespace ChristmasCouple.Core
{
    /// <summary>Modificateurs de perks, lus par les systèmes de gameplay.</summary>
    public static class Perks
    {
        public static float DamageMultiplier = 1f;
        public static float FireRateMultiplier = 1f;
        public static float SpeedMultiplier = 1f;
        public static float AbilityCooldownMultiplier = 1f;
        public static float MagnetBonus;
        public static int ChoicesMade;

        /// <summary>Réinitialise les perks (nouvelle mission).</summary>
        public static void Reset()
        {
            DamageMultiplier = 1f;
            FireRateMultiplier = 1f;
            SpeedMultiplier = 1f;
            AbilityCooldownMultiplier = 1f;
            MagnetBonus = 0f;
            ChoicesMade = 0;
        }
    }

    /// <summary>
    /// Choix de perk entre les vagues (esprit roguelite, GDD §6) :
    /// le temps s'arrête, trois cartes sont proposées, le joueur en choisit une.
    /// </summary>
    public sealed class PerkSystem : MonoBehaviour
    {
        public static PerkSystem Instance { get; private set; }

        private struct Perk
        {
            public string title;
            public string description;
            public System.Action apply;

            public Perk(string title, string description, System.Action apply)
            {
                this.title = title;
                this.description = description;
                this.apply = apply;
            }
        }

        private readonly List<Perk> catalog = new List<Perk>();
        private readonly List<Perk> offered = new List<Perk>();

        private GUIStyle titleStyle;
        private GUIStyle descStyle;
        private GUIStyle cardStyle;
        private bool stylesReady;
        private bool choosing;

        /// <summary>Vrai pendant le choix (le jeu est gelé).</summary>
        public bool Choosing => choosing;

        public static void Create()
        {
            GameObject go = new GameObject("PerkSystem");
            go.AddComponent<PerkSystem>();
        }

        private void Awake()
        {
            Instance = this;

            catalog.Add(new Perk("Puissance de givre", "+25 % de dégâts",
                () => Perks.DamageMultiplier *= 1.25f));

            catalog.Add(new Perk("Jambes légères", "+18 % de vitesse de déplacement",
                () => Perks.SpeedMultiplier *= 1.18f));

            catalog.Add(new Perk("Vitalité", "+35 PV maximum (et soin)",
                () =>
                {
                    ChristmasCouple.Player.PlayerHealth player = ChristmasCouple.Player.PlayerHealth.Instance;
                    if (player != null)
                        player.AddMaxHealth(35f);
                }));

            catalog.Add(new Perk("Cadence de tir", "+25 % de cadence de lancer",
                () => Perks.FireRateMultiplier *= 1.25f));

            catalog.Add(new Perk("Aimant à flocons", "+2,5 m de magnétisme",
                () => Perks.MagnetBonus += 2.5f));

            catalog.Add(new Perk("Maîtrise de la nova", "-20 % de recharge de nova",
                () => Perks.AbilityCooldownMultiplier *= 0.8f));

            catalog.Add(new Perk("Second souffle", "Soins complets",
                () =>
                {
                    ChristmasCouple.Player.PlayerHealth player = ChristmasCouple.Player.PlayerHealth.Instance;
                    if (player != null)
                        player.Heal(9999f);
                }));
        }

        /// <summary>Gèle le jeu et attend que le joueur clique sur une carte.</summary>
        public IEnumerator ChoosePerk()
        {
            if (catalog.Count == 0)
                yield break;

            choosing = true;
            offered.Clear();

            List<Perk> pool = new List<Perk>(catalog);
            for (int i = 0; i < 3 && pool.Count > 0; i++)
            {
                int index = Random.Range(0, pool.Count);
                offered.Add(pool[index]);
                pool.RemoveAt(index);
            }

            Time.timeScale = 0f;

            while (choosing)
                yield return null;

            Time.timeScale = 1f;
        }

        private void OnGUI()
        {
            if (!choosing)
                return;

            EnsureStyles();

            GUI.color = new Color(0f, 0f, 0f, 0.72f);
            GUI.DrawTexture(new Rect(0f, 0f, Screen.width, Screen.height), Texture2D.whiteTexture);
            GUI.color = Color.white;

            GUI.Label(new Rect(0f, Screen.height * 0.15f, Screen.width, 54f),
                "✨ Choisissez une amélioration ✨", titleStyle);

            float cardWidth = Mathf.Min(300f, (Screen.width - 100f) / 3f);
            float totalWidth = cardWidth * 3f + 40f;
            float x = (Screen.width - totalWidth) * 0.5f;
            float y = Screen.height * 0.33f;

            for (int i = 0; i < offered.Count; i++)
            {
                Perk perk = offered[i];
                Rect card = new Rect(x + i * (cardWidth + 20f), y, cardWidth, 180f);

                GUI.backgroundColor = new Color(0.12f, 0.16f, 0.3f, 0.96f);
                GUI.Box(card, "", cardStyle);
                GUI.backgroundColor = Color.white;

                GUI.Label(new Rect(card.x + 10f, card.y + 16f, card.width - 20f, 40f), perk.title, titleStyle);
                GUI.Label(new Rect(card.x + 12f, card.y + 62f, card.width - 24f, 56f), perk.description, descStyle);

                if (GUI.Button(new Rect(card.x + 18f, card.y + 126f, card.width - 36f, 40f), "Choisir"))
                {
                    perk.apply();
                    Perks.ChoicesMade++;
                    choosing = false;

                    if (AudioService.Instance != null)
                        AudioService.Instance.Play("pickup", 0.8f);
                }
            }
        }

        private void EnsureStyles()
        {
            if (stylesReady)
                return;

            titleStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 26,
                alignment = TextAnchor.MiddleCenter,
                fontStyle = FontStyle.Bold
            };
            titleStyle.normal.textColor = Color.white;

            descStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 15,
                alignment = TextAnchor.MiddleCenter
            };
            descStyle.normal.textColor = new Color(1f, 1f, 1f, 0.88f);

            cardStyle = new GUIStyle(GUI.skin.box);
            cardStyle.normal.background = Texture2D.whiteTexture;

            stylesReady = true;
        }
    }
}
