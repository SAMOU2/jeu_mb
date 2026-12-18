using UnityEngine;
using UnityEngine.InputSystem;
using ChristmasCouple.Core;
using ChristmasCouple.Save;

namespace ChristmasCouple.UI
{
    /// <summary>
    /// Écrans principaux (GDD §10) : menu principal, pause, résultats.
    /// Flux : Menu → Playing → Paused / Results (TDD §4).
    /// </summary>
    public sealed class GameUIFlow : MonoBehaviour
    {
        private GameBootstrap bootstrap;
        private GUIStyle titleStyle;
        private GUIStyle subtitleStyle;
        private GUIStyle panelStyle;
        private GUIStyle buttonStyle;
        private bool stylesReady;

        public void SetBootstrap(GameBootstrap gameBootstrap)
        {
            bootstrap = gameBootstrap;
        }

        private void Update()
        {
            if (PerkSystem.Instance != null && PerkSystem.Instance.Choosing)
                return;

            Keyboard keyboard = Keyboard.current;
            if (keyboard == null)
                return;

            if (!keyboard.escapeKey.wasPressedThisFrame)
                return;

            GameManager manager = GameManager.Instance;
            if (manager == null)
                return;

            if (manager.State == GameState.Playing)
                manager.Pause();
            else if (manager.State == GameState.Paused)
                manager.Resume();
        }

        private void OnGUI()
        {
            GameManager manager = GameManager.Instance;
            if (manager == null)
                return;

            EnsureStyles();

            switch (manager.State)
            {
                case GameState.Menu:
                    DrawMenu();
                    break;
                case GameState.Paused:
                    DrawPause();
                    break;
                case GameState.Results:
                    DrawResults(manager);
                    break;
            }
        }

        private void DrawMenu()
        {
            Rect panel = CenteredPanel(420f, 330f);
            DrawPanel(panel);

            GUILayout.BeginArea(new Rect(panel.x + 30f, panel.y + 24f, panel.width - 60f, panel.height - 48f));

            GUILayout.Label("Christmas Couple", titleStyle);
            GUILayout.Space(6f);
            GUILayout.Label("Construisez votre petit monde de Noël,\ndéfendez-le ensemble.", subtitleStyle);
            GUILayout.Space(18f);

            if (GUILayout.Button("Jouer la mission 1", buttonStyle, GUILayout.Height(52f)))
            {
                if (bootstrap != null)
                    bootstrap.StartMission();
            }

            GUILayout.Space(10f);

            ProgressionData progression = SaveRepository.Progression;
            GUILayout.Label(
                $"Étoiles : {progression.stars}   •   Flocons : {progression.coins}   •   Missions : {progression.missionsCompleted}",
                subtitleStyle);

            GUILayout.Space(14f);

            if (GUILayout.Button("Quitter", buttonStyle, GUILayout.Height(42f)))
                Application.Quit();

            GUILayout.EndArea();
        }

        private void DrawPause()
        {
            Rect panel = CenteredPanel(360f, 400f);
            DrawPanel(panel);

            GUILayout.BeginArea(new Rect(panel.x + 30f, panel.y + 24f, panel.width - 60f, panel.height - 48f));

            GUILayout.Label("Pause", titleStyle);
            GUILayout.Space(18f);

            if (GUILayout.Button("Reprendre", buttonStyle, GUILayout.Height(48f)))
            {
                ChristmasCouple.Save.SaveRepository.Save();
                GameManager.Instance.Resume();
            }

            GUILayout.Space(8f);

            if (GUILayout.Button("Recommencer la mission", buttonStyle, GUILayout.Height(48f)))
            {
                if (bootstrap != null)
                    bootstrap.StartMission();
            }

            GUILayout.Space(10f);

            GUILayout.Label($"Sensibilité souris : {ChristmasCouple.Core.GameSettings.MouseSensitivity:0.0}", subtitleStyle);
            ChristmasCouple.Core.GameSettings.MouseSensitivity =
                GUILayout.HorizontalSlider(ChristmasCouple.Core.GameSettings.MouseSensitivity, 0.2f, 3f, GUILayout.Height(22f));

            GUILayout.Space(6f);

            GUILayout.Label($"Volume : {ChristmasCouple.Core.GameSettings.Volume * 100f:0} %", subtitleStyle);
            ChristmasCouple.Core.GameSettings.Volume =
                GUILayout.HorizontalSlider(ChristmasCouple.Core.GameSettings.Volume, 0f, 1f, GUILayout.Height(22f));

            GUILayout.Space(8f);

            if (GUILayout.Button("Menu principal", buttonStyle, GUILayout.Height(48f)))
            {
                if (bootstrap != null)
                    bootstrap.ReturnToMenu();
            }

            GUILayout.EndArea();
        }

        private void DrawResults(GameManager manager)
        {
            Rect panel = CenteredPanel(420f, 300f);
            DrawPanel(panel);

            GUILayout.BeginArea(new Rect(panel.x + 30f, panel.y + 24f, panel.width - 60f, panel.height - 48f));

            GUILayout.Label(manager.MissionVictory ? "Mission accomplie !" : "Défaite…", titleStyle);
            GUILayout.Space(10f);

            if (manager.MissionVictory)
            {
                string stars = new string('*', manager.Stars) + new string('·', 3 - manager.Stars);
                GUILayout.Label($"Étoiles : {stars}", subtitleStyle);
                GUILayout.Label($"Flocons gagnés : {manager.Coins}", subtitleStyle);
            }
            else
            {
                GUILayout.Label("Le sapin vous attend. Réessayez ensemble !", subtitleStyle);
            }

            GUILayout.Space(18f);

            if (GUILayout.Button("Rejouer", buttonStyle, GUILayout.Height(48f)))
            {
                if (bootstrap != null)
                    bootstrap.StartMission();
            }

            GUILayout.Space(8f);

            if (GUILayout.Button("Menu principal", buttonStyle, GUILayout.Height(48f)))
            {
                if (bootstrap != null)
                    bootstrap.ReturnToMenu();
            }

            GUILayout.EndArea();
        }

        private static Rect CenteredPanel(float width, float height)
        {
            return new Rect(
                (Screen.width - width) * 0.5f,
                (Screen.height - height) * 0.5f,
                width,
                height);
        }

        private void DrawPanel(Rect panel)
        {
            GUI.backgroundColor = new Color(0.06f, 0.12f, 0.22f, 0.92f);
            GUI.Box(panel, "", panelStyle);
            GUI.backgroundColor = Color.white;
        }

        private void EnsureStyles()
        {
            if (stylesReady)
                return;

            titleStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 30,
                alignment = TextAnchor.MiddleCenter,
                fontStyle = FontStyle.Bold
            };
            titleStyle.normal.textColor = new Color(1f, 0.85f, 0.45f);

            subtitleStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 16,
                alignment = TextAnchor.MiddleCenter,
                wordWrap = true
            };
            subtitleStyle.normal.textColor = new Color(0.92f, 0.95f, 1f);

            panelStyle = new GUIStyle(GUI.skin.box);
            panelStyle.normal.background = Texture2D.whiteTexture;

            buttonStyle = new GUIStyle(GUI.skin.button) { fontSize = 18 };

            stylesReady = true;
        }
    }
}
