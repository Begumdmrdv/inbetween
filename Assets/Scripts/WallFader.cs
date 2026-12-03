using UnityEngine;
using UnityEngine.Rendering;
using System.Collections.Generic;

// Kamera ile robot(lar) arasına giren "Wall" etiketli objeleri gizler (gölgesi kalır)
public class WallFader : MonoBehaviour
{
    public float radius = 0.4f;
    private readonly List<Renderer> hidden = new List<Renderer>();

    void LateUpdate()
    {
        foreach (Renderer r in hidden)
            if (r != null) r.shadowCastingMode = ShadowCastingMode.On;
        hidden.Clear();

        foreach (GameObject blob in GameObject.FindGameObjectsWithTag("Player"))
        {
            Vector3 dir = blob.transform.position - transform.position;
            RaycastHit[] hits = Physics.SphereCastAll(transform.position, radius, dir.normalized,
                                                      dir.magnitude, Physics.DefaultRaycastLayers,
                                                      QueryTriggerInteraction.Ignore);
            foreach (RaycastHit h in hits)
            {
                if (!h.collider.CompareTag("Wall")) continue;
                foreach (Renderer r in h.collider.GetComponentsInChildren<Renderer>())
                {
                    r.shadowCastingMode = ShadowCastingMode.ShadowsOnly;   // Görünmez, gölgesi kalır
                    hidden.Add(r);
                }
            }
        }
    }
}