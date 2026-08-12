using FishNet.Object;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.ProBuilder.Shapes;

[RequireComponent(typeof(NetworkObject))]
public class TriggerOpenDoor : TriggerObject
{
    public GameObject door;
    public DragDropObject dropObject;

    public float targetRotation = 0;
    public float seconds;

    public AudioSource spinSound;
    public override void Trigger()
    {
        spinSound.enabled = true;
        StartCoroutine(RotateDoor(seconds));
    }

    IEnumerator RotateDoor(float seconds)
    {
        dropObject.draggable = false;
        float elapsedTime = 0;

        Quaternion startingRot = door.transform.rotation;
        Quaternion startingRotWheel = this.transform.rotation;

        while (elapsedTime < seconds)
        {
            door.transform.rotation = Quaternion.Lerp(startingRot, Quaternion.Euler(-90, 0, targetRotation), elapsedTime/seconds );

            this.gameObject.transform.rotation = Quaternion.Lerp(startingRotWheel, Quaternion.Euler(-235, -90, 90), elapsedTime / seconds);

            elapsedTime += Time.deltaTime;
            yield return new WaitForEndOfFrame();
        }
        door.transform.rotation = Quaternion.Euler(-90, 0, targetRotation);
        dropObject.draggable = true;
        spinSound.enabled = false;
        yield return null;
    }
}

