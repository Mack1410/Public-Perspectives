using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SymbolClickAction : ObjectAction
{
    public SymbolPuzzleManager puzzleManager;

    public Vector3 setPosition;
    public Vector3 unsetPosition;

    public int clickNumber = -1;

    bool isSet = false;

    public AudioSource clickSound;

    public override void DoAction(GameObject optionalObject = null)
    {
        if(!isSet)
        {
            isSet = true;
            clickSound.Play();
            transform.position = setPosition;
            puzzleManager.AddToCombination(clickNumber);
        }
    }

    public void ResetButton()
    {
        isSet = false;
        transform.position = unsetPosition;
    }
}
