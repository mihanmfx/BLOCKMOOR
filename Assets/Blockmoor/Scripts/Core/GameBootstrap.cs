using UnityEngine;
using Unity.Netcode;

namespace Blockmoor {
    public class GameBootstrap : MonoBehaviour {
        [Header("World")]
        public int worldSeed = 73021;
        public Transform playerSpawn;
        public GameObject playerPrefab;
        public GameObject terrainChunkPrefab;
        public int initialChunkRadius = 2;

        void Start() {
            if (playerSpawn == null) {
                var spawn = new GameObject("PlayerSpawn");
                spawn.transform.position = new Vector3(0, 4, 0);
                playerSpawn = spawn.transform;
            }
            var terrain = FindObjectOfType<ChunkWorld>();
            if (terrain == null) {
                var go = new GameObject("ChunkWorld");
                terrain = go.AddComponent<ChunkWorld>();
                terrain.seed = worldSeed;
                terrain.chunkRadius = initialChunkRadius;
            }
            if (NetworkManager.Singleton == null && playerPrefab != null) {
                Instantiate(playerPrefab, playerSpawn.position, Quaternion.identity);
            }
        }
    }
}
