using Player;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LadderTopScript : MonoBehaviour
{
    //public LadderBottomScript bottomLadderPoint;

    public GameObject snapStartPoint;
    public GameObject snapEndPoint;

    public DragDropObject ladderDragObject;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && other.TryGetComponent<PlayerControlRoot>(out PlayerControlRoot playerRoot) && AlmostEqual(other.transform.up, -this.transform.up))
        {
            if (playerRoot.isClimbing)
            {
                DoExitedHere(playerRoot);
            }
            else
            {
                DoStartedHere(playerRoot);
            }
        }
    }

    public static bool AlmostEqual(Vector3 v1, Vector3 v2)
    {
        return (Vector3Int.RoundToInt(v1) == Vector3Int.RoundToInt(v2));
    }

    void DoStartedHere(PlayerControlRoot playerRoot)
    {
        playerRoot.isClimbing = true;

        if (ladderDragObject != null)
        {
            ladderDragObject.SetDraggableServer(false);
        }

        playerRoot.ZeroInputs();
        playerRoot.OverridePosition(snapStartPoint.transform.position);
    }

    void DoExitedHere(PlayerControlRoot playerRoot)
    {
        playerRoot.isClimbing = false;

        if (ladderDragObject != null)
        {
            ladderDragObject.SetDraggableServer(true);
        }

        playerRoot.ZeroInputs();
        playerRoot.OverridePosition(snapEndPoint.transform.position);
    }
}
