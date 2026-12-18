using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using ChristmasCouple.Core;
using ChristmasCouple.UI;

#pragma warning disable UAL0010, UAL0013 // Gestion manuelle du lifecycle statique.

namespace ChristmasCouple.Player
{
    /// <summary>
    /// Routeur d'entrée (TDD §5 Player : PlayerInputRouter).
    /// Clavier/souris (bureau, test) + tactile (joystick virtuel et boutons).
    /// ZQSD et WASD supportés.
    /// </summary>
    public sealed class PlayerInputRouter : MonoBehaviour
    {
        public static PlayerInputRouter Instance { get; private set; }

        public Vector2 Move { get; private set; }
        public Vector2 LookDelta { get; private set; }
        public Vector2 JoystickVisual { get; private set; }

        public bool AttackPressed { get; private set; }
        public bool AttackHeld { get; private set; }
        public bool DodgePressed { get; private set; }
        public bool AbilityPressed { get; private set; }
        public bool InteractPressed { get; private set; }

        private int joystickTouchId = -1;
        private Vector2 joystickOrigin;

        private bool pendingAttack;
        private bool pendingDodge;
        private bool pendingAbility;
        private bool pendingInteract;

        private void Awake()
        {
            Instance = this;
        }

        private void Update()
        {
            LookDelta = Vector2.zero;

            bool playing = GameManager.Instance == null || GameManager.Instance.State == GameState.Playing;
            if (!playing)
            {
                Move = Vector2.zero;
                JoystickVisual = Vector2.zero;
                AttackPressed = AttackHeld = DodgePressed = AbilityPressed = InteractPressed = false;
                pendingAttack = pendingDodge = pendingAbility = pendingInteract = false;
                return;
            }

            Vector2 move = Vector2.zero;
            bool attackPressed = false;
            bool attackHeld = false;
            bool dodge = false;
            bool ability = false;
            bool interact = false;

            // --- Clavier ---
            Keyboard keyboard = Keyboard.current;
            if (keyboard != null)
            {
                if (keyboard.wKey.isPressed || keyboard.zKey.isPressed) move.y += 1f;
                if (keyboard.sKey.isPressed) move.y -= 1f;
                if (keyboard.dKey.isPressed) move.x += 1f;
                if (keyboard.aKey.isPressed || keyboard.qKey.isPressed) move.x -= 1f;

                attackHeld |= keyboard.kKey.isPressed;
                attackPressed |= keyboard.kKey.wasPressedThisFrame;
                dodge |= keyboard.spaceKey.wasPressedThisFrame;
                ability |= keyboard.lKey.wasPressedThisFrame;
                interact |= keyboard.eKey.wasPressedThisFrame;
            }

            // --- Souris (bureau / test dans l'éditeur) ---
            Mouse mouse = Mouse.current;
            if (mouse != null)
            {
                attackHeld |= mouse.leftButton.isPressed;
                attackPressed |= mouse.leftButton.wasPressedThisFrame;

                if (mouse.rightButton.isPressed)
                    LookDelta += mouse.delta.ReadValue() * 0.6f;
            }

            // --- Tactile ---
            Touchscreen touchscreen = Touchscreen.current;
            if (touchscreen != null)
            {
                for (int i = 0; i < touchscreen.touches.Count; i++)
                {
                    TouchControl touch = touchscreen.touches[i];
                    UnityEngine.InputSystem.TouchPhase phase = touch.phase.ReadValue();
                    Vector2 position = touch.position.ReadValue();
                    int id = touch.touchId.ReadValue();

                    if (phase == UnityEngine.InputSystem.TouchPhase.Began)
                    {
                        if (TouchLayout.JoystickZone.Contains(position))
                        {
                            joystickTouchId = id;
                            joystickOrigin = position;
                        }
                        else if (TouchLayout.AttackButton.Contains(position)) pendingAttack = true;
                        else if (TouchLayout.DodgeButton.Contains(position)) pendingDodge = true;
                        else if (TouchLayout.AbilityButton.Contains(position)) pendingAbility = true;
                        else if (TouchLayout.InteractButton.Contains(position)) pendingInteract = true;
                    }
                    else if (id == joystickTouchId)
                    {
                        if (phase == UnityEngine.InputSystem.TouchPhase.Ended ||
                            phase == UnityEngine.InputSystem.TouchPhase.Canceled)
                        {
                            joystickTouchId = -1;
                            joystickOrigin = Vector2.zero;
                        }
                    }
                    else if (phase == UnityEngine.InputSystem.TouchPhase.Moved &&
                             position.x > Screen.width * 0.45f)
                    {
                        // Glisser sur la droite de l'écran pilote la caméra (GDD §11).
                        LookDelta += touch.delta.ReadValue();
                    }
                }
            }

            // Vecteur du joystick virtuel
            if (joystickTouchId != -1 && touchscreen != null)
            {
                Vector2 knob = Vector2.zero;
                for (int i = 0; i < touchscreen.touches.Count; i++)
                {
                    TouchControl touch = touchscreen.touches[i];
                    if (touch.touchId.ReadValue() == joystickTouchId)
                    {
                        knob = touch.position.ReadValue() - joystickOrigin;
                        break;
                    }
                }

                knob = Vector2.ClampMagnitude(knob, TouchLayout.JoystickRadius);
                JoystickVisual = knob / TouchLayout.JoystickRadius;
                move += JoystickVisual;
            }
            else
            {
                JoystickVisual = Vector2.zero;
            }

            Move = Vector2.ClampMagnitude(move, 1f);

            AttackPressed = attackPressed || pendingAttack;
            AttackHeld = attackHeld || pendingAttack;
            DodgePressed = dodge || pendingDodge;
            AbilityPressed = ability || pendingAbility;
            InteractPressed = interact || pendingInteract;

            pendingAttack = false;
            pendingDodge = false;
            pendingAbility = false;
            pendingInteract = false;
        }
    }
}
