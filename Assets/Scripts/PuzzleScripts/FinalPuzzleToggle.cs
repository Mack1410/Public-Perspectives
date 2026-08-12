using FishNet.Object;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FinalPuzzleToggle : NetworkBehaviour
{

    public GameObject highlightObject;
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            SetHighlightServer(true);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            SetHighlightServer(false);
        }
    }

    [ServerRpc(RequireOwnership = false)]
    void SetHighlightServer(bool state)
    {
        //SetHighlightObserver(state);
        if(state == true)
        {
            ServerManager.Spawn(highlightObject);
        }
        else
        {
            ServerManager.Despawn(highlightObject);
        }
    }

    [ObserversRpc]
    void SetHighlightObserver(bool state)
    {
        highlightObject.SetActive(state);
    }
}
