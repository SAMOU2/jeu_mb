using UnityEngine;

#pragma warning disable UAL0010, UAL0013 // Gestion manuelle du lifecycle statique.

namespace ChristmasCouple.Player
{
    /// <summary>
    /// Animations procédurales du joueur (en attendant les animations squelettiques) :
    /// bob de marche, inclinaison dans les virages, coup d'attaque, respiration, impact.
    /// </summary>
    public sealed class PlayerAnimator : MonoBehaviour
    {
        [SerializeField, Min(0f)] private float bobAmplitude = 0.06f;
        [SerializeField, Min(0.1f)] private float bobFrequency = 9f;
        [SerializeField, Min(0f)] private float leanAngle = 7f;

        private PlayerMotor motor;
        private PlayerInputRouter input;
        private Transform body;
        private Vector3 basePosition;
        private Vector3 baseScale;
        private float attackKick;
        private float hitPunch;

        private void Awake()
        {
            motor = GetComponent<PlayerMotor>();
            input = GetComponent<PlayerInputRouter>();

            // Le corps = le premier enfant possédant un Renderer (la capsule).
            foreach (Transform child in transform)
            {
                if (child.GetComponent<Renderer>() != null)
                {
                    body = child;
                    break;
                }
            }

            if (body == null)
                body = transform;

            basePosition = body.localPosition;
            baseScale = body.localScale;
        }

        private void Update()
        {
            if (body == null)
                return;

            float dt = Time.deltaTime;

            // Respiration au repos.
            float breathe = Mathf.Sin(Time.time * 1.6f) * 0.012f;

            // Bob de marche.
            bool moving = motor != null && motor.IsMoving;
            float bob = moving ? Mathf.Sin(Time.time * bobFrequency) * bobAmplitude : 0f;

            body.localPosition = basePosition + new Vector3(0f, bob, 0f);

            // Inclinaison latérale dans les virages.
            float lean = 0f;
            if (moving && input != null)
                lean = -input.Move.x * leanAngle;

            // Coup d'attaque : rotation avant brève.
            if (input != null && input.AttackPressed)
                attackKick = 1f;

            attackKick = Mathf.Max(0f, attackKick - dt * 5f);
            float kickPitch = attackKick * 18f;

            // Impact reçu : punch d'échelle.
            hitPunch = Mathf.Max(0f, hitPunch - dt * 4f);
            float punch = 1f + hitPunch * 0.12f;

            body.localRotation = Quaternion.Euler(kickPitch, 0f, lean);
            body.localScale = new Vector3(
                baseScale.x * (2f - punch) * (1f + breathe),
                baseScale.y * punch * (1f + breathe),
                baseScale.z * (2f - punch) * (1f + breathe));
        }

        /// <summary>À appeler quand le joueur est touché.</summary>
        public void PlayHit()
        {
            hitPunch = 1f;
        }
    }
}
