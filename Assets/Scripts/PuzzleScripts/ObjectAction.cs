using FishNet.Object;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(NetworkObject))]
public abstract class ObjectAction : NetworkBehaviour
{
    public abstract void DoAction(GameObject optionalObject = null);

    public virtual void UndoAction(GameObject optionalObject = null)
    {
        throw new System.NotImplementedException();
    }

}
