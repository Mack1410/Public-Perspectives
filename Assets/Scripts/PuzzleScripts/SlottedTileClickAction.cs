using FishNet.Object;
using FishNet.Observing;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(NetworkObject))]
[RequireComponent(typeof(NetworkObserver))]
[RequireComponent(typeof(Collider))]
public class SlottedTileClickAction : ObjectAction
{
    public GameObject connectedTile;
    public TilePuzzleMaster puzzleMaster;

    public AudioSource unslotSound;
    public override void DoAction(GameObject optionalObject = null)
    {
        unslotSound.Play();
        puzzleMaster.UnslotTile(this.gameObject);

        if (!IsServer) return;
        ServerManager.Despawn(this.gameObject);
        ServerManager.Spawn(connectedTile);
    }
}
