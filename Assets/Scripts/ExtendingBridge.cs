using UnityEngine;

// Butonla açılan, animasyonlu köprü (Oda 1).
// Butonlardan HERHANGİ BİRİNE basılıyken köprü başlangıç kenarından karşıya doğru parça parça uzanır.
// Hiçbir butona basılmıyorsa uçtan geriye doğru toplanır (üstündeki robot düşer).
//
// Kullanım: Bu script'i köprü objesine ekle (uzun küp). Köprü +Z yönünde uzanıyor olmalı
// (Rotation 0,0,0). Buttons listesine iki PressureButton'ı sürükle.
// Oyunda köprünün kendisi gizlenir; yerine aynı materyalle parçalar oluşturulur.
public class ExtendingBridge : MonoBehaviour
{
    [Tooltip("Bu butonlardan herhangi biri basılıyken köprü açık kalır.")]
    public PressureButton[] buttons;

    [Header("Animasyon")]
    [Tooltip("Köprü kaç parçadan oluşsun.")]
    public int segments = 14;
    [Tooltip("Köprünün tamamen uzanma süresi (saniye).")]
    public float extendTime = 1.2f;
    [Tooltip("Köprünün tamamen toplanma süresi (saniye).")]
    public float retractTime = 0.8f;
    [Tooltip("Parçalar arasındaki ince boşluk (garaj kapısı çizgileri gibi görünür).")]
    public float segmentGap = 0.05f;

    private Transform[] parts;
    private float segLength;
    private Vector3 startEdge;     // Köprünün başladığı kenarın ortası (dünya)
    private Vector3 size;          // Köprünün dünya ölçüleri
    private float progress;        // 0 = kapalı, segments = tamamen açık

    void Start()
    {
        // Köprünün dünya ölçüleri (Rotation 0,0,0 varsayılıyor)
        size = transform.lossyScale;
        segLength = size.z / Mathf.Max(1, segments);
        startEdge = transform.position - new Vector3(0f, 0f, size.z * 0.5f);

        Renderer rend = GetComponent<Renderer>();
        Material mat = rend != null ? rend.sharedMaterial : null;

        parts = new Transform[segments];
        for (int i = 0; i < segments; i++)
        {
            GameObject p = GameObject.CreatePrimitive(PrimitiveType.Cube);
            p.name = $"BridgePart_{i}";
            p.layer = gameObject.layer;                 // Ground katmanı korunur (zıplama için)
            p.transform.SetParent(transform.parent, true);
            if (mat != null) p.GetComponent<Renderer>().sharedMaterial = mat;

            Rigidbody rb = p.AddComponent<Rigidbody>(); // Hareket eden collider fizikle uyumlu olsun
            rb.isKinematic = true;

            parts[i] = p.transform;
        }

        // Orijinal köprüyü gizle (parçalar onun yerini alıyor)
        if (rend != null) rend.enabled = false;
        Collider col = GetComponent<Collider>();
        if (col != null) col.enabled = false;

        progress = 0f;
        UpdateParts();
    }

    void Update()
    {
        bool open = false;
        if (buttons != null)
            foreach (PressureButton b in buttons)
                if (b != null && b.IsPressed) { open = true; break; }

        float target = open ? segments : 0f;
        float speed = segments / Mathf.Max(0.05f, open ? extendTime : retractTime);
        progress = Mathf.MoveTowards(progress, target, speed * Time.deltaTime);

        UpdateParts();
    }

    void UpdateParts()
    {
        for (int i = 0; i < parts.Length; i++)
        {
            // Bu parçanın ne kadarı açık (0..1). Parçalar sırayla, baştan sona uzanır.
            float f = Mathf.Clamp01(progress - i);
            Transform p = parts[i];

            if (f <= 0.001f)
            {
                if (p.gameObject.activeSelf) p.gameObject.SetActive(false);
                continue;
            }
            if (!p.gameObject.activeSelf) p.gameObject.SetActive(true);

            float len = Mathf.Max(0.01f, segLength * f - segmentGap);
            float zStart = startEdge.z + i * segLength;

            p.position = new Vector3(startEdge.x, transform.position.y, zStart + len * 0.5f);
            p.rotation = Quaternion.identity;
            p.localScale = new Vector3(size.x, size.y, len);
        }
    }
}
