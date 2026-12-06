using UnityEngine;

namespace Blockmoor {
    // Procedural placeholder avatar so the project runs before the final lion FBX is imported.
    // Replace this with the user's approved rigged Sheru Bhai FBX and Animator Controller.
    public class SheruBhaiAvatar : MonoBehaviour {
        public Material bodyMaterial, maneMaterial, accentMaterial;
        void Start() {
            BuildPart("Body",PrimitiveType.Capsule,new Vector3(0,1.05f,0),new Vector3(.8f,1.05f,.55f),bodyMaterial);
            BuildPart("Mane",PrimitiveType.Sphere,new Vector3(0,2.05f,0),new Vector3(1.05f,1.05f,.85f),maneMaterial);
            BuildPart("Head",PrimitiveType.Sphere,new Vector3(0,2.15f,.42f),new Vector3(.58f,.58f,.55f),bodyMaterial);
            BuildPart("Muzzle",PrimitiveType.Sphere,new Vector3(0,1.98f,.83f),new Vector3(.35f,.22f,.25f),accentMaterial);
            BuildPart("LeftEye",PrimitiveType.Sphere,new Vector3(-.22f,2.24f,.88f),new Vector3(.10f,.07f,.06f),accentMaterial);
            BuildPart("RightEye",PrimitiveType.Sphere,new Vector3(.22f,2.24f,.88f),new Vector3(.10f,.07f,.06f),accentMaterial);
            BuildPart("SuitChest",PrimitiveType.Cube,new Vector3(0,1.4f,.3f),new Vector3(.65f,.6f,.12f),bodyMaterial);
            BuildPart("GoldPendant",PrimitiveType.Sphere,new Vector3(0,1.15f,.39f),new Vector3(.13f,.18f,.06f),accentMaterial);
            for(int i=0;i<4;i++) {
                float x=i%2==0?-.28f:.28f, z=i<2?-.22f:.22f;
                BuildPart("Leg"+i,PrimitiveType.Capsule,new Vector3(x,.45f,z),new Vector3(.22f,.55f,.22f),bodyMaterial);
            }
        }
        void BuildPart(string n,PrimitiveType type,Vector3 pos,Vector3 scale,Material mat) {
            var g=GameObject.CreatePrimitive(type); g.name=n; g.transform.SetParent(transform,false);
            g.transform.localPosition=pos; g.transform.localScale=scale;
            var col=g.GetComponent<Collider>(); if(col) Destroy(col);
            if(mat) g.GetComponent<Renderer>().sharedMaterial=mat;
        }
    }
}
