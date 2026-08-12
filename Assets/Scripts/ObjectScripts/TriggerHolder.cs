using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using FishNet.Object;
using FishNet.Observing;

[RequireComponent(typeof(NetworkObject))]
[RequireComponent(typeof(NetworkObserver))]
[RequireComponent(typeof(Collider))]
public abstract class TriggerHolder : NetworkBehaviour
{
    [SerializeField]
    private GameObject TriggerObject;

    public bool isTriggered = false;
    public bool Accept(GameObject obj)
    {
        if (GameObject.ReferenceEquals(TriggerObject, obj) == true)
        {
            isTriggered = true;
            return true;
        }
        return false;
    }
    public abstract void DoAction(GameObject triggerObj);
}
