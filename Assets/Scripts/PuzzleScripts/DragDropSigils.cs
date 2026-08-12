using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DragDropSigils : DragDropObject
{
/*    public List<DragDropObject> linkedObjects;

    public bool canHaveMultiple = false;

    public DragDropObject currentObject;

    public override bool ValidDrop(DragDropObject obj)
    {
        if (!obj.draggable) return false;

        if (dropFull == true && canHaveMultiple == false) return false;

        if (linkedObjects.Contains(obj)) return true;

        return false;
    }

    public override void AcceptDrop(DragDropObject obj)
    {
        if (obj.dropAction.gameObject != null)
        {
            currentObject = obj;
            dropFull = true;
            obj.dropAction.DoAction(gameObject);
        }
    }

    protected override void OnValidate()
    {
        if (linkedObject == null || linkedObject.gameObject == null)
        {
            //Debug.LogError("Linked Object is empty. DragDrop objects cannot have no links.");
        }
    }*/
}
