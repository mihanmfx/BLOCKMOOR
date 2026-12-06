
using UnityEngine;

namespace Blockmoor
{
    [RequireComponent(typeof(CharacterController))]
    public class ThirdPersonController : MonoBehaviour
    {
        [Header("Movement")]
        public float moveSpeed = 5.5f;
        public float sprintSpeed = 8f;
        public float turnSpeed = 12f;

        [Header("Jump and Gravity")]
        public float gravity = -22f;
        public float jumpHeight = 1.4f;

        [Header("Camera")]
        public Transform cameraTransform;

        [Header("Controls")]
        public bool enableKeyboard = true;

        private CharacterController controller;
        private Vector3 velocity;
        private Vector2 mobileInput;
        private bool mobileSprinting;
        private bool jumpRequested;

        void Awake()
        {
            controller = GetComponent<CharacterController>();
        }

        void Update()
        {
            // Keyboard input
            Vector2 keyboardInput = Vector2.zero;

            if (enableKeyboard)
            {
                keyboardInput.x = Input.GetAxisRaw("Horizontal");
                keyboardInput.y = Input.GetAxisRaw("Vertical");
            }

            // Combine keyboard and mobile controls
            Vector2 input = Vector2.ClampMagnitude(
                keyboardInput + mobileInput, 1f
            );

            // Camera-relative movement
            Vector3 forward = cameraTransform
                ? cameraTransform.forward
                : Vector3.forward;

            Vector3 right = cameraTransform
                ? cameraTransform.right
                : Vector3.right;

            forward.y = 0;
            right.y = 0;

            forward.Normalize();
            right.Normalize();

            Vector3 direction =
                forward * input.y + right * input.x;

            direction = Vector3.ClampMagnitude(direction, 1f);

            // Walking and sprinting
            bool keyboardSprint =
                enableKeyboard && Input.GetKey(KeyCode.LeftShift);

            float speed = (keyboardSprint || mobileSprinting)
                ? sprintSpeed
                : moveSpeed;

            // Smooth character rotation
            if (direction.sqrMagnitude > 0.01f)
            {
                Quaternion targetRotation =
                    Quaternion.LookRotation(direction);

                transform.rotation = Quaternion.Slerp(
                    transform.rotation,
                    targetRotation,
                    turnSpeed * Time.deltaTime
                );
            }

            // Ground detection and jumping
            if (controller.isGrounded && velocity.y < 0)
            {
                velocity.y = -2f;
            }

            bool keyboardJump =
                enableKeyboard && Input.GetButtonDown("Jump");

            if (controller.isGrounded &&
                (keyboardJump || jumpRequested))
            {
                velocity.y = Mathf.Sqrt(
                    jumpHeight * -2f * gravity
                );
            }

            jumpRequested = false;

            // Gravity
            velocity.y += gravity * Time.deltaTime;

            // Apply all movement
            Vector3 movement =
                direction * speed + Vector3.up * velocity.y;

            controller.Move(movement * Time.deltaTime);
        }

        // Call continuously while joystick is being moved
        public void MobileMove(Vector2 input)
        {
            mobileInput = Vector2.ClampMagnitude(input, 1f);
        }

        // Call when joystick is released
        public void MobileStop()
        {
            mobileInput = Vector2.zero;
        }

        // Mobile sprint button
        public void MobileSprint(bool active)
        {
            mobileSprinting = active;
        }

        // Mobile jump button
        public void MobileJump()
        {
            jumpRequested = true;
        }
    }
}
