using Fusion;
using Fusion.Sockets;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PulsePlayLauncher : MonoBehaviour, INetworkRunnerCallbacks
{
    [Header("Photon Fusion 2")]
    [SerializeField] private string appId = "";
    [SerializeField] private string roomName = "PulsePlaySandbox";
    [SerializeField] private NetworkPrefabRef playerPrefab;
    [SerializeField] private NetworkPrefabRef blockPrefab;

    [Header("World")]
    [SerializeField] private int initialPlatformSize = 36;
    [SerializeField] private float spawnHeight = 1.2f;

    private NetworkRunner runner;
    private bool starting;
    private string status = "Ready";
    private string playerName = "Player";

    public string Status => status;

    private void Awake()
    {
        Application.targetFrameRate = 60;
        if (string.IsNullOrWhiteSpace(playerName))
            playerName = "Player" + UnityEngine.Random.Range(100, 999);
    }

    public async void JoinSandbox()
    {
        if (starting || runner != null) return;
        if (string.IsNullOrWhiteSpace(appId))
        {
            status = "Add your Photon Fusion App ID in the Inspector.";
            return;
        }

        starting = true;
        status = "Connecting to Photon Cloud...";
        runner = gameObject.AddComponent<NetworkRunner>();
        runner.ProvideInput = true;
        runner.AddCallbacks(this);

        var sceneManager = gameObject.AddComponent<NetworkSceneManagerDefault>();
        var result = await runner.StartGame(new StartGameArgs
        {
            GameMode = GameMode.Shared,
            SessionName = string.IsNullOrWhiteSpace(roomName) ? "PulsePlaySandbox" : roomName,
            Scene = SceneRef.FromIndex(SceneManager.GetActiveScene().buildIndex),
            SceneManager = sceneManager
        });

        starting = false;
        if (!result.Ok)
        {
            status = "Connection failed: " + result.ShutdownReason;
            runner = null;
            return;
        }

        status = "Connected — room: " + roomName;
    }

    public void LeaveSandbox()
    {
        if (runner != null) runner.Shutdown();
    }

    public void SpawnPlayer()
    {
        if (runner == null || !runner.IsRunning) return;
        Vector3 pos = new Vector3(
            UnityEngine.Random.Range(-4f, 4f),
            spawnHeight,
            UnityEngine.Random.Range(-4f, 4f));
        runner.Spawn(playerPrefab, pos, Quaternion.identity);
    }

    public void PlaceBlock(Vector3 position)
    {
        if (runner == null || !runner.IsRunning) return;
        Vector3 snapped = new Vector3(
            Mathf.Round(position.x), Mathf.Round(position.y), Mathf.Round(position.z));
        runner.Spawn(blockPrefab, snapped, Quaternion.identity);
    }

    public void RemoveBlock(NetworkObject block)
    {
        if (runner != null && runner.IsRunning && block != null && block.HasStateAuthority)
            runner.Despawn(block);
    }

    public void OnPlayerJoined(NetworkRunner r, PlayerRef player)
    {
        if (player == r.LocalPlayer) SpawnPlayer();
        status = "Players online: " + r.ActivePlayers.Count;
    }

    public void OnPlayerLeft(NetworkRunner r, PlayerRef player)
    {
        status = "Players online: " + r.ActivePlayers.Count;
    }

    public void OnShutdown(NetworkRunner r, ShutdownReason reason)
    {
        status = "Disconnected: " + reason;
        runner = null;
    }

    public void OnConnectedToServer(NetworkRunner r) { status = "Connected to Photon Cloud."; }
    public void OnDisconnectedFromServer(NetworkRunner r, NetDisconnectReason reason) { status = "Disconnected: " + reason; }
    public void OnConnectRequest(NetworkRunner r, NetworkRunnerCallbackArgs.ConnectRequest request, byte[] token) { request.Accept(); }
    public void OnConnectFailed(NetworkRunner r, NetAddress remoteAddress, NetConnectFailedReason reason) { status = "Connect failed: " + reason; }
    public void OnUserSimulationMessage(NetworkRunner r, SimulationMessagePtr message) { }
    public void OnSessionListUpdated(NetworkRunner r, List<SessionInfo> sessionList) { }
    public void OnCustomAuthenticationResponse(NetworkRunner r, Dictionary<string, object> data) { }
    public void OnHostMigration(NetworkRunner r, HostMigrationToken hostMigrationToken) { status = "Host migration requested."; }
    public void OnReliableDataReceived(NetworkRunner r, PlayerRef player, ReliableKey key, ArraySegment<byte> data) { }
    public void OnReliableDataProgress(NetworkRunner r, PlayerRef player, ReliableKey key, float progress) { }
    public void OnInput(NetworkRunner r, NetworkInput input) { }
    public void OnInputMissing(NetworkRunner r, PlayerRef player, NetworkInput input) { }
    public void OnObjectExitAOI(NetworkRunner r, NetworkObject obj, PlayerRef player) { }
    public void OnObjectEnterAOI(NetworkRunner r, NetworkObject obj, PlayerRef player) { }
}
