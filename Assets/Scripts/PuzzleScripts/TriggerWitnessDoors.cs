using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.ProBuilder.Shapes;

public class TriggerWitnessDoors : MonoBehaviour
{
    public GameObject rightDoor2D;
    public GameObject rightPanel2D;
    public GameObject leftPanel2D;

    public float targetRotationRightDoor = 0;
    public float targetRotationRightPanel = 0;
    public float targetRotationLeftPanel = 0;
    public float seconds;
    public void Trigger()
    {
        StartCoroutine(RotateDoor(seconds));
    }

    IEnumerator RotateDoor(float seconds)
    {
        float elapsedTime = 0;

        Quaternion startingRotRightDoor = rightDoor2D.transform.rotation;
        Quaternion startingRotRightPanel = rightPanel2D.transform.rotation;
        Quaternion startingRotLeftPanel = leftPanel2D.transform.rotation;

        while (elapsedTime < seconds)
        {
            rightDoor2D.transform.rotation = Quaternion.Lerp(startingRotRightDoor, Quaternion.Euler(-90, 0, targetRotationRightDoor), elapsedTime / seconds);
            rightPanel2D.transform.rotation = Quaternion.Lerp(startingRotRightPanel, Quaternion.Euler(-90, 0, targetRotationRightPanel), elapsedTime / seconds);
            leftPanel2D.transform.rotation = Quaternion.Lerp(startingRotLeftPanel, Quaternion.Euler(-90, 0, targetRotationLeftPanel), elapsedTime / seconds);

            elapsedTime += Time.deltaTime;
            yield return new WaitForEndOfFrame();
        }

        rightDoor2D.transform.rotation = Quaternion.Euler(-90, 0, targetRotationRightDoor);
        rightPanel2D.transform.rotation = Quaternion.Euler(-90, 0, targetRotationRightPanel);
        leftPanel2D.transform.rotation = Quaternion.Euler(-90, 0, targetRotationLeftPanel);

        yield return null;
    }
}
