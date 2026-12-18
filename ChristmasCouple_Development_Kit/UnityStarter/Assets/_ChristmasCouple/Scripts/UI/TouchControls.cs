using UnityEngine;
using ChristmasCouple.Core;
using ChristmasCouple.Player;

#pragma warning disable UAL0010, UAL0013 // Gestion manuelle du lifecycle statique.

namespace ChristmasCouple.UI
{
    /// <summary>
    /// Zones tactiles fixes (GDD §11) : joystick à gauche,
    /// boutons d'action à droite. Utilisées par le routeur d'entrée
    /// (détection) et par l'affichage (OnGUI).
    /// </summary>
    public static class TouchLayout
    {
        public const float JoystickRadius = 80f;

        public static Rect JoystickZone
        {
            get { return new Rect(10f, Screen.height - 230f, 250f, 220f); }
        }

        public static Vector2 JoystickCenter
        {
            get { return new Vector2(130f, Screen.height - 115f); }
        }

        public static Rect AttackButton
        {
            get { return new Rect(Screen.width - 135f, Screen.height - 155f, 115f, 115f); }
        }

        public static Rect DodgeButton
        {
            get { return new Rect(Screen.width - 260f, Screen.height - 115f, 95f, 95f); }
        }

        public static Rect AbilityButton
        {
            get { return new Rect(Screen.width - 135f, Screen.height - 290f, 95f, 95f); }
        }

        public static Rect InteractButton
        {
            get { return new Rect(Screen.width - 375f, Screen.height - 135f, 85f, 85f); }
        }
    }

    /// <summary>
    /// Contrôles tactiles affichés à l'écran (joystick + boutons).
    /// Cliquables à la souris dans l'éditeur pour les tests bureau.
    /// </summary>
    public sealed class TouchControls : MonoBehaviour
    {
        private PlayerInputRouter input;
        private GUIStyle roundStyle;
        private Texture2D white;

        private void OnGUI()
        {
            GameManager manager = GameManager.Instance;
            if (manager == null || manager.State != GameState.Playing)
                return;

            if (input == null)
                input = PlayerInputRouter.Instance;

            EnsureStyles();

            // Joystick.
            Vector2 center = TouchLayout.JoystickCenter;
            GUI.backgroundColor = new Color(1f, 1f, 1f, 0.18f);
            GUI.Box(new Rect(
                center.x - TouchLayout.JoystickRadius,
                center.y - TouchLayout.JoystickRadius,
                TouchLayout.JoystickRadius * 2f,
                TouchLayout.JoystickRadius * 2f), "", roundStyle);

            Vector2 knob = (input != null ? input.JoystickVisual : Vector2.zero) * TouchLayout.JoystickRadius;
            GUI.backgroundColor = new Color(1f, 1f, 1f, 0.45f);
            GUI.Box(new Rect(center.x + knob.x - 35f, center.y + knob.y - 35f, 70f, 70f), "", roundStyle);

            // Boutons d'action (GDD §11).
            DrawButton(TouchLayout.AttackButton, "Attaque", new Color(0.85f, 0.3f, 0.32f, 0.55f));
            DrawButton(TouchLayout.DodgeButton, "Esquive", new Color(0.35f, 0.55f, 0.85f, 0.55f));
            DrawButton(TouchLayout.AbilityButton, "Nova", new Color(0.45f, 0.85f, 0.95f, 0.55f));
            DrawButton(TouchLayout.InteractButton, "Action", new Color(0.95f, 0.8f, 0.4f, 0.55f));

            GUI.backgroundColor = Color.white;
        }

        private void DrawButton(Rect rect, string label, Color color)
        {
            GUI.backgroundColor = color;
            GUI.Box(rect, label, roundStyle);
        }

        private void EnsureStyles()
        {
            if (roundStyle != null)
                return;

            white = Texture2D.whiteTexture;
            roundStyle = new GUIStyle(GUI.skin.box)
            {
                fontSize = 16,
                alignment = TextAnchor.MiddleCenter
            };
            roundStyle.normal.background = white;
            roundStyle.normal.textColor = Color.white;
        }
    }
}
