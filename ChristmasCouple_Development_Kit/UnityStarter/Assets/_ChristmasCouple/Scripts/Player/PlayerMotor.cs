using UnityEngine;
using UnityEngine.InputSystem;

namespace ChristmasCouple.Player
{
    [RequireComponent(typeof(CharacterController))]
    public sealed class PlayerMotor : MonoBehaviour
    {
        [Header("Movement")]
        [SerializeField, Min(0f)] private float moveSpeed = 4.5f;
        [SerializeField, Min(0f)] private float rotationSpeed = 12f;
        [SerializeField] private float gravity = -20f;

        [Header("Camera")]
        [SerializeField] private Transform cameraTransform;

        private CharacterController controller;
        private Vector2 virtualInput;
        private float verticalVelocity;

        private void Awake()
        {
            controller = GetComponent<CharacterController>();

            if (cameraTransform == null && Camera.main != null)
                cameraTransform = Camera.main.transform;
        }

        private void Update()
        {
            Vector2 input = ReadInput();

            Vector3 forward = cameraTransform != null
                ? cameraTransform.forward
                : Vector3.forward;

            Vector3 right = cameraTransform != null
                ? cameraTransform.right
                : Vector3.right;

            forward.y = 0f;
            right.y = 0f;
            forward.Normalize();
            right.Normalize();

            Vector3 direction = forward * input.y + right * input.x;
            direction = Vector3.ClampMagnitude(direction, 1f);

            if (direction.sqrMagnitude > 0.001f)
            {
                Quaternion target = Quaternion.LookRotation(direction);
                transform.rotation = Quaternion.Slerp(
                    transform.rotation,
                    target,
                    rotationSpeed * Time.deltaTime);
            }

            if (controller.isGrounded && verticalVelocity < 0f)
                verticalVelocity = -2f;

            verticalVelocity += gravity * Time.deltaTime;

            Vector3 velocity =
                direction * moveSpeed + Vector3.up * verticalVelocity;

            controller.Move(velocity * Time.deltaTime);
        }

        private Vector2 ReadInput()
        {
            Vector2 result = virtualInput;

            if (Keyboard.current != null)
            {
                Vector2 keyboard = Vector2.zero;

                if (Keyboard.current.wKey.isPressed) keyboard.y += 1f;
                if (Keyboard.current.sKey.isPressed) keyboard.y -= 1f;
                if (Keyboard.current.dKey.isPressed) keyboard.x += 1f;
                if (Keyboard.current.aKey.isPressed) keyboard.x -= 1f;

                if (keyboard.sqrMagnitude > 0f)
                    result = keyboard.normalized;
            }

            return Vector2.ClampMagnitude(result, 1f);
        }

        // Connect this method to a virtual joystick callback.
        public void SetMoveInput(Vector2 input)
        {
            virtualInput = Vector2.ClampMagnitude(input, 1f);
        }

        public void StopMovement()
        {
            virtualInput = Vector2.zero;
        }
    }
}
