using UnityEngine;
using ChristmasCouple.Core;
using ChristmasCouple.Player;

namespace ChristmasCouple.Missions
{
    /// <summary>Cristal lumineux à ramasser (GDD §9, mission 1).</summary>
    public sealed class CrystalPickup : MonoBehaviour
    {
        private bool collected;
        private float baseY;

        public static CrystalPickup Create(Vector3 position, Transform parent)
        {
            GameObject crystal = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            crystal.name = "Crystal";
            crystal.transform.SetParent(parent, false);
            crystal.transform.position = position;
            crystal.transform.localScale = Vector3.one * 0.6f;

            Collider collider = crystal.GetComponent<Collider>();
            if (collider != null)
                collider.isTrigger = true;

            Renderer renderer = crystal.GetComponent<Renderer>();
            if (renderer != null)
                renderer.sharedMaterial = MaterialFactory.Create(
                    MaterialFactory.MagicCyan, 0.9f, MaterialFactory.MagicCyan * 1.4f);

            CrystalPickup pickup = crystal.AddComponent<CrystalPickup>();
            return pickup;
        }

        private void Start()
        {
            baseY = transform.position.y;
        }

        private void Update()
        {
            if (collected)
                return;

            transform.Rotate(0f, 60f * Time.deltaTime, 0f, Space.World);
            transform.position = new Vector3(
                transform.position.x,
                baseY + Mathf.Sin(Time.time * 2f + baseY) * 0.15f,
                transform.position.z);
        }

        private void OnTriggerEnter(Collider other)
        {
            if (collected)
                return;

            if (other.GetComponentInParent<PlayerMotor>() == null)
                return;

            collected = true;

            if (MissionDirector.Instance != null)
                MissionDirector.Instance.NotifyCrystalCollected(this);

            if (AudioService.Instance != null)
                AudioService.Instance.Play("pickup");

            Destroy(gameObject);
        }
    }
}
