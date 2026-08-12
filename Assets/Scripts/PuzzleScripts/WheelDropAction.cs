using FishNet.Managing.Server;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WheelDropAction : ObjectAction
{
    public GameObject wheel2D;
    public override void DoAction(GameObject optionalObject)
    {
        if (!IsServer) return;
        ServerManager.Despawn(optionalObject);
        ServerManager.Spawn(wheel2D);
    }
}
