using Player;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class ObjectViewer : MonoBehaviour
{
    public float interactDistance = 10f;
    public float viewDistance = 250f;

    public PlayerControlRoot player;
    public ObjectHolder playerObjectHolder;
    public LayerMask interactableMask, viewedMask;

    [SerializeField]
    private GameObject interactableObject;

    [SerializeField]
    private GameObject viewedObject;

    private RaycastHit viewedRay;

    [SerializeField]
    private TextMeshProUGUI interactText;

    private Camera mainCam;


    private void Awake()
    {
        mainCam = Camera.main;
        //player = GetComponent<PlayerControlRoot>();
    }
    private void Update()
    {
        if (Physics.Raycast(mainCam.transform.position, mainCam.transform.forward, out RaycastHit hitInteractable, interactDistance, interactableMask))
        {
            interactableObject = hitInteractable.transform.gameObject;
        }
        else interactableObject = null;

        if (Physics.Raycast(mainCam.transform.position, mainCam.transform.forward, out RaycastHit hitViewed, viewDistance, viewedMask))
        {
            viewedObject = hitViewed.transform.gameObject;
            viewedRay = hitViewed;
        }
        else viewedObject = null;

        if( IsPickup() || IsHolder() || IsTrigger() || IsTriggerHolder() )
        {
            interactText.enabled = true;

            if (IsTriggerHolder() )
            {
                TriggerHolder triggerHolder = interactableObject.GetComponent<TriggerHolder>();
                if (triggerHolder.isTriggered == true) interactText.enabled = false; 
            }

            if (IsHolder())
            {
                ObjectHolder holder = interactableObject.GetComponent<ObjectHolder>();
                if (playerObjectHolder.GetCurrentObject() == null && holder.GetCurrentObject() == null) interactText.enabled = false;
            }
        }
        else
        {
            interactText.enabled = false;
        }
    }

    public GameObject GetInteractableObject()
    {
        return interactableObject;
    }

    public bool IsPickup()
    {
        if(interactableObject == null) return false;

        return interactableObject.CompareTag("Pickup");
    }

    public bool IsHolder()
    {
        if (interactableObject == null) return false;

        return interactableObject.CompareTag("ObjectHolder");
    }

    public bool IsTrigger()
    {
        if (interactableObject == null) return false;

        return interactableObject.CompareTag("Trigger");
    }

    public bool IsTriggerHolder()
    {
        if (interactableObject == null) return false;

        return interactableObject.CompareTag("TriggerHolder");
    }

    public RaycastHit GetViewedRay()
    {
        return viewedRay;
    }
}