using FishNet.Object;
using FishNet.Observing;
using FishNet.Object.Synchronizing;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using UnityEngine.ProBuilder.Shapes;
using Player;

[RequireComponent(typeof(NetworkObject))]
[RequireComponent(typeof(NetworkObserver))]
public class PlatformAttach : NetworkBehaviour
{
    [SerializeField] 
    Transform[] waypoints;

    [SerializeField]
    float Speed;

    [SerializeField]
    int WaitTime;

    public bool playerOnPlatform = false;
    public bool canMove = false;

    public bool isHeld = false;

    public bool cubeIsPlaced = false;

    private int currentWaypointIndex = 0;

    /*
   [SyncVar] private int currentWaypointIndex = 0;
   [SyncVar] private float timer = 0;*/

    private PlayerControlRoot Player;

    public AudioSource moveSoundSource;

    private void FixedUpdate()
    {
        if(Player != null)
        {
            if (isHeld && canMove && !cubeIsPlaced)
            {
                if(Player.isLocked == false)
                {
                    Player.ZeroInputs();
                    Player.OverridePosition(new Vector3(transform.position.x, transform.position.y + 0.47f, transform.position.z));
                    Player.isLocked = true;
                }
            }
            
            if (!isHeld || !canMove)
            {
                Player.isLocked = false;
            }
        }

        if(!cubeIsPlaced)
        {
            if (!playerOnPlatform) 
            { 
                moveSoundSource.enabled = false;
                return;
            }
        }

        if (!canMove)
        {
            moveSoundSource.enabled = false;
            return;
        }
        if (!isHeld) 
        {
            moveSoundSource.enabled = false;
            return;
        }

        if(cubeIsPlaced && playerOnPlatform)
        {
            moveSoundSource.enabled = false;
            return;
        }

        if (moveSoundSource.enabled == false)
        {
            moveSoundSource.enabled = true;
        }
        MovePlatform();
    }

    public bool GetPlayerOnPlatform()
    {
        return playerOnPlatform;
    }

    private bool doorClosed = false;

    private void MovePlatform()
    {
        transform.position = Vector3.MoveTowards(transform.position, waypoints[currentWaypointIndex].position, Speed * Time.fixedDeltaTime);

        if (currentWaypointIndex == 1)
        {
            if(Vector3.Distance(transform.position, waypoints[0].position) > 1f && doorClosed == false)
            {
                StartCoroutine(RotateDoors(2, 0, 0));
                doorClosed = true;
            }
        }

        if (Vector3.Distance(transform.position, waypoints[currentWaypointIndex].position) < 0.1f)
        {
            SyncPlatformServer(waypoints[currentWaypointIndex].position);
            canMove = false;

            currentWaypointIndex += 1;
            if (currentWaypointIndex >= waypoints.Length)
            {
                currentWaypointIndex = 0;
            }

            SetCanMoveServer(false);

            if (currentWaypointIndex == 1)
            {
                StartCoroutine(RotateDoors(2, 40, -75));
                doorClosed = false;
            }
        }
    }

    public GameObject doorLeft;
    public GameObject doorRight;

    IEnumerator RotateDoors(float seconds, float angleLeft, float angleRight)
    {
        float elapsedTime = 0;

        Quaternion startingRotLeft = doorLeft.transform.rotation;
        Quaternion startingRotRight = doorRight.transform.rotation;

        while (elapsedTime < seconds)
        {
            doorLeft.transform.rotation = Quaternion.Lerp(startingRotLeft, Quaternion.Euler(-90, 0, angleLeft), elapsedTime / seconds);
            doorRight.transform.rotation = Quaternion.Lerp(startingRotRight, Quaternion.Euler(-90, 0, angleRight), elapsedTime / seconds);

            elapsedTime += Time.deltaTime;
            yield return new WaitForEndOfFrame();
        }

        doorLeft.transform.rotation = Quaternion.Euler(-90, 0, angleLeft);
        doorRight.transform.rotation = Quaternion.Euler(-90, 0, angleRight);

        yield return null;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            other.GetComponent<TransformInterpolate>().enabled = false;

            Player = other.GetComponent<PlayerControlRoot>();

            other.GetComponent<NetworkObject>().SetParent(this.NetworkObject);
            SetPlayerOnPlatformServer(true);
            other.GetComponent<TransformInterpolate>().enabled = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            other.GetComponent<TransformInterpolate>().enabled = false;
            other.GetComponent<NetworkObject>().UnsetParent();

            Player.isLocked = false;
            Player = null;

            SetPlayerOnPlatformServer(false);
            other.GetComponent<TransformInterpolate>().enabled = true;
        }
    }

    //SetPlayerOnPlatform
    [ServerRpc(RequireOwnership = false)]
    void SetPlayerOnPlatformServer(bool boolean)
    {
        SetPlayerOnPlatformObserver(boolean);
    }

    [ObserversRpc]
    void SetPlayerOnPlatformObserver(bool boolean)
    {
        playerOnPlatform = boolean;
    }

    //SetCanMove
    [ServerRpc(RequireOwnership = false)]
    public void SetCanMoveServer(bool boolean)
    {
        SetCanMoveObserver(boolean);
    }

    [ObserversRpc]
    void SetCanMoveObserver(bool boolean)
    {
        canMove = boolean;
    }

    //SetIsHeld
    [ServerRpc(RequireOwnership = false)]
    public void SetIsHeldServer(bool boolean)
    {
        SetIsHeldObserver(boolean);
    }

    [ObserversRpc]
    void SetIsHeldObserver(bool boolean)
    {
        isHeld = boolean;
    }

    //Sync Platform on end
    [ServerRpc(RequireOwnership = false)]
    public void SyncPlatformServer(Vector3 pos)
    {
        SyncPlatformObserver(pos);
    }

    [ObserversRpc]
    void SyncPlatformObserver(Vector3 pos)
    {
        transform.position = pos;
        canMove = false;
    }
}
