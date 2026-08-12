using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class ScreenClick : MonoBehaviour, IPointerClickHandler, IBeginDragHandler, IEndDragHandler, IDragHandler, IPointerDownHandler, IPointerUpHandler
{
    public InteractableScreen connectedScreen;
    public RectTransform interactableRect;

    float minDimension;
    float minDistance;

    Vector2 startPosition;
    Vector2 endPosition;

    private void Awake()
    {
        minDimension = Mathf.Min(Screen.width, Screen.height);

        minDistance = 0.03f * minDimension;
    }
    public void OnPointerClick(PointerEventData eventData)
    {
        //connectedScreen.OnPointerClick(eventData);
    }

    public void OnPointerDown(PointerEventData eventData) 
    {
        startPosition = eventData.position;
        connectedScreen.OnPointerDown(eventData);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        endPosition = eventData.position;

        float mouseMovedDistance = Vector2.Distance(startPosition, endPosition);

        //Dragged
        if (mouseMovedDistance >= minDistance)
        {
            connectedScreen.OnEndDrag(eventData);
        }

        else
        {
            connectedScreen.DiscardDrag();
            connectedScreen.OnPointerUp(eventData);
        }
    }
    public void OnBeginDrag(PointerEventData eventData)
    {
/*        Debug.Log("Dragging");
        connectedScreen.OnBeginDrag(eventData);*/
    }

    public void OnDrag(PointerEventData eventData) 
    {
        connectedScreen.OnDrag(eventData);
    }

    public void OnEndDrag(PointerEventData eventData)
    {
/*        connectedScreen.OnEndDrag(eventData);*/
    }
}
