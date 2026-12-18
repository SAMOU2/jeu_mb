using UnityEngine;
using UnityEngine.InputSystem;
using ChristmasCouple.Core;
using ChristmasCouple.Save;

namespace ChristmasCouple.UI
{
    /// <summary>
    /// Écrans principaux (GDD §10) : menu principal, salon de jeu, pause, récompenses.
    /// Fond d'écran chargé depuis Resources (repli couleur propre si absent).
    /// </summary>
    public sealed class GameUIFlow : MonoBehaviour
    {
        private GameBootstrap bootstrap;
        private bool showLobby;
        private string notice = "";
        private float noticeUntil;

        private Texture2D menuBackground;
        private Texture2D lobbyBackground;
        private Texture2D rewardsBackground;
        private Texture2D portraitArtisane;
        private Texture2D portraitGardien;
        private bool texturesLoaded;

        private GUIStyle bigTitleStyle;
        private GUIStyle titleStyle;
        private GUIStyle subtitleStyle;
        private GUIStyle panelStyle;
        private GUIStyle buttonStyle;
        private GUIStyle chipStyle;
        private bool stylesReady;

        public void SetBootstrap(GameBootstrap gameBootstrap)
        {
            bootstrap = gameBootstrap;
        }

        private void LoadTextures()
        {
            if (texturesLoaded)
                return;

            texturesLoaded = true;
            menuBackground = Resources.Load<Texture2D>("ui_menu_background");
            lobbyBackground = Resources.Load<Texture2D>("ui_lobby_background");
            rewardsBackground = Resources.Load<Texture2D>("ui_rewards_background");
            portraitArtisane = Resources.Load<Texture2D>("portrait_artisane");
            portraitGardien = Resources.Load<Texture2D>("portrait_gardien");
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
            else if (manager.State == GameState.Menu && showLobby)
                showLobby = false;
        }

        private void OnGUI()
        {
            GameManager manager = GameManager.Instance;
            if (manager == null)
                return;

            LoadTextures();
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

        // ------------------------------------------------------------------
        // Écran 1 — Menu principal
        // ------------------------------------------------------------------
        private void DrawMenu()
        {
            DrawBackground(menuBackground, new Color(0.05f, 0.1f, 0.28f));

            if (showLobby)
            {
                DrawLobby();
                return;
            }

            float w = Screen.width;
            float h = Screen.height;

            GUI.Label(new Rect(0f, h * 0.10f, w, 74f), "CHRISTMAS COUPLE", bigTitleStyle);
            GUI.Label(new Rect(0f, h * 0.10f + 78f, w, 30f), "Construisez votre petit monde de Noël, défendez-le ensemble.", subtitleStyle);

            DrawCurrencyChips();

            // Grand bouton JOUER.
            Rect play = new Rect(w * 0.5f - 130f, h * 0.52f, 260f, 74f);
            if (BigButton(play, "▶  JOUER", new Color(0.2f, 0.62f, 0.35f)))
                showLobby = true;

            // Rangée de boutons décoratifs (fonctionnalités à venir).
            float size = 78f;
            float gap = 18f;
            string[] icons = { "🎁", "🏆", "⚙️", "👥" };
            string[] labels = { "Boutique", "Classement", "Options", "Communauté" };
            float total = icons.Length * size + (icons.Length - 1) * gap;
            float startX = (w - total) * 0.5f;

            for (int i = 0; i < icons.Length; i++)
            {
                Rect cell = new Rect(startX + i * (size + gap), h * 0.72f, size, size);
                GUI.backgroundColor = new Color(0.1f, 0.18f, 0.38f, 0.85f);
                GUI.Box(cell, "", panelStyle);
                GUI.backgroundColor = Color.white;

                GUI.Label(new Rect(cell.x, cell.y + 8f, size, 34f), icons[i], chipStyle);
                GUI.Label(new Rect(cell.x, cell.y + 44f, size, 22f), labels[i], subtitleStyle);
            }

            if (BigButton(new Rect(w * 0.5f - 90f, h * 0.88f, 180f, 42f), "Quitter", new Color(0.35f, 0.2f, 0.25f)))
                Application.Quit();

            DrawNotice(w, h);
        }

        // ------------------------------------------------------------------
        // Écran 2 — Salon de jeu (lobby)
        // ------------------------------------------------------------------
        private void DrawLobby()
        {
            DrawBackground(lobbyBackground, new Color(0.25f, 0.14f, 0.08f));

            float w = Screen.width;
            float h = Screen.height;

            Rect panel = new Rect(w * 0.06f, h * 0.16f, Mathf.Min(430f, w * 0.42f), h * 0.68f);
            DrawPanel(panel);

            GUI.Label(new Rect(panel.x, panel.y + 16f, panel.width, 42f), "Salon de jeu", titleStyle);

            // Deux cartes joueurs : vous + partenaire (co-op en ligne = étape réseau).
            float cardW = (panel.width - 66f) * 0.5f;
            float cardY = panel.y + 74f;

            DrawPlayerCard(new Rect(panel.x + 22f, cardY, cardW, 150f), portraitArtisane, "Artisane", "VOUS", new Color(0.95f, 0.75f, 0.35f));
            DrawPlayerCard(new Rect(panel.x + 44f + cardW, cardY, cardW, 150f), portraitGardien, "Gardien", "CO-OP", new Color(0.45f, 0.75f, 0.95f));

            Rect invite = new Rect(panel.x + 22f, cardY + 170f, panel.width - 44f, 50f);
            GUI.backgroundColor = new Color(0.35f, 0.4f, 0.5f, 0.85f);
            GUI.Button(invite, "👥  Inviter des amis  —  bientôt disponible", buttonStyle);
            GUI.backgroundColor = Color.white;

            if (BigButton(new Rect(panel.x + 22f, cardY + 238f, panel.width - 44f, 62f), "▶  LANCER LA PARTIE", new Color(0.2f, 0.62f, 0.35f)))
            {
                showLobby = false;
                if (bootstrap != null)
                    bootstrap.StartMission();
            }

            if (BigButton(new Rect(panel.x + 22f, cardY + 312f, panel.width - 44f, 42f), "←  Retour", new Color(0.3f, 0.25f, 0.35f)))
                showLobby = false;

            DrawNotice(w, h);
        }

        private void DrawPlayerCard(Rect card, Texture2D portrait, string name, string tag, Color accent)
        {
            GUI.backgroundColor = new Color(0.08f, 0.12f, 0.24f, 0.92f);
            GUI.Box(card, "", panelStyle);
            GUI.backgroundColor = Color.white;

            Rect portraitRect = new Rect(card.x + (card.width - 84f) * 0.5f, card.y + 12f, 84f, 84f);
            GUI.backgroundColor = accent;
            GUI.Box(portraitRect, "", panelStyle);
            GUI.backgroundColor = Color.white;

            if (portrait != null)
                GUI.DrawTexture(new Rect(portraitRect.x + 3f, portraitRect.y + 3f, 78f, 78f), portrait, ScaleMode.ScaleToFit);
            else
                GUI.Label(portraitRect, name.Substring(0, 1), chipStyle);

            GUI.Label(new Rect(card.x, card.y + 100f, card.width, 26f), name, chipStyle);
            GUI.Label(new Rect(card.x, card.y + 124f, card.width, 22f), tag, subtitleStyle);
        }

        // ------------------------------------------------------------------
        // Écran 4 — Récompenses (résultats)
        // ------------------------------------------------------------------
        private void DrawResults(GameManager manager)
        {
            DrawBackground(rewardsBackground, new Color(0.18f, 0.06f, 0.12f));

            float w = Screen.width;
            float h = Screen.height;

            if (manager.MissionVictory)
            {
                GUI.Label(new Rect(0f, h * 0.12f, w, 60f), "MISSION ACCOMPLIE !", bigTitleStyle);

                string stars = new string('★', manager.Stars) + new string('☆', 3 - manager.Stars);
                GUI.Label(new Rect(0f, h * 0.12f + 66f, w, 52f), stars, titleStyle);
                GUI.Label(new Rect(0f, h * 0.12f + 122f, w, 32f), $"Flocons gagnés : {manager.Coins}", subtitleStyle);
            }
            else
            {
                GUI.Label(new Rect(0f, h * 0.14f, w, 60f), "DÉFAITE…", bigTitleStyle);
                GUI.Label(new Rect(0f, h * 0.14f + 66f, w, 32f), "Le sapin vous attend. Réessayez ensemble !", subtitleStyle);
            }

            if (BigButton(new Rect(w * 0.5f - 210f, h * 0.74f, 200f, 58f), "↺  Rejouer", new Color(0.2f, 0.62f, 0.35f)))
            {
                if (bootstrap != null)
                    bootstrap.StartMission();
            }

            if (BigButton(new Rect(w * 0.5f + 10f, h * 0.74f, 200f, 58f), "🏠  Menu principal", new Color(0.16f, 0.28f, 0.5f)))
            {
                if (bootstrap != null)
                    bootstrap.ReturnToMenu();
            }
        }

        // ------------------------------------------------------------------
        // Pause (inchangée, avec réglages)
        // ------------------------------------------------------------------
        private void DrawPause()
        {
            Rect panel = CenteredPanel(360f, 400f);
            DrawPanel(panel);

            GUILayout.BeginArea(new Rect(panel.x + 30f, panel.y + 24f, panel.width - 60f, panel.height - 48f));

            GUILayout.Label("Pause", titleStyle);
            GUILayout.Space(18f);

            if (GUILayout.Button("Reprendre", buttonStyle, GUILayout.Height(48f)))
            {
                SaveRepository.Save();
                GameManager.Instance.Resume();
            }

            GUILayout.Space(8f);

            if (GUILayout.Button("Recommencer la mission", buttonStyle, GUILayout.Height(48f)))
            {
                if (bootstrap != null)
                    bootstrap.StartMission();
            }

            GUILayout.Space(10f);

            GUILayout.Label($"Sensibilité souris : {GameSettings.MouseSensitivity:0.0}", subtitleStyle);
            GameSettings.MouseSensitivity =
                GUILayout.HorizontalSlider(GameSettings.MouseSensitivity, 0.2f, 3f, GUILayout.Height(22f));

            GUILayout.Space(6f);

            GUILayout.Label($"Volume : {GameSettings.Volume * 100f:0} %", subtitleStyle);
            GameSettings.Volume =
                GUILayout.HorizontalSlider(GameSettings.Volume, 0f, 1f, GUILayout.Height(22f));

            GUILayout.Space(8f);

            if (GUILayout.Button("Menu principal", buttonStyle, GUILayout.Height(48f)))
            {
                if (bootstrap != null)
                    bootstrap.ReturnToMenu();
            }

            GUILayout.EndArea();
        }

        // ------------------------------------------------------------------
        // Utilitaires
        // ------------------------------------------------------------------
        private void DrawBackground(Texture2D texture, Color fallback)
        {
            if (texture != null)
            {
                GUI.DrawTexture(new Rect(0f, 0f, Screen.width, Screen.height), texture, ScaleMode.ScaleAndCrop);
            }
            else
            {
                Color previous = GUI.color;
                GUI.color = fallback;
                GUI.DrawTexture(new Rect(0f, 0f, Screen.width, Screen.height), Texture2D.whiteTexture);
                GUI.color = previous;
            }

            // Voile léger pour la lisibilité du texte.
            GUI.color = new Color(0f, 0f, 0f, 0.22f);
            GUI.DrawTexture(new Rect(0f, 0f, Screen.width, Screen.height), Texture2D.whiteTexture);
            GUI.color = Color.white;
        }

        private void DrawCurrencyChips()
        {
            ProgressionData progression = SaveRepository.Progression;
            Rect chip = new Rect(Screen.width - 290f, 18f, 272f, 46f);

            GUI.backgroundColor = new Color(0.05f, 0.1f, 0.28f, 0.85f);
            GUI.Box(chip, "", panelStyle);
            GUI.backgroundColor = Color.white;

            GUI.Label(chip, $"❄  {progression.coins}          ★  {progression.stars}", chipStyle);
        }

        private void DrawNotice(float w, float h)
        {
            if (Time.unscaledTime > noticeUntil || string.IsNullOrEmpty(notice))
                return;

            GUI.backgroundColor = new Color(0f, 0f, 0f, 0.8f);
            GUI.Box(new Rect(w * 0.5f - 190f, h * 0.9f, 380f, 40f), "", panelStyle);
            GUI.backgroundColor = Color.white;
            GUI.Label(new Rect(w * 0.5f - 190f, h * 0.9f + 8f, 380f, 26f), notice, subtitleStyle);
        }

        private bool BigButton(Rect rect, string label, Color color)
        {
            GUI.backgroundColor = color;
            bool clicked = GUI.Button(rect, label, buttonStyle);
            GUI.backgroundColor = Color.white;
            return clicked;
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

            bigTitleStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 52,
                alignment = TextAnchor.MiddleCenter,
                fontStyle = FontStyle.Bold
            };
            bigTitleStyle.normal.textColor = new Color(1f, 0.9f, 0.55f);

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

            chipStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 20,
                alignment = TextAnchor.MiddleCenter,
                fontStyle = FontStyle.Bold
            };
            chipStyle.normal.textColor = Color.white;

            panelStyle = new GUIStyle(GUI.skin.box);
            panelStyle.normal.background = Texture2D.whiteTexture;

            buttonStyle = new GUIStyle(GUI.skin.button)
            {
                fontSize = 20,
                fontStyle = FontStyle.Bold
            };

            stylesReady = true;
        }
    }
}
