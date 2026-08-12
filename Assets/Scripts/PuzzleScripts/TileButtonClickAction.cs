using FishNet.Object;
using FishNet.Observing;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(NetworkObject))]
[RequireComponent(typeof(NetworkObserver))]
[RequireComponent(typeof(Collider))]
public class TileButtonClickAction : ObjectAction
{
    public TilePuzzleMaster puzzleMaster;

    public AudioSource clickFail;
    public AudioSource clickSuccess;

    public Vector3 setPosition;
    public override void DoAction(GameObject optionalObject = null)
    {
        if (puzzleMaster.isComplete == true)
        {
            clickSuccess.Play();

            transform.position = setPosition;

            if (!IsServer) return;
            ServerManager.Despawn(puzzleMaster.gameObject);
        }
        else
        {
            clickFail.Play();
        }
    }
}
