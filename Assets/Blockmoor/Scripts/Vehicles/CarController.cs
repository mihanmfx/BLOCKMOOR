using UnityEngine;

namespace Blockmoor
{
    [RequireComponent(typeof(Rigidbody))]
    public class CarController : MonoBehaviour
    {
        [Header("Wheel Colliders")]
        public WheelCollider frontLeft;
        public WheelCollider frontRight;
        public WheelCollider rearLeft;
        public WheelCollider rearRight;

        [Header("Wheel Meshes")]
        public Transform frontLeftMesh;
        public Transform frontRightMesh;
        public Transform rearLeftMesh;
        public Transform rearRightMesh;

        [Header("Tuning")]
        public float motorTorque = 1600f;
        public float brakeTorque = 3000f;
        public float maxSteerAngle = 30f;
        public float downforce = 60f;
        public float maxSpeedKph = 180f;

        Rigidbody body;
        float steering;
        float throttle;
        float braking;

        void Awake()
        {
            body = GetComponent<Rigidbody>();
            body.centerOfMass = new Vector3(0f, -0.45f, 0f);
        }

        void FixedUpdate()
        {
            if (!frontLeft || !frontRight || !rearLeft || !rearRight) return;

            float speedKph = body.velocity.magnitude * 3.6f;
            float torque = speedKph < maxSpeedKph ? throttle * motorTorque : 0f;

            frontLeft.steerAngle = steering * maxSteerAngle;
            frontRight.steerAngle = steering * maxSteerAngle;

            rearLeft.motorTorque = torque;
            rearRight.motorTorque = torque;

            float brake = braking * brakeTorque;
            frontLeft.brakeTorque = brake;
            frontRight.brakeTorque = brake;
            rearLeft.brakeTorque = brake;
            rearRight.brakeTorque = brake;

            body.AddForce(-transform.up * downforce * body.velocity.magnitude);
            UpdateWheel(frontLeft, frontLeftMesh);
            UpdateWheel(frontRight, frontRightMesh);
            UpdateWheel(rearLeft, rearLeftMesh);
            UpdateWheel(rearRight, rearRightMesh);
        }

        public void SetDriveInput(float steer, float drive, float brake)
        {
            steering = Mathf.Clamp(steer, -1f, 1f);
            throttle = Mathf.Clamp(drive, -1f, 1f);
            braking = Mathf.Clamp01(brake);
        }

        void UpdateWheel(WheelCollider wheel, Transform mesh)
        {
            if (!wheel || !mesh) return;
            wheel.GetWorldPose(out Vector3 position, out Quaternion rotation);
            mesh.SetPositionAndRotation(position, rotation);
        }
    }
}
