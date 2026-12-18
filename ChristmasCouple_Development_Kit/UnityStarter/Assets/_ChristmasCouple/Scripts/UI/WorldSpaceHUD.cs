using System.Collections.Generic;
using UnityEngine;
using ChristmasCouple.Enemies;

#pragma warning disable UAL0010, UAL0013 // Gestion manuelle du lifecycle statique.

namespace ChristmasCouple.UI
{
    /// <summary>
    /// Interface ancrée dans le monde : nombres de dégâts flottants et barres de vie des ennemis.
    /// </summary>
    public class WorldSpaceHUD : MonoBehaviour
    {
        private class FloatingNumber
        {
            public Vector3 position;
            public string text;
            public Color color;
            public float bornAt;
        }

        private static readonly List<FloatingNumber> numbers = new List<FloatingNumber>();
        private static Camera worldCamera;

        private GUIStyle numberStyle;
        private bool stylesReady;

        public static void Create()
        {
            GameObject go = new GameObject("WorldSpaceHUD");
            go.AddComponent<WorldSpaceHUD>();
        }

        /// <summary>Affiche un nombre flottant (dégâts, pièces) au-dessus d'un point du monde.</summary>
        public static void ShowDamage(Vector3 worldPosition, float amount, bool critical)
        {
            numbers.Add(new FloatingNumber
            {
                position = worldPosition + new Vector3(Random.Range(-0.35f, 0.35f), 0.2f, 0f),
                text = Mathf.RoundToInt(amount).ToString(),
                color = critical ? new Color(1f, 0.55f, 0.1f) : new Color(1f, 0.95f, 0.6f),
                bornAt = Time.time
            });

            if (numbers.Count > 28)
                numbers.RemoveAt(0);
        }

        private void OnGUI()
        {
            if (worldCamera == null)
                worldCamera = Camera.main;

            if (worldCamera == null)
                return;

            if (!stylesReady)
            {
                numberStyle = new GUIStyle(GUI.skin.label)
                {
                    fontSize = 26,
                    fontStyle = FontStyle.Bold,
                    alignment = TextAnchor.MiddleCenter
                };
                numberStyle.normal.textColor = Color.white;
                stylesReady = true;
            }

            DrawEnemyBars();
            DrawFloatingNumbers();
        }

        private void DrawEnemyBars()
        {
            foreach (EnemyHealth enemy in EnemyHealth.Active)
            {
                if (enemy == null || !enemy.IsAlive)
                    continue;

                Vector3 screen = worldCamera.WorldToScreenPoint(enemy.transform.position + Vector3.up * 1.9f);
                if (screen.z <= 0f)
                    continue;

                bool isBoss = enemy.MaxHealth >= 200f;
                float width = isBoss ? 110f : 62f;
                float x = screen.x - width * 0.5f;
                float y = Screen.height - screen.y;

                DrawBar(x, y, width, 7f, enemy.Health01, isBoss ? new Color(0.95f, 0.25f, 0.2f) : new Color(0.9f, 0.35f, 0.3f));

                if (isBoss)
                {
                    Color previous = numberStyle.normal.textColor;
                    int previousSize = numberStyle.fontSize;
                    numberStyle.fontSize = 15;
                    numberStyle.normal.textColor = new Color(1f, 0.85f, 0.85f);
                    GUI.Label(new Rect(x - 30f, y - 22f, width + 60f, 20f), "GARDE FRIVRE", numberStyle);
                    numberStyle.fontSize = previousSize;
                    numberStyle.normal.textColor = previous;
                }
            }
        }

        private void DrawFloatingNumbers()
        {
            for (int i = numbers.Count - 1; i >= 0; i--)
            {
                FloatingNumber number = numbers[i];
                float age = Time.time - number.bornAt;

                if (age > 0.9f)
                {
                    numbers.RemoveAt(i);
                    continue;
                }

                Vector3 world = number.position + Vector3.up * (age * 1.5f);
                Vector3 screen = worldCamera.WorldToScreenPoint(world);
                if (screen.z <= 0f)
                    continue;

                Color previous = numberStyle.normal.textColor;
                numberStyle.normal.textColor = new Color(number.color.r, number.color.g, number.color.b, 1f - age / 0.9f);
                numberStyle.fontSize = number.text.Length > 2 ? 30 : 26;
                GUI.Label(new Rect(screen.x - 40f, Screen.height - screen.y - 30f, 80f, 34f), number.text, numberStyle);
                numberStyle.normal.textColor = previous;
            }
        }

        private static void DrawBar(float x, float y, float width, float height, float ratio, Color color)
        {
            Color previous = GUI.color;
            GUI.color = new Color(0f, 0f, 0f, 0.55f);
            GUI.DrawTexture(new Rect(x - 1f, y - 1f, width + 2f, height + 2f), Texture2D.whiteTexture);
            GUI.color = color;
            GUI.DrawTexture(new Rect(x, y, width * Mathf.Clamp01(ratio), height), Texture2D.whiteTexture);
            GUI.color = previous;
        }
    }
}
