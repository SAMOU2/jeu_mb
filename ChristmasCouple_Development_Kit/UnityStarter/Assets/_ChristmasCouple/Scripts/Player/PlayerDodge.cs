using System.Collections;
using UnityEngine;
using ChristmasCouple.Combat;
using ChristmasCouple.Core;

#pragma warning disable UAL0010, UAL0013 // Gestion manuelle du lifecycle statique.

namespace ChristmasCouple.Player
{
    /// <summary>
    /// Esquive courte (GDD §6) : dash rapide avec brève invulnérabilité.
    /// Touche Espace / bouton « Esquive ».
    /// </summary>
    public sealed class PlayerDodge : MonoBehaviour
    {
        [SerializeField, Min(0.5f)] private float dashDistance = 4.5f;
        [SerializeField, Min(0.05f)] private float dashDuration = 0.22f;
        [SerializeField, Min(0f)] private float cooldown = 1.1f;
        [SerializeField, Min(0f)] private float invulnerabilityDuration = 0.35f;

        private PlayerInputRouter input;
        private PlayerHealth health;
        private CharacterController controller;
        private readonly CooldownController cooldownController = new CooldownController();

        public bool IsDashing { get; private set; }
        public float Cooldown01 => cooldownController.IsReady ? 0f : cooldownController.Remaining01(cooldown);

        private void Awake()
        {
            input = GetComponent<PlayerInputRouter>();
            health = GetComponent<PlayerHealth>();
            controller = GetComponent<CharacterController>();
        }

        private void Update()
        {
            if (input != null && input.DodgePressed && cooldownController.IsReady && !IsDashing)
                StartCoroutine(Dash());
        }

        private IEnumerator Dash()
        {
            IsDashing = true;
            cooldownController.Start(cooldown);

            if (health != null)
                health.Invulnerable = true;

            // Direction : l'entrée courante, sinon l'avant du personnage.
            Vector3 direction = transform.forward;
            if (input != null && input.Move.sqrMagnitude > 0.01f && Camera.main != null)
            {
                Transform cam = Camera.main.transform;
                Vector3 forward = cam.forward;
                Vector3 right = cam.right;
                forward.y = 0f;
                right.y = 0f;
                forward.Normalize();
                right.Normalize();
                direction = (forward * input.Move.y + right * input.Move.x).normalized;
            }

            float elapsed = 0f;
            Vector3 start = transform.position;
            Vector3 end = start + direction * dashDistance;

            while (elapsed < dashDuration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / dashDuration);
                float eased = 1f - (1f - t) * (1f - t); // décélération douce

                Vector3 next = Vector3.Lerp(start, end, eased);
                Vector3 motion = next - transform.position;
                motion.y = -2f * Time.deltaTime; // reste collé au sol
                controller.Move(motion);
                yield return null;
            }

            yield return new WaitForSeconds(Mathf.Max(0f, invulnerabilityDuration - dashDuration));

            if (health != null)
                health.Invulnerable = false;

            IsDashing = false;
        }
    }
}
