using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RenderZone : MonoBehaviour
{
    public List<Portal> visiblePortals;

    public PortalRenderer portalRenderer;

    private void Awake()
    {
        portalRenderer = Camera.main.gameObject.GetComponent<PortalRenderer>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            portalRenderer.renderedPortals.AddRange(visiblePortals);
            portalRenderer.RefreshDistinctPortals();
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            foreach (Portal visiblePortal in visiblePortals)
            {
                portalRenderer.renderedPortals.Remove(visiblePortal);
                portalRenderer.RefreshDistinctPortals();
            }
        }
    }

    private void OnValidate()
    {
        if (TryGetComponent<Portal>(out Portal zonePortal))
        {
            visiblePortals = new List<Portal>();
            visiblePortals.Add(zonePortal.linkedPortal);

            foreach (Portal zoneVisiblePortal in zonePortal.visiblePortals)
            {
                visiblePortals.Add(zoneVisiblePortal);
            }
        }
    }

    private void OnDrawGizmosSelected()
    {
        // Visible portals
        Gizmos.color = Color.blue;
        foreach (var visiblePortal in visiblePortals)
        {
            if(visiblePortal == null) continue;
            Gizmos.DrawLine(transform.position, visiblePortal.transform.position);
        }
    }
}
