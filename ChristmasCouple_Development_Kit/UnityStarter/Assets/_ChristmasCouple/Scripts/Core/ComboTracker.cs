using UnityEngine;

#pragma warning disable UAL0010, UAL0013 // Gestion manuelle du lifecycle statique.

namespace ChristmasCouple.Core
{
    /// <summary>
    /// Combo d'éliminations : enchaînez les robots pour doubler (x2) ou tripler (x3) les pièces.
    /// Le combo retombe après 5 secondes sans élimination.
    /// </summary>
    public class ComboTracker : MonoBehaviour
    {
        public static ComboTracker Instance { get; private set; }

        private int kills;
        private float lastKillAt = -99f;

        /// <summary>Multiplicateur de pièces actuel (1 à 3).</summary>
        public int Multiplier => kills >= 10 ? 3 : kills >= 5 ? 2 : 1;

        public int Kills => kills;

        public static void Create()
        {
            GameObject go = new GameObject("ComboTracker");
            go.AddComponent<ComboTracker>();
        }

        private void Awake()
        {
            Instance = this;
        }

        private void Update()
        {
            if (kills > 0 && Time.time - lastKillAt > 5f)
                kills = 0;
        }

        public void RegisterKill()
        {
            kills++;
            lastKillAt = Time.time;
        }
    }
}
