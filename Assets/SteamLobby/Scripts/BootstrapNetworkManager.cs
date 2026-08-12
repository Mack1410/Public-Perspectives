using FishNet.Connection;
using FishNet.Managing.Scened;
using FishNet.Managing.Server;
using FishNet.Object;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;

public class BootstrapNetworkManager : NetworkBehaviour
{
    private static BootstrapNetworkManager instance;

    private void Awake() => instance = this;

    public static void OnClientConnect()
    {
        if (!instance.IsServer) instance.SetStartServer();
    }

    public static void ChangeNetworkScene(string sceneName, string[] scenesToClose)
    {
        instance.CloseScenes(scenesToClose);

        SceneLoadData sceneLoadData = new SceneLoadData(sceneName);
        NetworkConnection[] connections = instance.ServerManager.Clients.Values.ToArray();

        instance.SceneManager.LoadConnectionScenes(connections, sceneLoadData);
    }

    public static void ReloadGame()
    {
        instance.DespawnPlayers();

        ChangeNetworkScene("MainMenuScene", new string[] { "MainHub", "MovedObjectsHolder" });
    }

    public static bool CheckNetwork()
    {
        return instance.ServerManager != null;
    }

    [ServerRpc(RequireOwnership = false)]
    private void SetStartServer()
    {
        instance.SetStartObserver();
    }

    [ObserversRpc]
    private void SetStartObserver()
    {
        MainMenuManager.instance.SetStartButton(IsServer);
    }

    [ServerRpc(RequireOwnership = false)]
    private void DespawnPlayers()
    {
        foreach (PlayerInteractScript playerObj in FindObjectsOfType<PlayerInteractScript>())
        {
            instance.ServerManager.Despawn(playerObj.gameObject);
        }
    }

    [ServerRpc(RequireOwnership = false)]
    private void CloseScenes(string[] scenesToClose)
    {
        CloseScenesObserver(scenesToClose);
    }

    [ObserversRpc]
    private void CloseScenesObserver(string[] scenesToClose)
    {
        foreach (string sceneName in scenesToClose)
        {
            UnityEngine.SceneManagement.SceneManager.UnloadSceneAsync(sceneName);
        }
    }
}
