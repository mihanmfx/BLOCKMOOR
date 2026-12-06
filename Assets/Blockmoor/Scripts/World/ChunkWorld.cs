using System.Collections.Generic;
using UnityEngine;

namespace Blockmoor {
    // Starter chunk terrain. Chunks are generated around the local player.
    public class ChunkWorld : MonoBehaviour {
        public int seed = 73021;
        [Range(8,64)] public int chunkSize = 16;
        [Range(1,8)] public int chunkRadius = 3;
        public float heightScale = 8f;
        public float noiseScale = .035f;
        public Material grassMaterial;
        public Material dirtMaterial;
        readonly Dictionary<Vector2Int, GameObject> chunks = new();
        Transform target;

        void Start() {
            var p = GameObject.FindGameObjectWithTag("Player");
            if (p) target = p.transform;
            GenerateAround(Vector2Int.zero);
        }
        void Update() {
            if (!target) {
                var p = GameObject.FindGameObjectWithTag("Player");
                if (p) target = p.transform;
            }
            if (target) {
                var c = new Vector2Int(Mathf.FloorToInt(target.position.x/chunkSize),
                                       Mathf.FloorToInt(target.position.z/chunkSize));
                GenerateAround(c);
            }
        }
        public void GenerateAround(Vector2Int center) {
            for(int x=-chunkRadius;x<=chunkRadius;x++)
            for(int z=-chunkRadius;z<=chunkRadius;z++) {
                var key = center + new Vector2Int(x,z);
                if (!chunks.ContainsKey(key)) chunks[key] = CreateChunk(key);
            }
        }
        GameObject CreateChunk(Vector2Int coord) {
            var root = new GameObject($"Chunk_{coord.x}_{coord.y}");
            root.transform.SetParent(transform);
            root.transform.position = new Vector3(coord.x*chunkSize,0,coord.y*chunkSize);
            var mesh = new Mesh { indexFormat = UnityEngine.Rendering.IndexFormat.UInt32 };
            var verts = new List<Vector3>();
            var tris = new List<int>();
            var uv = new List<Vector2>();
            for(int z=0;z<=chunkSize;z++) for(int x=0;x<=chunkSize;x++) {
                float wx=coord.x*chunkSize+x, wz=coord.y*chunkSize+z;
                float n=Mathf.PerlinNoise((wx+seed)*noiseScale,(wz+seed)*noiseScale);
                verts.Add(new Vector3(x,n*heightScale,z));
                uv.Add(new Vector2(x,z));
            }
            for(int z=0;z<chunkSize;z++) for(int x=0;x<chunkSize;x++) {
                int i=z*(chunkSize+1)+x;
                tris.Add(i); tris.Add(i+chunkSize+1); tris.Add(i+1);
                tris.Add(i+1); tris.Add(i+chunkSize+1); tris.Add(i+chunkSize+2);
            }
            mesh.SetVertices(verts); mesh.SetTriangles(tris,0); mesh.SetUVs(0,uv); mesh.RecalculateNormals();
            var mf=root.AddComponent<MeshFilter>(); mf.sharedMesh=mesh;
            var mr=root.AddComponent<MeshRenderer>(); mr.sharedMaterial=grassMaterial;
            var mc=root.AddComponent<MeshCollider>(); mc.sharedMesh=mesh;
            return root;
        }
    }
}
