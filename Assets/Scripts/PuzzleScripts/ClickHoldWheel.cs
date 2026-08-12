using FishNet.Object;
using FishNet.Object.Synchronizing;
using FishNet.Observing;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(NetworkObserver))]
public class ClickHoldWheel : ClickHoldObject
{
    public PlatformAttach platformScript;

    [SyncVar] public float timer = 100;
    public int waitTime;

    private void FixedUpdate()
    {
        if (!IsServer) return;
        TimerServer();
    }

    public override void AcceptHold()
    {
        if (holdAction.gameObject != null)
        {
            holdAction.DoAction();
        }
    }

    public override void CancelHold()
    {
        if (holdAction.gameObject != null)
        {
            holdAction.UndoAction();
        }
    }

    public override bool ValidHold()
    {
        return true;
    }

    [ServerRpc(RequireOwnership = false)]
    void TimerServer()
    {
        if (platformScript.canMove == false)
        {
            timer += Time.fixedDeltaTime;

            if (timer % 60 > waitTime)
            {
                timer = 0;
                platformScript.SetCanMoveServer(true);
            }
        }
    }
}
