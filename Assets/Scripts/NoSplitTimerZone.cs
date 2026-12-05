using UnityEngine;
using System.Collections.Generic;

// Bu kutunun içinde bölünen robotlar için split sayacı ÇALIŞMAZ (ör. Oda 2).
// Collider kullanmaz: kamera ve fizik bu alandan hiç etkilenmez.
public class NoSplitTimerZone : MonoBehaviour
{
    [Tooltip("Sayaçsız alanın boyutu (objenin pozisyonu merkezdir)")]
    public Vector3 size = new Vector3(40f, 30f, 91f);

    private static readonly List<NoSplitTimerZone> zones = new List<NoSplitTimerZone>();

    void OnEnable()  { zones.Add(this); }
    void OnDisable() { zones.Remove(this); }

    bool ContainsPoint(Vector3 p)
    {
        Bounds b = new Bounds(transform.position, size);
        return b.Contains(p);
    }

    // GameManager bunu çağırır: verilen nokta herhangi bir sayaçsız alanın içinde mi?
    public static bool Contains(Vector3 point)
    {
        foreach (NoSplitTimerZone z in zones)
        {
            if (z != null && z.ContainsPoint(point)) return true;
        }
        return false;
    }

    // Scene ekranında alanı yeşil kutu olarak gösterir
    void OnDrawGizmos()
    {
        Gizmos.color = new Color(0.2f, 1f, 0.45f, 0.6f);
        Gizmos.DrawWireCube(transform.position, size);
    }
}