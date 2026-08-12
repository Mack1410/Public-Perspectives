using FishNet.Object;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OnClientJoin : NetworkBehaviour
{
    public override void OnStartClient()
    {
        if (!IsServer) BootstrapNetworkManager.OnClientConnect();
    }
}
