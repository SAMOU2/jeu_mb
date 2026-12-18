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
                yaw += look.x * lookSensitivity * 0.08f;
                pitch = Mathf.Clamp(pitch - look.y * lookSensitivity * 0.08f, minPitch, maxPitch);
            }

            Quaternion orbit = Quaternion.Euler(pitch, yaw, 0f);
            Vector3 desiredPosition = target.position + orbit * offset;

            transform.position = Vector3.SmoothDamp(
                transform.position,
                desiredPosition,
                ref velocity,
                smoothTime);

            transform.LookAt(target.position + Vector3.up * lookHeight);
        }

        public void SetTarget(Transform newTarget)
        {
            target = newTarget;
        }
    }
}
