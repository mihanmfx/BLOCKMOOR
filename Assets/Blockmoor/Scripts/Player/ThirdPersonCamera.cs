using UnityEngine;

namespace Blockmoor
{
    public class ThirdPersonCamera : MonoBehaviour
    {
        public Transform target;
        public Vector3 offset = new Vector3(0f, 3.2f, -6f);
        public float followSmoothness = 8f;
        public float lookHeight = 1.5f;
        public float rotationSmoothness = 8f;

        void LateUpdate()
        {
            if (!target) return;
            Vector3 wanted = target.position + target.rotation * offset;
            transform.position = Vector3.Lerp(
                transform.position, wanted, followSmoothness * Time.deltaTime);
            Vector3 lookPoint = target.position + Vector3.up * lookHeight;
            Vector3 direction = lookPoint - transform.position;
            if (direction.sqrMagnitude > 0.001f)
            {
                Quaternion wantedRotation = Quaternion.LookRotation(direction);
                transform.rotation = Quaternion.Slerp(
                    transform.rotation, wantedRotation,
                    rotationSmoothness * Time.deltaTime);
            }
        }
    }
}
