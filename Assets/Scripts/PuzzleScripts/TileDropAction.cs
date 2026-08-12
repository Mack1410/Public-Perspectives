using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TileDropAction : ObjectAction
{
    public GameObject connectedTile;
    public TilePuzzleMaster puzzleMaster;
    public override void DoAction(GameObject optionalObject)
    {
        optionalObject.GetComponent<DragDropObject>().dropFull = false;

        if(IsServer)
        {
            ServerManager.Spawn(connectedTile);
        }

        connectedTile.transform.position = optionalObject.transform.position;

        if (IsServer)
        {
            
            ServerManager.Despawn(this.gameObject);
        }

        puzzleMaster.SlotTile(connectedTile, optionalObject);
    }
}
