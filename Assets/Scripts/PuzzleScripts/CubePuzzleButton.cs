using FishNet.Object;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(NetworkObject))]
public class CubePuzzleButton : TriggerObject
{
    [SerializeField]
    CubePuzzle cubePuzzle;
    public override void Trigger()
    {
        cubePuzzle.ButtonPress();
    }
}
