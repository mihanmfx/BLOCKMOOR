using UnityEngine;

namespace Blockmoor {
    public class BlockBuilder : MonoBehaviour {
        public Camera viewCamera;
        public float reach=7f;
        public GameObject blockPrefab;
        public LayerMask buildMask=~0;
        void Update() {
            if(Input.GetMouseButtonDown(0)) PlaceOrMine(false);
            if(Input.GetMouseButtonDown(1)) PlaceOrMine(true);
        }
        void PlaceOrMine(bool place) {
            if(!viewCamera) viewCamera=Camera.main;
            if(!viewCamera || !Physics.Raycast(viewCamera.transform.position,viewCamera.transform.forward,out RaycastHit hit,reach,buildMask)) return;
            if(place && blockPrefab) {
                Vector3 p=hit.point+hit.normal*.5f;
                Instantiate(blockPrefab,new Vector3(Mathf.Round(p.x),Mathf.Round(p.y),Mathf.Round(p.z)),Quaternion.identity);
            } else if(!place && hit.collider.gameObject.CompareTag("BuildBlock")) Destroy(hit.collider.gameObject);
        }
    }
}
