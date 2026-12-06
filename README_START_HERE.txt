BLOCKMOOR 3.0 — SHERU BHAI EDITION (UNITY STARTER PROJECT)
Target: Android + Windows PC
Suggested editor: Unity 6 LTS (6000.0.x)

OPEN THE PROJECT
1. Install Unity Hub on a Windows PC.
2. Install Unity 6 LTS and modules: Android Build Support (SDK/NDK + OpenJDK), Windows Build Support (IL2CPP).
3. Extract this ZIP.
4. Unity Hub > Add > select the extracted Blockmoor_Unity_3_0 folder.
5. Open the project and allow Package Manager to resolve packages.
6. Create a scene named Main, add a Plane or generated terrain, a Directional Light, Camera, and an empty GameObject with GameBootstrap and ChunkWorld.
7. Create a Player GameObject with Tag=Player, CharacterController, ThirdPersonController, Health, and SheruBhaiAvatar. Add a camera and assign cameraTransform.
8. Create prefabs for blocks, enemies, boss, villagers, and BMW car; attach the included scripts as appropriate.
9. For networking, add NetworkManager + UnityTransport to the scene, register the player prefab as a Network Prefab, and add NetworkObject + NetworkPlayerState to it. Add LanNetworkLauncher to a UI object.
10. Build Android and Windows separately from File > Build Profiles.

LAN MULTIPLAYER
- Host device: call LanNetworkLauncher.StartHost().
- Client device: call StartClient("HOST_LAN_IPV4"), e.g. 192.168.1.20.
- All devices must share the same Wi-Fi router/hotspot. Internet is not required after packages are installed.
- Allow the game through the host PC firewall on the selected UDP port (default 7777).
- Unity Netcode starter synchronizes NetworkVariables on NetworkObjects. Add NetworkTransform and server-authoritative gameplay logic to sync movement, world edits, inventories and AI entities safely.

SHERU BHAI MODEL
The included SheruBhaiAvatar builds a simple procedural placeholder lion-like character from Unity primitives. It is not the user's original image and is not a professional rigged lion model. Import a licensed/owned FBX model with a humanoid or generic skeleton, create an Animator Controller with Idle/Walk/Run/Jump/Attack clips, then replace the placeholder component.

BMW M4 COMPETITION
BMWM4VehicleController is a starter Rigidbody driving controller. Import a legally obtained BMW M4 Competition 3D model, add Rigidbody, colliders, wheel colliders, seats and camera follow. This package does not include BMW trademarks/model files or a finished vehicle mesh.

IMPORTANT IMPLEMENTATION STATUS
This is a Unity C# source scaffold, not a finished game. It includes starter scripts for chunked procedural terrain, player movement, primitive Sheru placeholder, block placement/mining, vehicle Rigidbody control, villager waypoint movement, enemy/boss health and pursuit, health, and Netcode LAN launch/state variables.
Not yet included: finished Unity scenes/prefabs/materials/FBX/animations/audio, infinite chunk unloading/streaming, save/load system, complete inventory/crafting UI, robust server-authoritative block and inventory replication, boss attack patterns, vehicle wheel physics, polished touch UI, or tested APK/EXE.
The project has not been opened or compiled in Unity in this environment. Treat it as source starter kit; resolve any package/API differences in your installed Unity version.
