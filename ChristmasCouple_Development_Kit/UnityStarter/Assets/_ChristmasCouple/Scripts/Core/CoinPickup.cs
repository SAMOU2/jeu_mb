using UnityEngine;

#pragma warning disable UAL0010, UAL0013 // Gestion manuelle du lifecycle statique.

namespace ChristmasCouple.Core
{
    /// <summary>
    /// Pièce dorée lâchée par les robots : tournoie, flotte, attirée par le joueur (magnétisme),
    /// puis convertie en monnaie (avec multiplicateur de combo).
    /// </summary>
    public class CoinPickup : MonoBehaviour
    {
        private static float MagnetRange => 4.5f + Perks.MagnetBonus;
        private const float CollectRange = 1.2f;

        private int value = 1;
        private Transform target;
        private float bornAt;
        private float phase;

        /// <summary>Lâche `coins` pièces d'une unité autour d'une position.</summary>
        public static void Drop(Vector3 position, int coins)
        {
            for (int i = 0; i < coins; i++)
            {
                Vector3 offset = new Vector3(Random.Range(-0.9f, 0.9f), 0.35f, Random.Range(-0.9f, 0.9f));
                CreateCoin(position + offset, 1);
            }
        }

        /// <summary>Lâche une pièce de grande valeur (boss, mission).</summary>
        public static void DropValuable(Vector3 position, int value)
        {
            CreateCoin(position + Vector3.up * 0.4f, value);
        }

        private static void CreateCoin(Vector3 position, int value)
        {
            GameObject coin = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            Object.DestroyImmediate(coin.GetComponent<Collider>());
            coin.name = "Piece";
            coin.transform.position = position;
            coin.transform.localScale = new Vector3(0.24f, 0.03f, 0.24f);

            Renderer coinRenderer = coin.GetComponent<Renderer>();
            coinRenderer.sharedMaterial = MaterialFactory.Create(MaterialFactory.WarmGold, 0.75f, MaterialFactory.WarmGold * 1.8f);

            CoinPickup pickup = coin.AddComponent<CoinPickup>();
            pickup.value = value;
            pickup.phase = Random.Range(0f, 6.28f);
        }

        private void Awake()
        {
            bornAt = Time.time;
        }

        private void Update()
        {
            if (target == null && ChristmasCouple.Player.PlayerHealth.Instance != null)
                target = ChristmasCouple.Player.PlayerHealth.Instance.transform;

            transform.Rotate(0f, 160f * Time.deltaTime, 0f, Space.World);
            transform.position += Vector3.up * Mathf.Sin((Time.time + phase) * 3f) * 0.0025f;

            if (target != null)
            {
                float distance = Vector3.Distance(transform.position, target.position);

                if (distance < MagnetRange)
                    transform.position = Vector3.MoveTowards(transform.position, target.position + Vector3.up * 0.6f, 9f * Time.deltaTime);

                if (distance < CollectRange)
                {
                    Collect();
                    return;
                }
            }

            if (Time.time - bornAt > 25f)
                Destroy(gameObject);
        }

        private void Collect()
        {
            int multiplier = ComboTracker.Instance != null ? ComboTracker.Instance.Multiplier : 1;
            int gained = value * multiplier;

            ChristmasCouple.Save.SaveRepository.Progression.coins += gained;
            ChristmasCouple.Save.SaveRepository.Save();

            if (AudioService.Instance != null)
                AudioService.Instance.Play("coin", 0.55f);

            ChristmasCouple.UI.WorldSpaceHUD.ShowDamage(transform.position + Vector3.up * 0.8f, gained, false);
            Destroy(gameObject);
        }
    }
}
