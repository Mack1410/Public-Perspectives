using FishNet.Object;
using FishNet.Object.Synchronizing;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(CustomGravityObject))]
[RequireComponent(typeof(NetworkObject))]
public class HoldableObject : MonoBehaviour
{
    [SerializeField]
    private ObjectHolder currentHolder;

    [SerializeField]
    private Rigidbody rb;

    private CustomGravityObject gravity;

    public bool overrideHoldRotation;
    public Vector3 overrideRotationValues;

    [SerializeField]
    private bool droppable = false;

    private void Awake()
    {
        if(!droppable)
        {
            if (currentHolder == null) Debug.LogException(new System.Exception("Items that are not droppable cannot have null holder: " + name));
        }

        gameObject.tag = "Pickup";

        if (!CompareTag("Pickup"))
        {
            Debug.LogException(new System.Exception("Pickup item does not have pickup tag: " + name));
        }

        rb = GetComponent<Rigidbody>();
        if (!droppable) rb.isKinematic = true;
        gravity = GetComponent<CustomGravityObject>();
        rb.useGravity = false;
    }

    private void OnDisable()
    {
        if (currentHolder == null) return;
        if(currentHolder.CompareTag("Player"))
        {
            currentHolder.NullCurrentObject();
            currentHolder = null;
        }
    }

    public void TryMoveToHolder(ObjectHolder holder)
    {
        //Deny moving object to holder if not in holder accepted list
        if(holder.Accept(gameObject) == false)
        {
            return;
        } 

        if(currentHolder != null)
        {
            currentHolder.RemoveCurrentObject();
        }

        currentHolder = holder;
        DisablePhysics();
        holder.SetCurrentObject(this.gameObject);
    }

    public void TryTriggerHolder(TriggerHolder holder)
    {
        //Deny moving object to holder if not in holder accepted list
        if (holder.Accept(gameObject) == false)
        {
            return;
        }

        if (currentHolder != null)
        {
            currentHolder.NullCurrentObject();
        }

        currentHolder = null;

        holder.DoAction(this.gameObject);
    }

    public void Drop()
    {

    }

    public ObjectHolder GetCurrentHolder()
    {
        return currentHolder;
    }
    private void DisablePhysics()
    {
        rb.isKinematic = true;
        gravity.enabled = false;
    }

    private void EnablePhysics()
    {
        rb.isKinematic = false;
        gravity.enabled = true;
    }

}
