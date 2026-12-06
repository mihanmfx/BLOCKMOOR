using UnityEngine;

namespace Blockmoor
{
    [RequireComponent(typeof(CharacterController))]
    public class ThirdPersonController : MonoBehaviour
    {
        public float moveSpeed = 5.5f;
        public float sprintSpeed = 8f;
        public float turnSpeed = 12f;
        public float gravity = -22f;
        public float jumpHeight = 1.4f;
        public Transform cameraTransform;
        public bool enableKeyboard = true;

        CharacterController controller;
        Vector3 verticalVelocity;
        Vector2 mobileInput;
        bool mobileSprinting;
        bool jumpRequested;

        void Awake() { controller = GetComponent<CharacterController>(); }

        void Update()
        {
            Vector2 keys = Vector2.zero;
            if (enableKeyboard)
            {
                keys.x = Input.GetAxisRaw("Horizontal");
                keys.y = Input.GetAxisRaw("Vertical");
            }

            Vector2 input = Vector2.ClampMagnitude(keys + mobileInput, 1f);
            Vector3 forward = cameraTransform ? cameraTransform.forward : Vector3.forward;
            Vector3 right = cameraTransform ? cameraTransform.right : Vector3.right;
            forward.y = 0f; right.y = 0f;
            forward.Normalize(); right.Normalize();

            Vector3 direction = Vector3.ClampMagnitude(forward * input.y + right * input.x, 1f);
            bool sprint = mobileSprinting ||
                (enableKeyboard && Input.GetKey(KeyCode.LeftShift));
            float speed = sprint ? sprintSpeed : moveSpeed;

            if (direction.sqrMagnitude > 0.001f)
            {
                Quaternion target = Quaternion.LookRotation(direction);
                transform.rotation = Quaternion.Slerp(
                    transform.rotation, target, turnSpeed * Time.deltaTime);
            }

            if (controller.isGrounded && verticalVelocity.y < 0f)
                verticalVelocity.y = -2f;

            bool keyJump = enableKeyboard && Input.GetButtonDown("Jump");
            if (controller.isGrounded && (keyJump || jumpRequested))
                verticalVelocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);

            jumpRequested = false;
            verticalVelocity.y += gravity * Time.deltaTime;

            Vector3 motion = direction * speed + Vector3.up * verticalVelocity.y;
            controller.Move(motion * Time.deltaTime);
        }

        public void MobileMove(Vector2 input) { mobileInput = Vector2.ClampMagnitude(input, 1f); }
        public void MobileStop() { mobileInput = Vector2.zero; }
        public void MobileSprint(bool active) { mobileSprinting = active; }
        public void MobileJump() { jumpRequested = true; }
    }
}
