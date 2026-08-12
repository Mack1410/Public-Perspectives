using FishNet.Connection;
using FishNet.Managing;
using FishNet.Object;
using Player;
using System;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UIElements;

namespace FishNet.Component.Spawning
{
    public class CustomPlayerSpawner : NetworkBehaviour
    {
        #region Public.
        /// <summary>
        /// Called on the server when a player is spawned.
        /// </summary>
        public event Action<NetworkObject> OnSpawned;
        #endregion

        #region Serialized.
        /// <summary>
        /// Prefab to spawn for the player.
        /// </summary>
        [Tooltip("Prefab to spawn for the player.")]
        [SerializeField]
        private NetworkObject _playerPrefab;
        /// <summary>
        /// True to add player to the active scene when no global scenes are specified through the SceneManager.
        /// </summary>
        [Tooltip("True to add player to the active scene when no global scenes are specified through the SceneManager.")]
        [SerializeField]
        private bool _addToDefaultScene = true;
        /// <summary>
        /// Areas in which players may spawn.
        /// </summary>
        [Tooltip("Areas in which players may spawn.")]
        [FormerlySerializedAs("_spawns")]//Remove on 2024/01/01
        public Transform[] Spawns = new Transform[0];
        #endregion

        #region Private.
        /// <summary>
        /// NetworkManager on this object or within this objects parents.
        /// </summary>
        private NetworkManager _networkManager;
        /// <summary>
        /// Next spawns to use.
        /// </summary>
        private int _nextSpawn;
        #endregion

        public InteractableScreen interactableScreen;
        public WitnessScreenInteractable witnessScreenInteractable;

        public override void OnStartClient()
        {
            base.OnStartClient();

            InitializeOnce();
        }

        /// <summary>
        /// Initializes this script for use.
        /// </summary>
        private void InitializeOnce()
        {
            _networkManager = InstanceFinder.NetworkManager;
            if (_networkManager == null)
            {
                Debug.LogWarning($"PlayerSpawner on {gameObject.name} cannot work as NetworkManager wasn't found on this object or within parent objects.");
                return;
            }

            SceneManager_OnClientLoadedStartScenes();
        }

        [ServerRpc(RequireOwnership = false)]
        private void SpawnPlayerServer(Vector3 position, Quaternion rotation, int clientID)
        {
            NetworkObject nob = _networkManager.GetPooledInstantiated(_playerPrefab, position, rotation, true);
            _networkManager.ServerManager.Spawn(nob, InstanceFinder.ServerManager.Clients[clientID]);

            //If there are no global scenes 
            if (_addToDefaultScene)
                _networkManager.SceneManager.AddOwnerToDefaultScene(nob);

            SetPlayerClient(nob.Owner, nob);

            OnSpawned?.Invoke(nob);
        }

        [TargetRpc]
        private void SetPlayerClient(NetworkConnection conn, NetworkObject nob)
        {
            witnessScreenInteractable.player = nob.GetComponent<PlayerControlRoot>();
            interactableScreen.player = nob.GetComponent<PlayerControlRoot>();
        }
/*
        [ObserversRpc]
        private void GivePlayer(NetworkObject nob)
        {
            nob.GiveOwnership(InstanceFinder.ClientManager.Connection);
        }*/

        /// <summary>
        /// Called when a client loads initial scenes after connecting.
        /// </summary>
        private void SceneManager_OnClientLoadedStartScenes()
        {
            if (_playerPrefab == null)
            {
                Debug.LogWarning($"Player prefab is empty and cannot be spawned for this client.");
                return;
            }

            Vector3 position;
            Quaternion rotation;
            SetSpawn(_playerPrefab.transform, out position, out rotation);

            SpawnPlayerServer(position,rotation, InstanceFinder.ClientManager.Connection.ClientId);
        }


        /// <summary>
        /// Sets a spawn position and rotation.
        /// </summary>
        /// <param name="pos"></param>
        /// <param name="rot"></param>
        private void SetSpawn(Transform prefab, out Vector3 pos, out Quaternion rot)
        {
            //No spawns specified.
            if (Spawns.Length == 0)
            {
                SetSpawnUsingPrefab(prefab, out pos, out rot);
                return;
            }

            Transform result = Spawns[0];

            if (IsServer)
            {
                result = Spawns[1];
            }

            if (result == null)
            {
                SetSpawnUsingPrefab(prefab, out pos, out rot);
            }
            else
            {
                pos = result.position;
                rot = result.rotation;
            }
        }

        /// <summary>
        /// Sets spawn using values from prefab.
        /// </summary>
        /// <param name="prefab"></param>
        /// <param name="pos"></param>
        /// <param name="rot"></param>
        private void SetSpawnUsingPrefab(Transform prefab, out Vector3 pos, out Quaternion rot)
        {
            pos = prefab.position;
            rot = prefab.rotation;
        }

    }


}