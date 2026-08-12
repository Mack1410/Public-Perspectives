using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices.WindowsRuntime;
using UnityEngine;


public class CubePuzzle : MonoBehaviour
{
    [SerializeField]
    ObjectHolder Red;
    [SerializeField]
    ObjectHolder Green;

    [SerializeField]
    ObjectHolder Blue;
    [SerializeField]
    ObjectHolder Orange;

    [SerializeField]
    ObjectHolder Purple;
    [SerializeField]
    ObjectHolder Yellow;

    [SerializeField]
    GameObject portal;

    [SerializeField]
    GameObject ladderPlatformObjects;

    [SerializeField]
    GameObject railingObject;

    public AudioSource successSound;
    public AudioSource errorSound;

    public void ButtonPress()
    {
        if (Activate() == true)
        {
            portal.transform.eulerAngles = new Vector3(portal.transform.eulerAngles.x, portal.transform.eulerAngles.y, 180f);
            ladderPlatformObjects.transform.position = new Vector3(916.2699584960938f, 107f, 94.94500732421875f);
            railingObject.SetActive(false);
            successSound.Play();
        }
        else
        {
            Debug.Log("Colors do not match");
            errorSound.Play();
        }
    }
    private bool Activate()
    {
        if (ValidCombo(Red.GetCurrentObject(), Green.GetCurrentObject()) == false) return false;
        if (ValidCombo(Orange.GetCurrentObject(), Blue.GetCurrentObject()) == false) return false;
        if (ValidCombo(Purple.GetCurrentObject(), Yellow.GetCurrentObject()) == false) return false;

        return true;
    }

    private bool ValidCombo(GameObject player1Obj, GameObject player2Obj)
    {
        if (player1Obj == null || player2Obj == null) return false;

        if (player1Obj.name == "Jack-Box" && player2Obj.name == "Jack-Jack") return true;

        if (player1Obj.name == "DisconnectedCatHead" && player2Obj.name == "DisconnectedCatBody") return true;

        if (player1Obj.name == "RotaryPhone-Base" && player2Obj.name == "RotaryPhone-Phone") return true;

        return false;
    }
}
