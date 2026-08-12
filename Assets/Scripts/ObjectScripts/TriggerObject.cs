using FishNet.Object;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public abstract class TriggerObject : NetworkBehaviour
{
    protected void Awake()
    {
        gameObject.tag = "Trigger";
    }
    public abstract void Trigger();
}
