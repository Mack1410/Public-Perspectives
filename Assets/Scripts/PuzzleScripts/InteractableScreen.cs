using FishNet.Object;
using HeathenEngineering.Events;
using KinematicCharacterController.Examples;
using Player;
using System.Collections;
using System.Collections.Generic;
using Unity.Burst.CompilerServices;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

public class InteractableScreen : TriggerObject
{
    public PlayerControlRoot player;

    public Vector3 playerBodyPosition;
    public Vector3 playerBodyRotation;
    public float targetVerticalAngle;

    public Camera screenCamera;

    public Vector3 originalCameraPosition;
    public float originalOrthoSize;

    public GameObject interactableCanvas;
    public RawImage interactableScreenImage;

    public RectTransform interactableRect;
    
    MeshRenderer screenMesh;

    public List<MeshRenderer> visibleThroughPortals;

    public DragDropObject draggedObject = null;
    public DragDropObject dropObject = null;
    public ClickHoldObject clickHoldObject = null;

    public ClickObject clickObject = null;

    public Texture2D cursorTexture;
    public Texture2D dragTexture;

    public Vector2 cursorHotspot;

    public LayerMask outlineMask;
    public LayerMask raycastMask;

    [SerializeField]
    GameObject pingGameObject;

    private bool isVisible;
    public override void OnStartClient()
    {
        base.OnStartClient();

        cursorHotspot = new Vector2(cursorTexture.height / 2, 0);

        player = FindObjectOfType<PlayerControlRoot>();
        screenMesh = GetComponent<MeshRenderer>();
        EnableRendering();
    }
    public override void Trigger()
    {
        //If leaving screen
        if (player.isLocked)
        {
            player.LockMouse();
            UnsetCursor();

            player.canLook = true;
            player.isLocked = false;

            interactableCanvas.SetActive(false);
        }

        //If entering screen
        else if(!player.isLocked)
        {
            player.UnlockMouse();
            SetCursorTexture();

            player.canLook = false;
            player.isLocked = true;

            player.ZeroInputs();
            player.OverridePosition(playerBodyPosition);
            player.OverrideRotation(playerBodyRotation);
            player.OverrideCamera(targetVerticalAngle);

            interactableCanvas.SetActive(true);
        }
    }

    public bool isZoomed = false;

    public void OnPointerDown(PointerEventData eventData)
    {
        if (eventData.button == PointerEventData.InputButton.Right)
        {
            Vector3 zoomPosition = GetClickPositionOnCamera(eventData);
            screenCamera.transform.position = zoomPosition;
            screenCamera.orthographicSize = 10f;

            isZoomed = true;

            if (draggedObject != null)
            {
                if (draggedObject.dragImage != null)
                {
                    draggedObject.dragImage.transform.localScale = new Vector3(3f, 3f, 3f);
                }
            }

            return;
        }

        RaycastHit hit;
        GetHoveredObjectRay(eventData, out hit);

        if (hit.collider == null)
        {
            return;
        }

        if(eventData.button == PointerEventData.InputButton.Middle)
        {
            SpawnPingServer(pingGameObject, hit.point);
            return;
        }

        if (hit.transform.TryGetComponent<DragDropObject>(out draggedObject))
        {
            // Make in-game mouse and override with object icon
            if(draggedObject.draggable == true)
            {
                if(draggedObject.dragImage != null)
                {
                    draggedObject.dragImage.GetComponent<Image>().transform.position = eventData.position;

                    if (isZoomed) draggedObject.dragImage.transform.localScale = new Vector3(3f, 3f, 3f);

                    draggedObject.dragImage.SetActive(true);
                }
                SetCursorTextureDrag();
            }
        }

        if (hit.transform.TryGetComponent<ClickHoldObject>(out clickHoldObject))
        {
            SetCursorTextureDrag();

            if (clickHoldObject.ValidHold())
            {
                AcceptHoldServer(clickHoldObject.gameObject);
            }
        }

        if (hit.transform.TryGetComponent<ClickObject>(out clickObject))
        {
            StartCoroutine(Click());

            AcceptClickServer(clickObject.gameObject);
        }
    }

    public bool clickRunning = false;

    IEnumerator Click()
    {
        SetCursorTextureDrag();
        clickRunning = true;

        yield return new WaitForSeconds(0.2f);

        SetCursorTexture();
        clickRunning = false;
    }

    public void OnDrag(PointerEventData eventData)
    {
        if(clickHoldObject != null) 
        {
            RaycastHit hit;
            GetHoveredObjectRay(eventData, out hit);

            if(hit.collider != null && hit.transform.gameObject == clickHoldObject.gameObject)
            {
                
            }
            else
            {
                CancelHoldServer(clickHoldObject.gameObject);
                SetCursorTexture();
            }

        }

        if(draggedObject != null)
        {
            if(draggedObject.dragImage != null)
            {
                draggedObject.dragImage.GetComponent<Image>().transform.position = eventData.position;
            }
        }

/*        else if (clickObject != null)
        {
            RaycastHit hit;
            GetHoveredObjectRay(eventData, out hit);

            if (hit.collider != null && hit.transform.gameObject == clickObject.gameObject)
            {

            }
            else
            {
                CancelHoldServer(clickHoldObject.gameObject);
                SetCursorTexture();
            }
        }*/
    }

    void OnApplicationFocus(bool hasFocus)
    {
        if (hasFocus == false)
        {
            DiscardDrag();

            if (screenCamera.transform.position != originalCameraPosition)
            {
                screenCamera.transform.position = originalCameraPosition;
                screenCamera.orthographicSize = originalOrthoSize;
            }
        }
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if(CheckResetZoom(eventData)) return;

        if (clickHoldObject != null && eventData.button == PointerEventData.InputButton.Left)
        {
            CancelHoldServer(clickHoldObject.gameObject);
        }
        SetCursorTexture();
    }

    bool CheckResetZoom(PointerEventData eventData)
    {
        if (eventData.button == PointerEventData.InputButton.Right)
        {
            if (screenCamera.transform.position != originalCameraPosition)
            {
                screenCamera.transform.position = originalCameraPosition;
                screenCamera.orthographicSize = originalOrthoSize;

                isZoomed = false;

                if (draggedObject != null)
                {
                    if (draggedObject.dragImage != null)
                    {
                        draggedObject.dragImage.transform.localScale = Vector3.one;
                    }
                }

                return true;
            }
        }
        return false;
    }
/*
    public void OnBeginDrag(PointerEventData eventData)
    {
        RaycastHit hit;
        GetHoveredObjectRay(eventData, out hit);

        if (hit.collider == null) 
        {
            return;
        }

        if(hit.transform.TryGetComponent<DragDropObject>(out draggedObject))
        {
            Debug.Log(draggedObject.name);

            SetCursorTextureDrag();
            // Make in-game mouse and override with object icon
        }
    }*/
    public void OnEndDrag(PointerEventData eventData)
    {
        if (CheckResetZoom(eventData)) return;

        RaycastHit hit;
        GetHoveredObjectRay(eventData, out hit);

        if (draggedObject == null || hit.collider == null)
        {
            DiscardDrag();
            return;
        }

        if (hit.transform.TryGetComponent<DragDropObject>(out dropObject))
        {
            if (dropObject.ValidDrop(draggedObject) == true)
            {
                AcceptDropServer(draggedObject.gameObject, dropObject.gameObject);
            }
            else
            {
                if (clickHoldObject != null)
                {
                    CancelHoldServer(clickHoldObject.gameObject);
                }
            }
        }
        DiscardDrag();
    }

    public void DiscardDrag()
    {
        if(draggedObject != null)
        {
            if(draggedObject.dragImage != null)
            {
                draggedObject.dragImage.SetActive(false);

                draggedObject.dragImage.transform.localScale = Vector3.one;
            }
        }

        draggedObject = null;
        if(clickHoldObject != null)
        {
            CancelHoldServer(clickHoldObject.gameObject);
        }
        SetCursorTexture();
    }

    public void GetHoveredObjectRay(PointerEventData eventData, out RaycastHit raycastHit)
    {
        Vector3 cameraPoint = GetClickPositionOnCamera(eventData);

        RaycastHit hitTemp;

        if (Physics.Raycast(cameraPoint, screenCamera.transform.forward, out hitTemp, 300, outlineMask))
        {
            if (hitTemp.transform.gameObject.TryGetComponent<Outline>(out Outline outlineScript))
            {
                if (!outlineScript.enabled)
                {
                    Physics.Raycast(cameraPoint, screenCamera.transform.forward, out hitTemp, 300, raycastMask);
                }
            }
        }
        else
        {
            Physics.Raycast(cameraPoint, screenCamera.transform.forward, out hitTemp);
        }

        raycastHit = hitTemp;
    }

    public Vector3 GetClickPositionOnCamera(PointerEventData eventData)
    {
        Vector2 localPoint;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
           interactableRect,
           eventData.position,
           eventData.pressEventCamera,
           out localPoint
        );

        Rect rect = interactableRect.rect;
        localPoint.x /= rect.width;
        localPoint.y /= rect.height;
        Vector3 cameraPoint = screenCamera.ViewportToWorldPoint(localPoint);
        return cameraPoint;
    }

    private void OnDestroy()
    {
        DisableRendering();
    }

    private void DisableRendering()
    {
        RenderPipelineManager.beginCameraRendering -= RenderScreen;
    }

    private void EnableRendering()
    {
        RenderPipelineManager.beginCameraRendering += RenderScreen;
    }
    private void RenderScreen(ScriptableRenderContext context, Camera camera)
    {
        CheckVisibility();

        if (!isVisible)
        {
            return;
        }

        UniversalRenderPipeline.RenderSingleCamera(context, screenCamera);
    }
    public void SetCursorTextureDrag()
    {
        Cursor.SetCursor(dragTexture, cursorHotspot, CursorMode.Auto);
    }

    public void SetCursorTexture()
    {
        Cursor.SetCursor(cursorTexture, cursorHotspot, CursorMode.Auto);
    }

    public void UnsetCursor()
    {
        Cursor.SetCursor(null, Vector2.zero, CursorMode.Auto);
    }

    private void CheckVisibility()
    {
        isVisible = true;
        //If screen not in frustum of main camera
        if (!CameraUtility.VisibleFromCamera(screenMesh, Camera.main))
        {
            //Check if portals it can be seen through are visible
            foreach (MeshRenderer screen in visibleThroughPortals)
            {
                if (CameraUtility.VisibleFromCamera(screen, Camera.main))
                {
                    isVisible = true;
                    return;
                }
            }

            isVisible = false;
        }
    }

    //DropAction
    [ServerRpc(RequireOwnership = false)]
    void AcceptDropServer(GameObject draggedObj, GameObject dropObj)
    {
        AcceptDropObserver(draggedObj, dropObj);
    }

    [ObserversRpc]
    void AcceptDropObserver(GameObject draggedObj, GameObject dropObj)
    {
        DragDropObject dropObjScript = dropObj.GetComponent<DragDropObject>();

        DragDropObject draggedObjScript = draggedObj.GetComponent<DragDropObject>();

        dropObjScript.AcceptDrop(draggedObjScript);
    }

    //HoldActionsAccept
    [ServerRpc(RequireOwnership = false)]
    void AcceptHoldServer(GameObject holdObj)
    {
        AcceptHoldObserver(holdObj);
    }

    [ObserversRpc]
    void AcceptHoldObserver(GameObject holdObj)
    {
        ClickHoldObject holdObjScript = holdObj.GetComponent<ClickHoldObject>();

        holdObjScript.AcceptHold();
    }

    //HoldActionsCancel
    [ServerRpc(RequireOwnership = false)]
    void CancelHoldServer(GameObject holdObj)
    {
        CancelHoldObserver(holdObj);
    }

    [ObserversRpc]
    void CancelHoldObserver(GameObject holdObj)
    {
        ClickHoldObject holdObjScript = holdObj.GetComponent<ClickHoldObject>();

        holdObjScript.CancelHold();
    }

    //AcceptClick
    [ServerRpc(RequireOwnership = false)]
    void AcceptClickServer(GameObject clickObj)
    {
        AcceptClickObserver(clickObj);


    }

    [ObserversRpc]
    void AcceptClickObserver(GameObject clickObj)
    {
        ClickObject clickScript = clickObj.GetComponent<ClickObject>();

        clickScript.AcceptClick();
    }

    //Ping from Screen
    [ServerRpc(RequireOwnership = false)]
    void SpawnPingServer(GameObject obj, Vector3 location)
    {
        GameObject ping = Instantiate(obj, location, Quaternion.identity);
        ServerManager.Spawn(ping);
    }
}
