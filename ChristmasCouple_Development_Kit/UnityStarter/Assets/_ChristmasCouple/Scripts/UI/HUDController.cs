using UnityEngine;
using ChristmasCouple.Core;
using ChristmasCouple.Enemies;
using ChristmasCouple.Missions;
using ChristmasCouple.Player;

namespace ChristmasCouple.UI
{
    /// <summary>
    /// HUD en jeu (GDD §10) : barres de vie, objectif, ressources,
    /// indicateurs de vague et de connexion (connexion = étape réseau plus tard).
    /// </summary>
    public sealed class HUDController : MonoBehaviour
    {
        private GUIStyle objectiveStyle;
        private GUIStyle textStyle;
        private GUIStyle barStyle;
        private bool stylesReady;
        private GUIStyle bannerStyle;
        private string bannerText = "";
        private float bannerUntil;

        private void OnEnable()
        {
            if (WaveDirector.Instance != null)
                WaveDirector.Instance.WaveStarted += OnWaveStarted;
        }

        private void OnDisable()
        {
            if (WaveDirector.Instance != null)
                WaveDirector.Instance.WaveStarted -= OnWaveStarted;
        }

        private void OnWaveStarted(int index)
        {
            bannerText = $"VAGUE {index}";
            bannerUntil = Time.time + 2.2f;

            if (AudioService.Instance != null)
                AudioService.Instance.Play("wave", 0.8f);
        }

        private void OnGUI()
        {
            GameManager manager = GameManager.Instance;
            if (manager == null || manager.State == GameState.Menu)
                return;

            EnsureStyles();

            // Bannière de vague.
            if (Time.time < bannerUntil && !string.IsNullOrEmpty(bannerText))
            {
                Color previous = GUI.color;
                GUI.color = new Color(1f, 0.9f, 0.5f, Mathf.Clamp01((bannerUntil - Time.time) * 1.2f));
                GUI.Label(new Rect(0f, Screen.height * 0.32f, Screen.width, 60f), bannerText, bannerStyle);
                GUI.color = previous;
            }

            // Vignette rouge quand le joueur est touché.
            PlayerHealth hurtPlayer = PlayerHealth.Instance;
            if (hurtPlayer != null && Time.time - hurtPlayer.LastHurtAt < 0.55f)
            {
                float alpha = Mathf.Clamp01(1f - (Time.time - hurtPlayer.LastHurtAt) / 0.55f) * 0.33f;
                GUI.color = new Color(0.75f, 0.08f, 0.1f, alpha);
                GUI.DrawTexture(new Rect(0f, 0f, Screen.width, 14f), Texture2D.whiteTexture);
                GUI.DrawTexture(new Rect(0f, Screen.height - 14f, Screen.width, 14f), Texture2D.whiteTexture);
                GUI.DrawTexture(new Rect(0f, 0f, 14f, Screen.height), Texture2D.whiteTexture);
                GUI.DrawTexture(new Rect(Screen.width - 14f, 0f, 14f, Screen.height), Texture2D.whiteTexture);
                GUI.color = Color.white;
            }

            // Objectif courant (centre haut).
            MissionDirector mission = MissionDirector.Instance;
            if (mission != null && !string.IsNullOrEmpty(mission.ObjectiveText))
                GUI.Label(new Rect(0f, 8f, Screen.width, 36f), mission.ObjectiveText, objectiveStyle);

            // Vie et vies restantes (haut gauche).
            PlayerHealth player = PlayerHealth.Instance;
            if (player != null)
            {
                float width = 220f;
                GUI.backgroundColor = new Color(0f, 0f, 0f, 0.45f);
                GUI.Box(new Rect(16f, 16f, width, 18f), "", barStyle);

                GUI.backgroundColor = new Color(0.85f, 0.25f, 0.3f, 0.95f);
                GUI.Box(new Rect(16f, 16f, width * player.Health01, 18f), "", barStyle);

                GUI.backgroundColor = Color.white;
                GUI.Label(new Rect(16f, 38f, width, 22f), $"Vies restantes : {manager.LivesLeft}", textStyle);

                GUIStyle coinsStyle = new GUIStyle(textStyle);
                coinsStyle.fontSize = 18;
                coinsStyle.normal.textColor = new Color(1f, 0.85f, 0.35f);
                GUI.Label(new Rect(16f, 62f, width, 22f), $"Flocons : {ChristmasCouple.Save.SaveRepository.Progression.coins}", coinsStyle);

                if (ChristmasCouple.Core.ComboTracker.Instance != null && ChristmasCouple.Core.ComboTracker.Instance.Multiplier > 1)
                {
                    GUIStyle comboStyle = new GUIStyle(coinsStyle);
                    comboStyle.fontSize = 22;
                    comboStyle.normal.textColor = new Color(1f, 0.6f, 0.25f);
                    GUI.Label(new Rect(16f, 86f, width, 26f), $"COMBO ×{ChristmasCouple.Core.ComboTracker.Instance.Multiplier}", comboStyle);
                }
            }

            // Infos mission (haut droite).
            if (mission != null)
            {
                float x = Screen.width - 280f;
                GUI.Label(new Rect(x, 16f, 264f, 22f),
                    $"Cristaux : {mission.CrystalsCollected}/{mission.CrystalsRequired}", textStyle);

                if (mission.TotalWaves > 0)
                {
                    GUI.Label(new Rect(x, 38f, 264f, 22f),
                        $"Vague : {Mathf.Max(mission.CurrentWave, 0)}/{mission.TotalWaves}", textStyle);
                }

                int enemies = WaveDirector.Instance != null ? WaveDirector.Instance.AliveEnemies : 0;
                GUI.Label(new Rect(x, 60f, 264f, 22f), $"Ennemis : {enemies}", textStyle);
            }

            // Barres de recharge (bas centre).
            PlayerCombat combat = player != null ? player.GetComponent<PlayerCombat>() : null;
            PlayerAbilityController ability = player != null ? player.GetComponent<PlayerAbilityController>() : null;

            float barX = Screen.width * 0.5f - 110f;
            float barY = Screen.height - 40f;

            if (combat != null)
            {
                GUI.backgroundColor = new Color(0f, 0f, 0f, 0.45f);
                GUI.Box(new Rect(barX, barY, 220f, 10f), "", barStyle);

                GUI.backgroundColor = combat.Cooldown01 > 0f
                    ? new Color(0.9f, 0.75f, 0.3f, 0.9f)
                    : new Color(0.5f, 0.85f, 0.95f, 0.9f);
                GUI.Box(new Rect(barX, barY, 220f * (1f - combat.Cooldown01), 10f), "", barStyle);
            }

            if (ability != null)
            {
                GUI.backgroundColor = new Color(0f, 0f, 0f, 0.45f);
                GUI.Box(new Rect(barX, barY - 16f, 220f, 10f), "", barStyle);

                GUI.backgroundColor = new Color(0.45f, 0.85f, 0.95f, 0.9f);
                GUI.Box(new Rect(barX, barY - 16f, 220f * (1f - ability.Cooldown01), 10f), "", barStyle);
            }

            GUI.backgroundColor = Color.white;
        }

        private void EnsureStyles()
        {
            if (stylesReady)
                return;

            objectiveStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 22,
                alignment = TextAnchor.MiddleCenter,
                fontStyle = FontStyle.Bold
            };
            objectiveStyle.normal.textColor = new Color(1f, 0.92f, 0.7f);

            textStyle = new GUIStyle(GUI.skin.label) { fontSize = 16 };
            textStyle.normal.textColor = Color.white;

            barStyle = new GUIStyle(GUI.skin.box);
            barStyle.normal.background = Texture2D.whiteTexture;

            bannerStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 46,
                alignment = TextAnchor.MiddleCenter,
                fontStyle = FontStyle.Bold
            };
            bannerStyle.normal.textColor = Color.white;

            stylesReady = true;
        }
    }
}
