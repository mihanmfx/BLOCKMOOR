using UnityEngine;

namespace Blockmoor {
    [RequireComponent(typeof(CharacterController))]
    public class ThirdPersonController : MonoBehaviour {
        public float moveSpeed = 5.5f, sprintSpeed = 8f, turnSpeed = 12f, gravity = -22f, jumpHeight = 1.4f;
        public Transform cameraTransform;
        CharacterController controller;
        Vector3 velocity;
        void Awake() { controller=GetComponent<CharacterController>(); }
        void Update() {
            float h=Input.GetAxisRaw("Horizontal"), v=Input.GetAxisRaw("Vertical");
            Vector3 forward=cameraTransform ? cameraTransform.forward : Vector3.forward;
            Vector3 right=cameraTransform ? cameraTransform.right : Vector3.right;
            forward.y=0; right.y=0; forward.Normalize(); right.Normalize();
            Vector3 dir=(forward*v+right*h).normalized;
            if(dir.sqrMagnitude>.01f) {
                transform.rotation=Quaternion.Slerp(transform.rotation,Quaternion.LookRotation(dir),turnSpeed*Time.deltaTime);
                controller.Move(dir*(Input.GetKey(KeyCode.LeftShift)?sprintSpeed:moveSpeed)*Time.deltaTime);
            }
            if(controller.isGrounded && velocity.y<0) velocity.y=-2f;
            if(controller.isGrounded && Input.GetButtonDown("Jump")) velocity.y=Mathf.Sqrt(jumpHeight*-2f*gravity);
            velocity.y+=gravity*Time.deltaTime;
            controller.Move(velocity*Time.deltaTime);
        }
        // Mobile UI can call these public methods from on-screen buttons/joystick.
        public void MobileMove(Vector2 input) {
            Vector3 d=new Vector3(input.x,0,input.y);
            controller.Move(d*moveSpeed*Time.deltaTime);
            if(d.sqrMagnitude>.01f) transform.rotation=Quaternion.LookRotation(d);
        }
    }
}
