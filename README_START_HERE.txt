BLOCKMOOR 3.0 — SHERU BHAI EDITION
Realistic 3D Unity Android/PC starter upgrade

IMPORTANT
This is an expanded Unity source-code starter project, NOT a finished playable game or a ready APK.
It includes gameplay scripts and a Unity folder structure for:
- Third-person player movement and follow camera
- Rigidbody/WheelCollider car controller
- Rigidbody motorcycle starter controller
- NPC wandering (requires a baked NavMesh)
- Procedural modular building placeholders
- Simple road segment placement
- Basic world demo bootstrap

REALISTIC 3D ASSETS
The ZIP does not contain finished realistic BMW/KTM vehicle meshes, rigged human models,
photorealistic buildings, licensed brand assets, animation packs, or high-resolution textures.
Those must be imported separately (use properly licensed assets). The scripts can control
compatible models after their colliders, wheel colliders, rigs and references are configured.

PHONE-ONLY WORKFLOW
Acode can edit scripts; Termux can commit and push to GitHub.
A full Unity Editor is still required to create scenes/prefabs, import models, bake NavMesh,
configure WheelColliders, test physics and build an Android APK/AAB. Unity Editor does not
run as a full editor natively on Android.

RECOMMENDED UNITY VERSION
Unity 6 LTS / Unity 6.x. Open this folder as a Unity project on a supported desktop/cloud PC.
Install Android Build Support, Android SDK & NDK Tools, and OpenJDK through Unity Hub.

FIRST SETUP IN UNITY
1. Create a new 3D (URP) project, or open this project folder in Unity Hub.
2. Copy/import the Assets folder and Packages/manifest.json into the project if needed.
3. Create a scene named MainWorld and save it under Assets/Blockmoor/Scenes.
4. Create a Player object with CharacterController and ThirdPersonController.
5. Add ThirdPersonCamera to the Main Camera and assign Player as Target.
6. Create a car prefab with Rigidbody, four WheelColliders and four wheel mesh transforms;
   attach CarController and assign all references.
7. Create a bike prefab with Rigidbody, colliders and BikeController.
8. Add NavMeshSurface to walkable ground, bake it, then add NPCWander to NPC prefabs.
9. Add BuildingGenerator to empty GameObjects and configure dimensions/materials.
10. Test in Editor before building Android.

ANDROID NOTES
Use touch UI buttons/joystick and call:
- ThirdPersonController.MobileMove(Vector2)
- ThirdPersonController.MobileStop()
- ThirdPersonController.MobileSprint(bool)
- ThirdPersonController.MobileJump()
- CarController.SetDriveInput(float steering, float throttle, float brake)
- BikeController.SetDriveInput(float steering, float throttle, float brake)

This is a foundation for development. It does not yet include save/load, full vehicle enter/exit,
traffic AI, multiplayer synchronization, final art, missions, or production-ready optimization.
