using FishNet.Managing.Server;
using FishNet.Object;
using FishNet.Observing;
using UnityEngine;

[RequireComponent(typeof(NetworkObject))]
[RequireComponent(typeof(NetworkObserver))]
[RequireComponent(typeof(Collider))]
public class TileClickAction : ObjectAction
{
    public GameObject connectedTile;

    public AudioSource clickSound;
    public override void DoAction(GameObject optional = null)
    {
        this.transform.parent = null;
        clickSound.Play();

        if (!IsServer) return;
        ServerManager.Despawn(this.gameObject);
        ServerManager.Spawn(connectedTile);
    }
}
