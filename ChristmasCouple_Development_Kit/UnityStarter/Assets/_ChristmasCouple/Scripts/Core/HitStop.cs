using UnityEngine;

#pragma warning disable UAL0010, UAL0013 // Gestion manuelle du lifecycle statique.

namespace ChristmasCouple.Core
{
    /// <summary>
    /// Gel et ralentissement du temps pour le « game feel » :
    /// bref freeze à chaque impact fort, slow-motion spectaculaire (mort du boss).
    /// </summary>
    public sealed class HitStop : MonoBehaviour
    {
        public static HitStop Instance { get; private set; }

        private float restoreAt = -1f; // temps non scalé

        public static void Create()
        {
            GameObject go = new GameObject("HitStop");
            go.AddComponent<HitStop>();
        }

        private void Awake()
        {
            Instance = this;
        }

        /// <summary>Bref gel du temps (impact, enragé du boss).</summary>
        public static void Freeze(float duration)
        {
            if (Instance == null || GameManager.Instance == null || GameManager.Instance.State != GameState.Playing)
                return;

            Time.timeScale = 0.02f;
            Instance.restoreAt = Time.unscaledTime + duration;
        }

        /// <summary>Ralentissement spectaculaire (mort du boss, victoire).</summary>
        public static void SlowMotion(float duration, float scale)
        {
            if (Instance == null || GameManager.Instance == null || GameManager.Instance.State != GameState.Playing)
                return;

            Time.timeScale = Mathf.Clamp(scale, 0.05f, 1f);
            Instance.restoreAt = Time.unscaledTime + duration;
        }

        private void Update()
        {
            if (restoreAt > 0f && Time.unscaledTime >= restoreAt)
            {
                restoreAt = -1f;

                if (GameManager.Instance == null || GameManager.Instance.State == GameState.Playing)
                    Time.timeScale = 1f;
            }
        }
    }
}
