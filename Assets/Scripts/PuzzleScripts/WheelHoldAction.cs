using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WheelHoldAction : ObjectAction
{
    public PlatformAttach platformScript;

    public AudioSource spinSound;

    private void Update()
    {
        if (platformScript.isHeld == true && platformScript.canMove == true && (platformScript.playerOnPlatform == true || platformScript.cubeIsPlaced == true))
        {
            if(spinSound.enabled == false)
            {
                spinSound.enabled = true;
            }
            this.gameObject.transform.Rotate(new Vector3(0, 20 * Time.deltaTime, 0));
        }
        else
        {
            if(spinSound.enabled == true)
            {
                spinSound.enabled = false;
            }
        }

    }
    public override void DoAction(GameObject optionalObject = null)
    {
        platformScript.SetIsHeldServer(true);
    }

    public override void UndoAction(GameObject optionalObject = null)
    {
        platformScript.SetIsHeldServer(false);
    }
}
