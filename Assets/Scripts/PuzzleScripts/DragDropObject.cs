using FishNet.Object;
using FishNet.Observing;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UIElements;

[RequireComponent(typeof(NetworkObject))]
[RequireComponent(typeof(Collider))]
public class DragDropObject : NetworkBehaviour
{

    public DragDropObject linkedObject;

    public List<DragDropObject> acceptedLinks;

    public ObjectAction dropAction;

    public GameObject dragImage = null;

    public bool draggable = false;

    public bool dropFull = false;
    public virtual bool ValidDrop(DragDropObject obj)
    {
        if (!obj.draggable) return false;

        if (acceptedLinks.Contains(obj)) return true;
        if (obj == linkedObject) return true;

        return false;
    }

    public void AcceptDrop(DragDropObject obj)
    {
        dropFull = true;

        if (dropAction == null)
        {
            obj.dropAction.DoAction(this.gameObject);
            return;
        }

        dropAction.DoAction(obj.gameObject);
    }

    private void OnValidate()
    {
        base.OnValidate();
        if (linkedObject == null || linkedObject.gameObject == null)
        {
            if(acceptedLinks.Count() == 0)
                Debug.LogError("Linked Object is empty. DragDrop objects cannot have no links.");
        }
    }

    [ServerRpc(RequireOwnership = false)]
    public void SetDraggableServer(bool boolean)
    {
        SetDraggableObserver(boolean);
    }

    [ObserversRpc]
    void SetDraggableObserver(bool boolean)
    {
        draggable = boolean;
    }
}
