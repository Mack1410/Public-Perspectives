using FishNet.Object;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(NetworkObject))]
[RequireComponent(typeof(Collider))]

public class ClickObject : MonoBehaviour
{

    public ObjectAction clickAction;
    
    public void AcceptClick()
    {
        clickAction.DoAction();
    }
}
