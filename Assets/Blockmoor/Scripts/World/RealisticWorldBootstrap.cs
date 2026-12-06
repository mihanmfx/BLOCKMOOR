using UnityEngine;

namespace Blockmoor
{
    // Optional test-scene helper. Creates basic ground and placeholder building blocks.
    public class RealisticWorldBootstrap : MonoBehaviour
    {
        public int buildingCount = 8;
        public float streetSpacing = 24f;

        [ContextMenu("Create Placeholder Test Town")]
        public void CreatePlaceholderTestTown()
        {
            GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
            ground.name = "Town Ground";
            ground.transform.position = Vector3.zero;
            ground.transform.localScale = new Vector3(12f, 1f, 12f);

            for (int i = 0; i < buildingCount; i++)
            {
                GameObject building = new GameObject("Building Placeholder " + (i + 1));
                building.transform.position = new Vector3(
                    (i % 4) * streetSpacing - 36f, 0f,
                    (i / 4) * streetSpacing + 15f);
                BuildingGenerator generator = building.AddComponent<BuildingGenerator>();
                generator.floors = Random.Range(1, 4);
                generator.GenerateBuilding();
            }
        }
    }
}
