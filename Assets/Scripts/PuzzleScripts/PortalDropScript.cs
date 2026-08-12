using FishNet.Object;
using FishNet.Observing;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(NetworkObject))]
[RequireComponent(typeof(NetworkObserver))]
[RequireComponent(typeof(Collider))]

public class PortalDropScript : ObjectAction
{
    public GameObject portalDown;
    public GameObject portalUp;

    public GameObject objectToDespawn;
    public override void DoAction(GameObject optionalObject = null)
    {
        if (!IsServer) return;
        ServerManager.Despawn(this.gameObject);
        ServerManager.Despawn(objectToDespawn);
        ServerManager.Spawn(portalDown);
        ServerManager.Spawn(portalUp);
    }
}
