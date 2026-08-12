using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LockDropAction : ObjectAction
{
    public GameObject leftWheelDoor;
    public GameObject rightWheelDoor;

    public GameObject cubeKeyDoor;

    public Vector3 leftEnd;
    public Vector3 rightEnd;

    public AudioSource actionAudio;

    public float timeToMove = 5;
    public override void DoAction(GameObject optionalObject)
    {
        optionalObject.transform.position = this.transform.position;

        optionalObject.transform.parent = cubeKeyDoor.transform;

        optionalObject.GetComponent<DragDropObject>().draggable = false;

        Debug.Log("Lock Drop Action Coroutine running...");

        actionAudio.enabled = true;

        StartCoroutine(MoveDoors(timeToMove));
    }

    public IEnumerator MoveDoors(float seconds)
    {
        float elapsedTime = 0;
        Vector3 startingPosLeft = leftWheelDoor.transform.position;
        Vector3 startingPosRight = rightWheelDoor.transform.position;

        while (elapsedTime < seconds)
        {
            leftWheelDoor.transform.position = Vector3.Lerp(startingPosLeft, leftEnd, (elapsedTime / seconds));
            rightWheelDoor.transform.position = Vector3.Lerp(startingPosRight, rightEnd, (elapsedTime / seconds));

            elapsedTime += Time.deltaTime;
            yield return new WaitForEndOfFrame();
        }
        leftWheelDoor.transform.position = leftEnd;
        rightWheelDoor.transform.position = rightEnd;

    }
}
