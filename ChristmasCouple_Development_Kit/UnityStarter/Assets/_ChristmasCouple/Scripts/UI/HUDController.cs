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

        private void OnGUI()
        {
            GameManager manager = GameManager.Instance;
            if (manager == null || manager.State == GameState.Menu)
                return;

            EnsureStyles();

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

            stylesReady = true;
        }
    }
}
