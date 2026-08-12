using FishNet.Object;
using Player;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class PlayerInteractScript : NetworkBehaviour
{
    [SerializeField]
    KeyCode pickupButton = KeyCode.E;

    [SerializeField]
    GameObject objectHolderGameObject;

    ObjectHolder objectHolder;

    [SerializeField]
    GameObject pingGameObject;

    [SerializeField]
    PlayerControlRoot playerControlRoot;

    GameObject pingReference;

    [SerializeField]
    private ObjectViewer objectViewer;

    public override void OnStartClient()
    {
        base.OnStartClient();

        if(!IsOwner) enabled = false;

        objectHolder = objectHolderGameObject.GetComponent<ObjectHolder>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(pickupButton))
        {
            Interact();
        }

        if (Input.GetKeyUp(KeyCode.R))
        {
            Cursor.lockState = CursorLockMode.Locked;
            BootstrapNetworkManager.ReloadGame();
        }

        if (Input.GetMouseButtonDown(2) && playerControlRoot.canLook)
        {

            if (objectViewer.GetViewedRay().collider == null) return;

            GameObject obj = objectViewer.GetViewedRay().transform.gameObject;

            if (obj.TryGetComponent<Outline>(out _))
            {
                EnableOutlineServer(obj);
                return;
            }

            SpawnPingServer(pingGameObject, objectViewer.GetViewedRay().point);
        }
    }

    void Interact()
    {
        if (objectViewer.IsPickup())
        {
            if (objectHolder.GetCurrentObject() == null)
            {
                TryMoveToHolderServer(objectViewer.GetInteractableObject(), objectHolderGameObject);
            }
            else
            {

            }
        }
        if (objectViewer.IsHolder())
        {
            ObjectHolder viewerHolder = objectViewer.GetInteractableObject().GetComponent<ObjectHolder>();

            if (viewerHolder.GetCurrentObject() == null && objectHolder.GetCurrentObject() != null)
            {
                TryMoveToHolderServer(objectHolder.GetCurrentObject(), viewerHolder.gameObject);
            }
            else if (viewerHolder.GetCurrentObject() != null && objectHolder.GetCurrentObject() == null)
            {
                TryMoveToHolderServer(viewerHolder.GetCurrentObject(), objectHolderGameObject);
            }
            else
            {

            }
        }
        if (objectViewer.IsTrigger())
        {
            if (objectViewer.GetInteractableObject().GetComponent<NetworkObject>() != null)
            {
                TryTriggerServer(objectViewer.GetInteractableObject());
            }

            else 
            {
                objectViewer.GetInteractableObject().GetComponent<TriggerObject>().Trigger();
            }
        }
        if (objectViewer.IsTriggerHolder())
        {
            if(objectHolder.GetCurrentObject() != null)
            {
                TryTriggerHolderServer(objectHolder.GetCurrentObject(), objectViewer.GetInteractableObject());
            }
        }
    }

    //Trigger
    [ServerRpc(RequireOwnership = false)]
    void TryTriggerServer(GameObject obj)
    {
        TryTriggerObserver(obj);
    }

    [ObserversRpc]
    void TryTriggerObserver(GameObject obj)
    {
        obj.GetComponent<TriggerObject>().Trigger();
    }

    // Holder
    [ServerRpc(RequireOwnership = false)]
    void TryMoveToHolderServer(GameObject obj, GameObject holder)
    {
        TryMoveToHolderObserver(obj, holder);
    }

    [ObserversRpc]
    void TryMoveToHolderObserver(GameObject obj, GameObject holder)
    {
        obj.GetComponent<HoldableObject>().TryMoveToHolder(holder.GetComponent<ObjectHolder>());
    }

    // Trigger Holder
    [ServerRpc(RequireOwnership = false)]
    void TryTriggerHolderServer(GameObject obj, GameObject holder)
    {
        TryTriggerHolderObserver(obj, holder);
    }

    [ObserversRpc]
    void TryTriggerHolderObserver(GameObject obj, GameObject holder)
    {
        obj.GetComponent<HoldableObject>().TryTriggerHolder(holder.GetComponent<TriggerHolder>());
    }

    //Ping from Player
    [ServerRpc]
    void SpawnPingServer(GameObject obj, Vector3 location)
    {
        GameObject ping = Instantiate(obj, location, Quaternion.identity);
        ServerManager.Spawn(ping);
    }

    //Ping from Player
    [ServerRpc(RequireOwnership = false)]
    void EnableOutlineServer(GameObject obj)
    {
        EnableOutlineObserver(obj);
    }

    [ObserversRpc]
    void EnableOutlineObserver(GameObject obj)
    {
        Outline outlineScript = obj.GetComponent<Outline>();
        if (outlineScript.enabled == true)
        {
            outlineScript.timer = 0;
        }

        obj.GetComponent<Outline>().enabled = true;
    }
}
