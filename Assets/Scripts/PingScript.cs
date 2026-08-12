using FishNet.Object;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PingScript : NetworkBehaviour
{
    Material blackMaterial;
    Material whiteMaterial;
    Renderer renderer;

    Color colorA, colorB;

    public int despawnTime;

    float alpha;
    float timer = 0;

    private void Awake()
    {
        timer = 0;
        alpha = 0;

        renderer = GetComponent<Renderer>();
        blackMaterial = renderer.materials[0];
        whiteMaterial = renderer.materials[1];
        colorA = whiteMaterial.color;
        colorB = blackMaterial.color;
    }
    // Update is called once per frame
    void Update()
    {
        alpha = Mathf.PingPong(Time.time/2, 0.65f);

        colorB = blackMaterial.color;
        colorB.a = alpha;
        blackMaterial.color = colorB;

        colorA = whiteMaterial.color;
        colorA.a = alpha; 
        whiteMaterial.color = colorA;

        renderer.materials[0] = blackMaterial;
        renderer.materials[1] = whiteMaterial;

        timer += Time.deltaTime;

        if (timer % 60 > despawnTime)
        {
            Despawn();
        }
    }

    [ServerRpc(RequireOwnership = false)]
    public void Despawn()
    {
        Destroy(gameObject);
        if(IsServer)
        {
            ServerManager.Despawn(this.gameObject);
        }
    }
}
