using FishNet.Object;
using FishNet.Observing;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(NetworkObject))]
[RequireComponent(typeof(NetworkObserver))]
[RequireComponent(typeof(Collider))]

public class CubeDropAction : ObjectAction
{
    public GameObject platformCube;
    public GameObject allPuzzleObjects;
    public PlatformAttach platform;
    public override void DoAction(GameObject optionalObject = null)
    {
        platform.cubeIsPlaced = true;
        if(!IsServer) return;

        ServerManager.Spawn(platformCube);
        ServerManager.Despawn(allPuzzleObjects);
    }

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
