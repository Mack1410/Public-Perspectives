using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Device;
using UnityEngine.Rendering;

public class PortalRenderer : MonoBehaviour
{
    public Camera portalCamera;
    public int maxRecursions = 2;

    public int debugTotalRenderCount;

    private Camera mainCamera;
    private Portal[] allPortals;

    public List<Portal> renderedPortals = new List<Portal>();

    private List<Portal> distinctPortals = new List<Portal>();

    private void Start()
    {
        mainCamera = Camera.main;
        mainCamera.nearClipPlane = 0.001f;
        portalCamera.nearClipPlane = 0.001f;
        allPortals = FindObjectsOfType<Portal>();
        RenderPipelineManager.beginContextRendering += OnPre;
        RenderPipelineManager.endContextRendering += OnPost;
    }

    public void RefreshPortals()
    {
        allPortals = FindObjectsOfType<Portal>();
    }

    public void RefreshDistinctPortals()
    {
        distinctPortals = renderedPortals.Distinct().ToList();
    }

    private void OnDestroy()
    {
        RenderPipelineManager.beginContextRendering -= OnPre;
        RenderPipelineManager.endContextRendering -= OnPost;
    }

    private void OnPre(ScriptableRenderContext context, List<Camera> cameras)
    {
        debugTotalRenderCount = 0;

/*        foreach (var portal in allPortals)
        {
            // Skip rendering the view from this portal if player is not looking at it
            if (!CameraUtility.VisibleFromCamera(portal.screen, mainCamera))
            {
                continue;
            }

            portal.RenderViewthroughRecursive(
                mainCamera.transform.position,
                mainCamera.transform.rotation,
                out _,
                out _,
                out var renderCount,
                portalCamera,
                0,
                maxRecursions, context);

            debugTotalRenderCount += renderCount;
        }*/

        foreach (var visiblePortal in distinctPortals)
        {
            // Skip rendering the view from this portal if player is not looking at it
            if (!CameraUtility.VisibleFromCamera(visiblePortal.screen, mainCamera))
            {
                continue;
            }

            if (visiblePortal.gameObject.activeInHierarchy == false)
            {
                continue;
            }

            visiblePortal.RenderViewthroughRecursive(
                mainCamera.transform.position,
                mainCamera.transform.rotation,
                out _,
                out _,
                out var renderCount,
                portalCamera,
                0,
                maxRecursions, context);

            debugTotalRenderCount += renderCount;
        }
    }

    private void OnPost(ScriptableRenderContext context, List<Camera> cameras)
    {
        //ProtectScreenFromClipping();
        RenderTexturePool.Instance.ReleaseAllTextures();
    }

    private void OnValidate()
    {
        allPortals = FindObjectsOfType<Portal>();
    }

    private void ProtectScreenFromClipping()
    {
        float halfHeight = mainCamera.nearClipPlane * Mathf.Tan(mainCamera.fieldOfView * 0.5f * Mathf.Deg2Rad);
        float halfWidth = halfHeight * mainCamera.aspect;
        float dstToNearClipPlaneCorner = new Vector3(halfWidth, halfHeight, mainCamera.nearClipPlane).magnitude;
        float screenThickness = dstToNearClipPlaneCorner;

        foreach (var portal in allPortals)
        {
            Transform screenT = portal.screen.transform;
            bool camFacingSameDirAsPortal = Vector3.Dot(transform.forward, transform.position - mainCamera.transform.position) > 0;
            screenT.localScale = new Vector3(screenT.localScale.x, screenT.localScale.y, screenThickness);
            screenT.localPosition = Vector3.forward * screenThickness * ((camFacingSameDirAsPortal) ? 0.5f : -0.5f);
        }
    }
}