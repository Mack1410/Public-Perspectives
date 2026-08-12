using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SetColorScript : MonoBehaviour
{
    public MeshRenderer rendererBody;
    public void SetBodyColor(Color color)
    {
        rendererBody.material.color = color;
    }
}
