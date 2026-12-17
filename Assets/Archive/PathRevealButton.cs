using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Oda 3 – 1. buton: Yolu gösterir.
// Robot basınca: robotlar donar, tepeden kamera açılır, karolar yeni yüksekliklere geçer,
// kuyruklu yıldız yolu gösterir, sonra kamera normale döner.
// Sonra cooldown başlar. Cooldown bitse bile robot butondan inip TEKRAR basmadan çalışmaz.
// PressureButton prefab'ının üstüne eklenebilir (Gate alanını boş bırak).
public class PathRevealButton : MonoBehaviour
{
    [Header("Bağlantılar")]
    public TileFloorGenerator floor;
    public PathLightGuide guide;
    [Tooltip("Odanın tepesindeki kamera. Kamera bileşeni KAPALI başlamalı, Audio Listener olmamalı.")]
    public Camera overheadCamera;

    [Header("Ayarlar")]
    [Tooltip("Bir kullanımdan sonra kaç saniye beklensin.")]
    public float cooldown = 15f;
    [Tooltip("Karoların yeni yüksekliğe geçiş süresi.")]
    public float heightChangeDuration = 0.8f;
    [Tooltip("Gösterim sırasında robotlar hareket edemesin.")]
    public bool freezeBlobs = true;

    [Header("Gösterge ışıkları (boşsa 'IndicatorLights' altındakiler kullanılır)")]
    public Renderer[] indicators;
    public Color readyColor = new Color(0.2f, 1f, 0.45f);
    public Color busyColor = new Color(1f, 0.15f, 0.25f);

    private readonly HashSet<Collider> pressing = new HashSet<Collider>();
    private bool armed = true;      // Robot inip tekrar basınca true olur
    private bool busy;              // Gösterim ya da cooldown sürüyor

    void Start()
    {
        if (floor == null) floor = FindAnyObjectByType<TileFloorGenerator>();
        if (guide == null && floor != null) guide = floor.GetComponent<PathLightGuide>();
        if (overheadCamera != null) overheadCamera.enabled = false;

        if (indicators == null || indicators.Length == 0)
        {
            Transform lights = FindDeepChild(transform, "IndicatorLights");
            if (lights != null) indicators = lights.GetComponentsInChildren<Renderer>();
        }
        SetIndicator(readyColor);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.GetComponentInParent<BlobController>() == null) return;

        pressing.Add(other);

        if (armed && !busy)
        {
            armed = false;
            StartCoroutine(RevealSequence());
        }
    }

    void OnTriggerExit(Collider other)
    {
        pressing.Remove(other);
    }

    void FixedUpdate()
    {
        // Bölünme/birleşmede robotlar silinip yeniden oluşuyor; silinenleri temizle
        pressing.RemoveWhere(c => c == null || !c.enabled || !c.gameObject.activeInHierarchy);

        // Buton boşaldıysa tekrar kullanılabilir (cooldown da bitmişse)
        if (pressing.Count == 0) armed = true;
    }

    IEnumerator RevealSequence()
    {
        busy = true;
        SetIndicator(busyColor);

        List<BlobController> frozen = freezeBlobs ? FreezeBlobs() : null;
        if (overheadCamera != null) overheadCamera.enabled = true;

        if (floor != null)
        {
            floor.RandomizeHeights(heightChangeDuration);
            yield return new WaitForSeconds(heightChangeDuration + 0.2f);
        }

        if (guide != null) yield return StartCoroutine(guide.Play());

        if (overheadCamera != null) overheadCamera.enabled = false;
        if (frozen != null) Unfreeze(frozen);

        yield return new WaitForSeconds(cooldown);

        busy = false;
        SetIndicator(readyColor);
    }

    List<BlobController> FreezeBlobs()
    {
        var list = new List<BlobController>();
        foreach (BlobController b in FindObjectsByType<BlobController>())
        {
            if (!b.enabled) continue;
            b.enabled = false;

            Rigidbody rb = b.GetComponent<Rigidbody>();
            if (rb != null) rb.linearVelocity = new Vector3(0f, rb.linearVelocity.y, 0f);

            list.Add(b);
        }
        return list;
    }

    void Unfreeze(List<BlobController> list)
    {
        foreach (BlobController b in list)
            if (b != null) b.enabled = true;
    }

    void SetIndicator(Color c)
    {
        if (indicators == null) return;
        foreach (Renderer r in indicators)
        {
            if (r == null) continue;
            Material m = r.material;
            m.SetColor("_BaseColor", c);
            m.EnableKeyword("_EMISSION");
            m.SetColor("_EmissionColor", c * 2f);
        }
    }

    static Transform FindDeepChild(Transform parent, string name)
    {
        foreach (Transform child in parent.GetComponentsInChildren<Transform>(true))
            if (child.name == name) return child;
        return null;
    }
}
