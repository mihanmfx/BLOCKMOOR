using UnityEngine;

namespace Blockmoor
{
    [RequireComponent(typeof(MeshRenderer), typeof(MeshFilter))]
    public class RoadSegment : MonoBehaviour
    {
        public float width = 8f;
        public float length = 30f;
        public float thickness = 0.2f;

        void Reset()
        {
            transform.localScale = new Vector3(width, thickness, length);
        }

        [ContextMenu("Apply Road Dimensions")]
        public void ApplyDimensions()
        {
            transform.localScale = new Vector3(width, thickness, length);
        }
    }
}
