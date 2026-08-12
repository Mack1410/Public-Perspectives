using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LadderDropAction : ObjectAction
{
    public string currentConfig = "3DVisible";

    public DragDropObject DragLadder2D;
    public DragDropObject DragLadder3D;

    public GameObject MeshLadder2D;
    public GameObject MeshLadder3D;
    public override void DoAction(GameObject optionalObject = null)
    {

        if (currentConfig.Equals("3DVisible"))
        {
            currentConfig = "2DVisible";

            DragLadder3D.dropFull = false;
            DragLadder3D.draggable = false;

            DragLadder2D.dropFull = true;
            DragLadder2D.draggable = true;

            if(IsServer)
            {
                ServerManager.Spawn(MeshLadder2D);
                ServerManager.Despawn(MeshLadder3D);
            }
        }

        else if (currentConfig.Equals("2DVisible"))
        {
            currentConfig = "3DVisible";

            DragLadder3D.dropFull = true;
            DragLadder3D.draggable = true;

            DragLadder2D.dropFull = false;
            DragLadder2D.draggable = false;

            if (IsServer)
            {
                ServerManager.Spawn(MeshLadder3D);
                ServerManager.Despawn(MeshLadder2D);
            }
        }
    }
}
