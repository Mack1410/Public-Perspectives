using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ResetScript : TriggerObject
{
    public override void Trigger()
    {
        Cursor.lockState = CursorLockMode.Locked;
        BootstrapNetworkManager.ReloadGame();
    }
}
