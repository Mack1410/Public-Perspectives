using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class Portal : MonoBehaviour {
    [Header ("Main Settings")]
    public Portal linkedPortal;
    public MeshRenderer screen;
    public int recursionLimit = 5;

    [Header ("Advanced Settings")]
    public float nearClipOffset = 0.05f;
    public float nearClipLimit = 0.2f;
    public Vector3 Gravity = new Vector3(0, -30f, 0);

    PortalRenderer portalRenderer;

    Camera playerCam;
    List<PortalTraveller> trackedTravellers;
    public MeshFilter screenMeshFilter;

    void Awake () {

        playerCam = Camera.main;

        portalRenderer = playerCam.GetComponent<PortalRenderer>();

        viewthroughMaterial = screen.material;

        trackedTravellers = new List<PortalTraveller> ();
        screenMeshFilter = screen.GetComponent<MeshFilter> ();
        screen.material.SetInteger("displayMask", 1);

        //CreateViewTexture();
        screen.shadowCastingMode = ShadowCastingMode.Off;

        normalInvisible = transform.Find("Invisible");
        normalVisible = transform.Find("Visible");
    }

    private void OnEnable()
    {
        portalRenderer.RefreshPortals();
    }

    private void OnDisable()
    {
        portalRenderer.RefreshPortals();
    }

    private Vector4 vectorPlane;
    private void Start()
    {
        var plane = new Plane(normalVisible.forward, transform.position);
        vectorPlane = new Vector4(plane.normal.x, plane.normal.y, plane.normal.z, plane.distance);
    }

    void LateUpdate () {
        HandleTravellers ();
    }

    void HandleTravellers () {

        for (int i = 0; i < trackedTravellers.Count; i++) {
            PortalTraveller traveller = trackedTravellers[i];
            Transform travellerT = traveller.transform;
            var m = linkedPortal.transform.localToWorldMatrix * transform.worldToLocalMatrix * travellerT.localToWorldMatrix;

            Vector3 offsetFromPortal = travellerT.position - transform.position;
            int portalSide = System.Math.Sign (Vector3.Dot (offsetFromPortal, transform.forward));
            int portalSideOld = System.Math.Sign (Vector3.Dot (traveller.previousOffsetFromPortal, transform.forward));
            // Teleport the traveller if it has crossed from one side of the portal to the other
            if (portalSide != portalSideOld) {
                var positionOld = travellerT.position;
                var rotOld = travellerT.rotation;
                traveller.Teleport (transform, linkedPortal.transform, m.GetColumn (3), m.rotation, linkedPortal.Gravity);
                
                
                //traveller.graphicsClone.transform.SetPositionAndRotation (positionOld, rotOld);
                // Can't rely on OnTriggerEnter/Exit to be called next frame since it depends on when FixedUpdate runs
                linkedPortal.OnTravellerEnterPortal (traveller);
                trackedTravellers.RemoveAt (i);
                i--;

            } else {
                //traveller.graphicsClone.transform.SetPositionAndRotation (m.GetColumn (3), m.rotation);
                traveller.previousOffsetFromPortal = offsetFromPortal;
            }
        }
    }

    private struct VisiblePortalResources
    {
        public Portal VisiblePortal;
        public RenderTexturePool.PoolItem PoolItem;
        public Texture OriginalTexture;
    }

    private Material viewthroughMaterial;

    public bool ShouldRender => screen.isVisible;

    public void RenderViewthroughRecursive(
        Vector3 refPosition,
        Quaternion refRotation,
        out RenderTexturePool.PoolItem temporaryPoolItem,
        out Texture originalTexture,
        out int debugRenderCount,
        Camera portalCamera,
        int currentRecursion,
        int maxRecursions,
        ScriptableRenderContext context)
    {
        debugRenderCount = 1;

        // Calculate virtual camera position and rotation

        Vector3 virtualPosition = TransformPositionBetweenPortals(this, linkedPortal, refPosition);
        Quaternion virtualRotation = TransformRotationBetweenPortals(this, linkedPortal, refRotation);

        // Setup portal camera for calculations

        portalCamera.transform.SetPositionAndRotation(virtualPosition, virtualRotation);

        // Convert target portal's plane to camera space (relative to target camera)

        var targetViewThroughPlaneCameraSpace =
            Matrix4x4.Transpose(Matrix4x4.Inverse(portalCamera.worldToCameraMatrix))
            * linkedPortal.vectorPlane;

        // Set portal camera projection matrix to clip walls between target portal and target camera
        // Inherits main camera near/far clip plane and FOV settings

        var obliqueProjectionMatrix = playerCam.CalculateObliqueMatrix(targetViewThroughPlaneCameraSpace);
        portalCamera.projectionMatrix = obliqueProjectionMatrix;

        // Store visible portal resources to release and reset (see function description for details)

        var visiblePortalResourcesList = new List<VisiblePortalResources>();

        // Save frustum planes before recursion locally so visibility can be compared without being affected by the camera moving
        Plane[] portalFrustumPlanes = GeometryUtility.CalculateFrustumPlanes(portalCamera);

        // Recurse if not at limit

        if (currentRecursion < maxRecursions)
        {

            foreach (var visiblePortal in linkedPortal.visiblePortals)
            {

                if(!GeometryUtility.TestPlanesAABB(portalFrustumPlanes, visiblePortal.screen.bounds))
                {
                    continue;
                }

                visiblePortal.RenderViewthroughRecursive(
                    virtualPosition,
                    virtualRotation,
                    out var visiblePortalTemporaryPoolItem,
                    out var visiblePortalOriginalTexture,
                    out var visiblePortalRenderCount,
                    portalCamera,
                    currentRecursion + 1,
                    maxRecursions, context);

                visiblePortalResourcesList.Add(new VisiblePortalResources()
                {
                    OriginalTexture = visiblePortalOriginalTexture,
                    PoolItem = visiblePortalTemporaryPoolItem,
                    VisiblePortal = visiblePortal
                });

                debugRenderCount += visiblePortalRenderCount;
            }
        }
        else
        {
            foreach (var visiblePortal in linkedPortal.visiblePortals)
            {
                visiblePortal.ShowViewthroughDefaultTexture(out var visiblePortalOriginalTexture);

                visiblePortalResourcesList.Add(new VisiblePortalResources()
                {
                    OriginalTexture = visiblePortalOriginalTexture,
                    VisiblePortal = visiblePortal
                });
            }
        }

        // Get new temporary render texture and set to portal's material
        // Will be released by CALLER, not by this function. This is so that the caller can use the render texture
        // for their own purposes, such as a Render() or a main camera render, before releasing it.

        temporaryPoolItem = RenderTexturePool.Instance.GetTexture();

        // Use portal camera

        portalCamera.targetTexture = temporaryPoolItem.Texture;
        portalCamera.transform.SetPositionAndRotation(virtualPosition, virtualRotation);
        portalCamera.projectionMatrix = obliqueProjectionMatrix;
        // Render portal camera to target texture

        {
            linkedPortal.screen.enabled = false;
            UniversalRenderPipeline.RenderSingleCamera(context, portalCamera);
            linkedPortal.screen.enabled = true;
        }

        // Reset and release

        foreach (var resources in visiblePortalResourcesList)
        {
            // Reset to original texture
            // So that it will remain correct if the visible portal is still expecting to be rendered
            // on another camera but has already rendered its texture. Originally the texture may be overriden by other renders.

            resources.VisiblePortal.viewthroughMaterial.SetTexture("_MainTex", resources.OriginalTexture);

            // Release temp render texture

            if (resources.PoolItem != null)
            {
                RenderTexturePool.Instance.ReleaseTexture(resources.PoolItem);
            }
        }

        // Must be after camera render, in case it renders itself (in which the texture must not be replaced before rendering itself)
        // Must be after restore, in case it restores its own old texture (in which the new texture must take precedence)

        originalTexture = viewthroughMaterial.GetTexture("_MainTex");
        viewthroughMaterial.SetTexture("_MainTex", temporaryPoolItem.Texture);
    }

    public Transform normalInvisible;
    public Transform normalVisible;

    public Collider wallCollider;
    public static Vector3 TransformPositionBetweenPortals(Portal sender, Portal target, Vector3 position)
    {
        return
            target.normalInvisible.TransformPoint(
                sender.normalVisible.InverseTransformPoint(position));
    }

    public static Vector3 TransformDirectionBetweenPortals(Portal sender, Portal target, Vector3 position)
    {
        return
            target.normalInvisible.TransformDirection(
                sender.normalVisible.InverseTransformDirection(position));
    }

    public static Quaternion TransformRotationBetweenPortals(Portal sender, Portal target, Quaternion rotation)
    {
        return
            target.normalInvisible.rotation *
            Quaternion.Inverse(sender.normalVisible.rotation) *
            rotation;
    }

    public Texture viewthroughDefaultTexture;
    private void ShowViewthroughDefaultTexture(out Texture originalTexture)
    {
        originalTexture = viewthroughMaterial.GetTexture("_MainTex");
        viewthroughMaterial.SetTexture("_MainTex", viewthroughDefaultTexture);
    }

    private void OnDestroy()
    {
        Destroy(viewthroughMaterial);
    }

    public Portal[] visiblePortals;

    private void OnDrawGizmosSelected()
    {
        if (linkedPortal != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawLine(transform.position, linkedPortal.transform.position);
        }

        // Visible portals
        Gizmos.color = Color.blue;
        foreach (var visiblePortal in visiblePortals)
        {
            Gizmos.DrawLine(transform.position, visiblePortal.transform.position);
        }
    }

    void OnTravellerEnterPortal (PortalTraveller traveller) {
        if (!trackedTravellers.Contains (traveller)) {
            traveller.EnterPortalThreshold (wallCollider);
            traveller.previousOffsetFromPortal = traveller.transform.position - transform.position;
            trackedTravellers.Add (traveller);
        }
    }

    void OnTriggerEnter (Collider other) {
        var traveller = other.GetComponent<PortalTraveller> ();
        if (traveller) {
            OnTravellerEnterPortal (traveller);
        }
    }

    void OnTriggerExit (Collider other) {
        var traveller = other.GetComponent<PortalTraveller> ();
        if (traveller && trackedTravellers.Contains (traveller)) {
            traveller.ExitPortalThreshold (wallCollider);
            trackedTravellers.Remove (traveller);
        }
    }

    void OnValidate () {
        if (linkedPortal != null) {
            linkedPortal.linkedPortal = this;
        }
    }
}