using UnityEngine;

namespace Blockmoor
{
    // Creates simple modular placeholder buildings. Replace with authored 3D prefabs for final art.
    public class BuildingGenerator : MonoBehaviour
    {
        public Vector3 buildingSize = new Vector3(10f, 7f, 8f);
        public int floors = 2;
        public float floorHeight = 3f;
        public Material wallMaterial;
        public Material roofMaterial;
        public bool createWindows = true;

        [ContextMenu("Generate Building")]
        public void GenerateBuilding()
        {
            for (int i = transform.childCount - 1; i >= 0; i--)
            {
                if (Application.isPlaying) Destroy(transform.GetChild(i).gameObject);
                else DestroyImmediate(transform.GetChild(i).gameObject);
            }

            float height = Mathf.Max(1, floors) * floorHeight;
            CreatePart("Main Structure", new Vector3(0, height / 2f, 0),
                new Vector3(buildingSize.x, height, buildingSize.z), wallMaterial);

            CreatePart("Roof", new Vector3(0, height + 0.15f, 0),
                new Vector3(buildingSize.x + 0.3f, 0.3f, buildingSize.z + 0.3f),
                roofMaterial);

            if (createWindows)
            {
                for (int floor = 0; floor < floors; floor++)
                for (int side = -1; side <= 1; side += 2)
                {
                    float y = floor * floorHeight + floorHeight * 0.58f;
                    CreatePart("Front Window", new Vector3(side * buildingSize.x * 0.22f,
                        y, -buildingSize.z / 2f - 0.025f),
                        new Vector3(1.3f, 1.2f, 0.08f), null);
                }
            }
        }

        void CreatePart(string partName, Vector3 localPosition,
            Vector3 size, Material material)
        {
            GameObject part = GameObject.CreatePrimitive(PrimitiveType.Cube);
            part.name = partName;
            part.transform.SetParent(transform, false);
            part.transform.localPosition = localPosition;
            part.transform.localScale = size;
            if (material) part.GetComponent<Renderer>().sharedMaterial = material;
        }
    }
}
