using System.Collections.Generic;
using UnityEngine;

public class PortalTraveller : MonoBehaviour {

    //public GameObject graphicsObject;
    public GameObject graphicsClone;
    public Vector3 previousOffsetFromPortal { get; set; }

    public Material[] originalMaterials { get; set; }
    public Material[] cloneMaterials { get; set; }

    protected new Collider collider;

    protected virtual void Awake()
    {
        collider = GetComponent<Collider>();
/*        graphicsClone = Instantiate(graphicsObject);
        graphicsClone.transform.parent = graphicsObject.transform.parent;
        graphicsClone.transform.localScale = graphicsObject.transform.localScale;
        graphicsClone.SetActive(false);*/
    }

    public virtual void Teleport (Transform fromPortal, Transform toPortal, Vector3 pos, Quaternion rot, Vector3 Gravity) {
        transform.position = pos;
        transform.rotation = rot;
    }

    // Called when first touches portal
    public virtual void EnterPortalThreshold (Collider wallCollider) {

        if (wallCollider != null)
        {
            Physics.IgnoreCollision(collider, wallCollider, true);
        }

        //SetCloneState(true);
    }

    public virtual void SetCloneState(bool state)
    {
        if(graphicsClone != null)
        {
            graphicsClone.SetActive(state);
        }
    }

    // Called once no longer touching portal (excluding when teleporting)
    public virtual void ExitPortalThreshold (Collider wallCollider) {

        if(wallCollider != null)
        {
            Physics.IgnoreCollision(collider, wallCollider, false);
        }

        //SetCloneState(false);
    }
}