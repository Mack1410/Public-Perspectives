using FishNet.Object;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(NetworkObject))]
[RequireComponent(typeof(Collider))]
public abstract class ClickHoldObject : NetworkBehaviour
{
    public ObjectAction holdAction;
    public abstract bool ValidHold();
    public abstract void AcceptHold();
    public abstract void CancelHold();
}
