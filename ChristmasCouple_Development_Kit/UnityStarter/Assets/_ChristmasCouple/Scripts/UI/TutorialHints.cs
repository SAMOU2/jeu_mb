using UnityEngine;
using ChristmasCouple.Core;
using ChristmasCouple.Missions;

#pragma warning disable UAL0010, UAL0013 // Gestion manuelle du lifecycle statique.

namespace ChristmasCouple.UI
{
    /// <summary>
    /// Conseils contextuels pendant la première mission (apparaissent un par un).
    /// </summary>
    public class TutorialHints : MonoBehaviour
    {
        private static readonly string[] hints =
        {
            "ZQSD pour vous déplacer",
            "Clic gauche : lancer une boule de neige",
            "Maintenez le clic : tir chargé x2 !",
            "Espace : esquive rapide",
            "L : nova de givre (zone)",
        };

        private float startedAt = -1f;
        private GUIStyle hintStyle;
        private bool stylesReady;

        public static void Create()
        {
            GameObject go = new GameObject("TutorialHints");
            go.AddComponent<TutorialHints>();
        }

        private void OnGUI()
        {
            if (GameManager.Instance == null ||
                GameManager.Instance.State != GameState.Playing ||
                ChristmasCouple.Save.SaveRepository.Progression.missionsCompleted > 0)
                return;

            if (startedAt < 0f)
                startedAt = Time.time;

            float elapsed = Time.time - startedAt;
            int index = Mathf.FloorToInt(elapsed / 6f);
            if (index >= hints.Length)
                return;

            if (!stylesReady)
            {
                hintStyle = new GUIStyle(GUI.skin.label)
                {
                    fontSize = 22,
                    alignment = TextAnchor.UpperCenter,
                    fontStyle = FontStyle.Italic
                };
                hintStyle.normal.textColor = new Color(1f, 1f, 0.85f);
                stylesReady = true;
            }

            float inPhase = elapsed % 6f;
            float fade = Mathf.Clamp01(Mathf.Min(inPhase, 6f - inPhase) * 2f);
            Color previous = GUI.color;
            GUI.color = new Color(1f, 1f, 1f, fade);
            GUI.Label(new Rect(0f, 112f, Screen.width, 34f), "💡 " + hints[index], hintStyle);
            GUI.color = previous;
        }
    }
}
