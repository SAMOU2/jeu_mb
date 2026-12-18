using UnityEngine;
using ChristmasCouple.Player;

namespace ChristmasCouple.CameraSystem
{
    /// <summary>
    /// Caméra troisième personne orbitale avec suivi lissé (TDD §5 Camera).
    /// Glisser / souris droite pour faire orbiter la caméra (GDD §11).
    /// </summary>
    public sealed class ThirdPersonCamera : MonoBehaviour
    {
        [SerializeField] private Transform target;
        [SerializeField] private Vector3 offset = new Vector3(0f, 5f, -7f);
        [SerializeField, Min(0.01f)] private float smoothTime = 0.15f;
        [SerializeField] private float lookHeight = 1.2f;
        [SerializeField, Min(0f)] private float lookSensitivity = 2.5f;
        [SerializeField] private float minPitch = -10f;
        [SerializeField] private float maxPitch = 55f;

        private Vector3 velocity;
        private float yaw;
        private float pitch = 22f;
        private float baseFov;

        private static float shakeStrength;
        private static float shakeEndTime;
        private static float fovKick;

        /// <summary>Élargit brièvement le champ de vision (impacts, esquive).</summary>
        public static void KickFOV(float amount)
        {
            fovKick = Mathf.Max(fovKick, amount);
        }

        /// <summary>Secousse caméra (impacts, nova, boss).</summary>
        public static void Shake(float strength, float duration)
        {
            if (strength > shakeStrength)
                shakeStrength = strength;

            shakeEndTime = Mathf.Max(shakeEndTime, Time.time + duration);
        }

        private void LateUpdate()
        {
            if (target == null)
            {
                // Recherche du joueur sans API obsolète : singleton puis tag.
                if (PlayerInputRouter.Instance != null)
                {
                    target = PlayerInputRouter.Instance.transform;
                }
                else
                {
                    GameObject player = GameObject.FindGameObjectWithTag("Player");
                    if (player == null)
                        return;

                    target = player.transform;
                }
            }

            if (PlayerInputRouter.Instance != null)
            {
                Vector2 look = PlayerInputRouter.Instance.LookDelta;
                yaw += look.x * lookSensitivity * 0.08f * ChristmasCouple.Core.GameSettings.MouseSensitivity;
                pitch = Mathf.Clamp(pitch - look.y * lookSensitivity * 0.08f * ChristmasCouple.Core.GameSettings.MouseSensitivity, minPitch, maxPitch);
            }

            Quaternion orbit = Quaternion.Euler(pitch, yaw, 0f);
            Vector3 desiredPosition = target.position + orbit * offset;

            if (Time.time < shakeEndTime && shakeStrength > 0f)
            {
                float falloff = Mathf.Clamp01((shakeEndTime - Time.time) * 4f);
                desiredPosition += Random.insideUnitSphere * (shakeStrength * falloff);
            }
            else
            {
                shakeStrength = 0f;
            }

            transform.position = Vector3.SmoothDamp(
                transform.position,
                desiredPosition,
                ref velocity,
                smoothTime);

            transform.LookAt(target.position + Vector3.up * lookHeight);

            // FOV dynamique : ressenti de vitesse et de puissance.
            Camera cam = GetComponent<Camera>();
            if (cam != null)
            {
                if (baseFov <= 0f)
                    baseFov = cam.fieldOfView;

                cam.fieldOfView = Mathf.Lerp(cam.fieldOfView, baseFov + fovKick, 8f * Time.deltaTime);
            }

            fovKick = Mathf.Lerp(fovKick, 0f, 3f * Time.deltaTime);
        }

        public void SetTarget(Transform newTarget)
        {
            target = newTarget;
        }
    }
}
