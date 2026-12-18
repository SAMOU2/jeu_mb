using UnityEngine;
using ChristmasCouple.Combat;

#pragma warning disable UAL0010, UAL0013 // Gestion manuelle du lifecycle statique.

namespace ChristmasCouple.Core
{
    /// <summary>
    /// Bonhomme de neige décoratif destructible : frappez-le avec une boule,
    /// il explose en flocons dorés (petite récompense cachée dans le village).
    /// </summary>
    public sealed class DestructibleProp : MonoBehaviour, IDamageable
    {
        [SerializeField, Min(1f)] private float maxHealth = 40f;

        private float health;
        private bool dead;

        // Équipe « Ennemi » : les boules du joueur peuvent le frapper,
        // les projectiles ennemis l'ignorent.
        public Faction Team => Faction.Enemy;
        public bool IsAlive => !dead;

        /// <summary>Crée un bonhomme de neige destructible à une position.</summary>
        public static DestructibleProp Create(Vector3 position)
        {
            GameObject root = new GameObject("BonhommeDeNeige_Decor");
            root.transform.position = position;

            CreateSnowball(root.transform, new Vector3(0f, 0.55f, 0f), 1.1f, true);
            CreateSnowball(root.transform, new Vector3(0f, 1.45f, 0f), 0.8f, false);
            CreateSnowball(root.transform, new Vector3(0f, 2.1f, 0f), 0.58f, false);

            GameObject hat = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            Object.DestroyImmediate(hat.GetComponent<Collider>());
            hat.transform.SetParent(root.transform, false);
            hat.transform.localPosition = new Vector3(0f, 2.52f, 0f);
            hat.transform.localScale = new Vector3(0.5f, 0.18f, 0.5f);
            hat.GetComponent<Renderer>().sharedMaterial = MaterialFactory.Create(MaterialFactory.ChristmasRed, 0.4f);

            GameObject nose = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            Object.DestroyImmediate(nose.GetComponent<Collider>());
            nose.transform.SetParent(root.transform, false);
            nose.transform.localPosition = new Vector3(0f, 2.08f, 0.34f);
            nose.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            nose.transform.localScale = new Vector3(0.12f, 0.2f, 0.12f);
            nose.GetComponent<Renderer>().sharedMaterial = MaterialFactory.Create(MaterialFactory.WarmGold, 0.4f);

            DestructibleProp prop = root.AddComponent<DestructibleProp>();
            prop.health = prop.maxHealth;
            return prop;
        }

        private static void CreateSnowball(Transform parent, Vector3 localPosition, float diameter, bool keepCollider)
        {
            GameObject sphere = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            if (!keepCollider)
                Object.DestroyImmediate(sphere.GetComponent<Collider>());
            sphere.transform.SetParent(parent, false);
            sphere.transform.localPosition = localPosition;
            sphere.transform.localScale = Vector3.one * diameter;
            sphere.GetComponent<Renderer>().sharedMaterial = MaterialFactory.Create(MaterialFactory.Snow, 0.35f);
        }

        public void TakeDamage(in DamageInfo damage)
        {
            if (dead || damage.Source != Faction.Player)
                return;

            health -= damage.Amount;

            ChristmasCouple.UI.WorldSpaceHUD.ShowDamage(transform.position + Vector3.up * 2.2f, damage.Amount, false);

            if (health <= 0f)
                Explode();
        }

        private void Explode()
        {
            dead = true;

            ImpactFX.Burst(transform.position + Vector3.up * 1.2f, MaterialFactory.Snow, 20, 0.22f);
            CoinPickup.Drop(transform.position, Random.Range(2, 5));

            if (AudioService.Instance != null)
                AudioService.Instance.Play("death", 0.6f);

            Destroy(gameObject);
        }
    }
}
