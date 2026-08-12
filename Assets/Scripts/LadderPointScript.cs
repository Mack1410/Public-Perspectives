using Player;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LadderPointScript : MonoBehaviour
{
    public bool startedHere = false;
    public bool exitedThisPoint = false;

    public LadderPointScript otherLadderPoint;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && other.TryGetComponent<PlayerControlRoot>(out PlayerControlRoot playerRoot) && other.transform.up == this.transform.up)
        {
            if(otherLadderPoint.startedHere)
            {

            }
            else
            {
                startedHere = true;
                DoStartedHere();
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player") && other.TryGetComponent<PlayerControlRoot>(out PlayerControlRoot playerRoot) && other.transform.up == this.transform.up)
        {
            exitedThisPoint = true;
        }
    }

    void DoStartedHere()
    {

    }
}
