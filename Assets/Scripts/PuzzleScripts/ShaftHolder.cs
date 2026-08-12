using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShaftHolder : TriggerHolder
{
    public GameObject shaftWheel;
    public override void DoAction(GameObject triggerObj)
    {
        triggerObj.transform.parent = transform;

        if (!IsServer) return;
        ServerManager.Despawn(triggerObj);
        ServerManager.Spawn(shaftWheel);
    }
}
