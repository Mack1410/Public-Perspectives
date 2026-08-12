using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BridgeDropAction : ObjectAction
{
    public GameObject bridgeCollider;
    public GameObject bridgeMesh;

    public DragDropObject DragDropBridge2D;

    public GameObject plank1_2D;
    public GameObject plank2_2D;
    public override void DoAction(GameObject optionalObject = null)
    {
        DragDropBridge2D.draggable = false;
        if (IsServer)
        {
            ServerManager.Spawn(bridgeCollider);
            ServerManager.Spawn(bridgeMesh);
            ServerManager.Despawn(plank1_2D);
            ServerManager.Despawn(plank2_2D);
            ServerManager.Despawn(this.gameObject);
        }
    }
}
