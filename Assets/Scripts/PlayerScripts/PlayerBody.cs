using Player;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerBody : PortalTraveller
{
    [SerializeField]
    private PlayerCamera Camera;

    [SerializeField]
    private PlayerControlRoot Root;

    [SerializeField]
    private TransformInterpolate Interpolation;

    [NonSerialized]
    public Rigidbody body;

    //[NonSerialized]
    public float verticalVelocity = 0f;

    public float terminalVelocity = -30f;

    public float MoveSpeed = 10f;
    public float GravityPull = -30f;

    public Transform ledgeRayOrigin;

    [Header("Player Grounded")]
    [Tooltip("If the character is grounded or not")]
    public bool Grounded = false;
    [Tooltip("Center of Ground Check sphere")]
    public Transform GroundCheckCenter;
    [Tooltip("The radius of the grounded check. Should match the radius of the Collider")]
    public float GroundedRadius = 0.5f;
    [Tooltip("What layers the character uses as ground")]
    public LayerMask GroundLayers;

    PlayerCharacterInputs characterInputs = new PlayerCharacterInputs();

    public new void Awake()
    {
        base.Awake();
        body = GetComponent<Rigidbody>();
    }

    public void UpdateMovement(Vector3 playerInput)
    {
        GroundedCheck();
        UpdateGravity();

        //Update player movement by input then add gravity based on orientation
        body.velocity = playerInput * MoveSpeed + body.transform.up * verticalVelocity;

        //Rotate player body towards camera y look
        body.transform.rotation = Quaternion.LookRotation(Camera.PlanarDirection, body.transform.up);

        if(body.velocity == Vector3.zero) { return; }

        Vector3 rayOrigin = ledgeRayOrigin.position + body.velocity / 50;
        Vector3 rayDirection = body.velocity - transform.up * 100;

        Physics.Raycast(rayOrigin, rayDirection, out RaycastHit hit, 2f);
        Debug.DrawRay(ledgeRayOrigin.position + body.velocity / 50, (body.velocity - transform.up * 100) * 0.02f, Color.red, 10);

        if(hit.collider == null || (hit.collider != null && IsInLayerMask(8, hit.collider.excludeLayers)) ) 
        {
            if (!Root.isClimbing)
            {
                body.velocity = playerInput * 0 + body.transform.up * verticalVelocity;
            }
        }
    }

    public static bool IsInLayerMask(int layer, LayerMask layermask) 
    { 
        return layermask == (layermask | (1 << layer)); 
    }

    public void UpdateLastInput(PlayerCharacterInputs characterInputs)
    {
        this.characterInputs = characterInputs;
    }

    private void UpdateGravity()
    {
        if (Grounded || Root.isClimbing)
        {
            verticalVelocity = 0f;
            return;
        }

        if (verticalVelocity > terminalVelocity)
        {
            verticalVelocity += GravityPull * Time.deltaTime;
        }
    }
    private void GroundedCheck()
    {
        Grounded = Physics.CheckSphere(GroundCheckCenter.transform.position, GroundedRadius, GroundLayers, QueryTriggerInteraction.Ignore);
    }

    public override void Teleport(Transform fromPortal, Transform toPortal, Vector3 pos, Quaternion rot, Vector3 Gravity)
    {
        Interpolation.enabled = false;
        transform.position = pos;
        transform.rotation = rot;

        //Recalculate movement input with current player rotation
        Root.ResyncInput();

        Camera.Resync();
        Physics.SyncTransforms();
        Interpolation.enabled = true;
    }

    public void OverridePosition(Vector3 position)
    {
        Interpolation.enabled = false;
        transform.position = position;

        Physics.SyncTransforms();
        Interpolation.enabled = true;
    }

    public void OverrideRotation(Vector3 rotationAngles)
    {
        Interpolation.enabled = false;

        Quaternion targetRotation = Quaternion.Euler(rotationAngles);
        transform.rotation = targetRotation;

        Physics.SyncTransforms();
        Interpolation.enabled = true;
    }

    private void OnDrawGizmosSelected()
    {
        Color transparentGreen = new Color(0.0f, 1.0f, 0.0f, 0.35f);
        Color transparentRed = new Color(1.0f, 0.0f, 0.0f, 0.35f);

        if (Grounded) Gizmos.color = transparentGreen;
        else Gizmos.color = transparentRed;

        // when selected, draw a gizmo in the position of, and matching radius of, the grounded collider
        Gizmos.DrawSphere(GroundCheckCenter.transform.position, GroundedRadius);
    }

}
