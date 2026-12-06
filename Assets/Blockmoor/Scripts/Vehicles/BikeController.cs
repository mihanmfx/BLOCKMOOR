using UnityEngine;

namespace Blockmoor
{
    [RequireComponent(typeof(Rigidbody))]
    public class BikeController : MonoBehaviour
    {
        public float acceleration = 900f;
        public float maxSpeed = 35f;
        public float steeringTorque = 7f;
        public float brakeStrength = 8f;
        public Transform visualBody;

        Rigidbody body;
        float steer;
        float throttle;
        float brake;

        void Awake()
        {
            body = GetComponent<Rigidbody>();
            body.centerOfMass = new Vector3(0f, -0.35f, 0f);
        }

        void FixedUpdate()
        {
            if (body.velocity.magnitude < maxSpeed)
                body.AddForce(transform.forward * throttle * acceleration * Time.fixedDeltaTime,
                    ForceMode.Acceleration);

            body.AddTorque(Vector3.up * steer * steeringTorque, ForceMode.Acceleration);

            if (brake > 0f)
                body.velocity = Vector3.Lerp(body.velocity, Vector3.zero,
                    brake * brakeStrength * Time.fixedDeltaTime);

            // Simple visual lean only; a production bike needs tuned suspension and balance physics.
            if (visualBody)
            {
                Quaternion lean = Quaternion.Euler(0f, 0f, -steer * 18f);
                visualBody.localRotation = Quaternion.Slerp(
                    visualBody.localRotation, lean, 5f * Time.fixedDeltaTime);
            }
        }

        public void SetDriveInput(float steering, float drive, float braking)
        {
            steer = Mathf.Clamp(steering, -1f, 1f);
            throttle = Mathf.Clamp(drive, -1f, 1f);
            brake = Mathf.Clamp01(braking);
        }
    }
}
