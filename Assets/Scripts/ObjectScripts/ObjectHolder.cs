using FishNet.Object;
using FishNet.Observing;
using System.Linq;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Player;

[RequireComponent(typeof(NetworkObject))]
[RequireComponent(typeof(NetworkObserver))]
[RequireComponent(typeof(Collider))]

public class ObjectHolder : MonoBehaviour
{
    //If holder accepted objects is empty it must take all objects
    [SerializeField]
    private GameObject[] AcceptedObjects;

    [SerializeField]
    public string layerOverride;

    [SerializeField]
    public bool overrideRotation;
    public Vector3 rotationOverride;

    [SerializeField]
    private GameObject holder;

    [SerializeField]
    private Collider holderCollider = null;

    [SerializeField]
    private GameObject currentObject;

    private void Awake()
    {
        if(holderCollider == null)
        {
            holderCollider = GetComponent<Collider>();
        }

        if(gameObject.tag != "Player")
        {
            gameObject.tag = "ObjectHolder";
        }

        if (holder == null)
        {
            holder = this.gameObject;
        }

        if (string.IsNullOrEmpty(layerOverride))
        {
            layerOverride = LayerMask.LayerToName(gameObject.layer);
        }
    }

    public bool Accept(GameObject obj)
    {
        if (AcceptedObjects.Length == 0) return true;

        if (AcceptedObjects.Contains(obj))
        {
            return true;
        }

        return false;
    }

    public void SetCurrentObject(GameObject obj)
    {
        currentObject = obj;

        HoldableObject currentObjectScript = currentObject.GetComponent<HoldableObject>();

        if(layerOverride != null)
        {   
            obj.layer = LayerMask.NameToLayer(layerOverride);

            //Is not recursive, only direct children. Do not have recursive meshes
            foreach (Transform child in obj.transform)
            {
                child.gameObject.layer = LayerMask.NameToLayer(layerOverride);
            }
        }

        currentObject.transform.parent = holder.transform;
        currentObject.transform.position = holder.transform.position;

        if (currentObjectScript != null)
        {
            if (currentObjectScript.overrideHoldRotation && this.CompareTag("Player"))
            {
                currentObject.transform.localEulerAngles = currentObjectScript.overrideRotationValues;
            }
            else if (overrideRotation)
            {
                currentObject.transform.eulerAngles = rotationOverride;
            }
        }

        Physics.IgnoreCollision(holderCollider, obj.GetComponent<Collider>(), true);

    }

    public void RemoveCurrentObject()
    {
        Physics.IgnoreCollision(holderCollider, currentObject.GetComponent<Collider>(), false);
        currentObject = null;
    }

    public void NullCurrentObject()
    {
        currentObject = null;
    }

    public GameObject GetCurrentObject()
    {
        return currentObject;
    }
}
