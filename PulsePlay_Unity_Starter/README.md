# PulsePlay — Unity Android Multiplayer Sandbox (Starter)

This is a starter source project, not a compiled APK. It targets Unity 2022.3 LTS or newer and Photon Fusion 2 Shared Mode.

## What is included
- Runtime bootstrap for a small 3D sandbox scene
- Photon Fusion Shared Mode session join/create
- Networked player capsule with keyboard and mobile touch movement
- Networked block placement and removal
- Basic on-screen mobile controls and connection status
- Editor setup helper that creates the starter scene and network prefabs

## What you need
1. Install Unity Hub and a Unity 2022.3 LTS (or newer compatible) editor.
2. Add the Android Build Support module (Android SDK & NDK Tools + OpenJDK).
3. Create a free Photon account at https://dashboard.photonengine.com/
4. Create a **Photon Fusion 2** application and copy its App ID.
5. Import the Photon Fusion 2 SDK into this Unity project using Photon’s official instructions:
   https://doc.photonengine.com/fusion/current/getting-started/sdk-download
6. Open `Assets/PulsePlay/Editor/PulsePlaySetup.cs` and use the Unity menu:
   **PulsePlay > Create Starter Scene & Prefabs**
7. Open `Assets/PulsePlay/Scenes/PulsePlay.unity` and enter your Fusion App ID in the `PulsePlayLauncher` component's `App Id` field.
8. In the Fusion `NetworkProjectConfig` asset, add the generated `PlayerNetworkPrefab` and `BuildBlockNetworkPrefab` to the Network Prefabs list/table. Fusion's inspector layout can vary by SDK version.
9. Press Play in Unity. Use the on-screen controls or WASD + mouse. To test multiplayer, run a second build/device with the same App ID and room name.
10. For Android: File > Build Settings > Android > Switch Platform > Build.

## Important networking note
Fusion Shared Mode is hosted by Photon Cloud for session connectivity, but each player's device has authority over its own avatar and placed objects. This is suitable for a casual sandbox prototype, not a cheat-resistant competitive game. A trusted authoritative server would be needed for stronger moderation and game-state security.

## Android publishing
You must configure your own package identifier, app icon, signing key, privacy policy, and store listing before publishing. Never put private credentials or service secrets in client code. The Photon App ID is a client application identifier, not a server secret.

## Current prototype limits
- The world is a simple flat sandbox, not a finished open world.
- Chat is intentionally not included yet.
- No persistence: placed blocks and room state reset when the session ends.
- Basic movement and touch controls need device testing and tuning.
- You must install Fusion 2 yourself; it is not redistributed in this starter archive.

## Troubleshooting
- **No connection:** confirm the Fusion App ID, internet connection, and Photon dashboard app type.
- **Player/block prefab not found:** add both generated prefabs to the Fusion NetworkProjectConfig prefab table.
- **Android build unavailable:** install Android Build Support through Unity Hub.
- **Two clients don't meet:** make sure both use the same App ID and exact same room name, and use Shared Mode.
