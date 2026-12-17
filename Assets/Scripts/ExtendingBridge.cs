using UnityEngine;

// butonlardan biri basılıyken köprü parça parça karşıya uzanıyor, birakilinca toplaniyor
// not: köprü objesi +z yönüne bakmalı, rotation 0 0 0
public class ExtendingBridge : MonoBehaviour
{
    public PressureButton[] buttons;   // 2 button da calistirir

    public int segments = 14;          // kopru parca sayisi
    public float extendTime = 1.2f;    // acilma suresi (sn)
    public float retractTime = 0.8f;   // kapanma suresi (sn)
    public float segmentGap = 0.05f;   // parcalar arasi ince cizgi(garaj kapisi gorunumu icin)

    Transform[] parts;
    float segLength;     // bir parçanın boyu
    Vector3 startEdge;   // köprünün başladığı kenar
    Vector3 size;        // köprünün gerçek boyutu
    float progress;      // kaç parça açık (0 = kapalı, segments = tam açık)

    void Start()
    {
        size = transform.lossyScale;
        segLength = size.z / segments;
        startEdge = transform.position - new Vector3(0, 0, size.z / 2);

        Renderer rend = GetComponent<Renderer>();

        // köprüyü parçalara bölüyorum: her parça ayrı bir küp
        parts = new Transform[segments];
        for (int i = 0; i < segments; i++)
        {
            GameObject p = GameObject.CreatePrimitive(PrimitiveType.Cube);
            p.name = "BridgePart_" + i;
            p.layer = gameObject.layer;                    // ground kalmali yoksa ziplanmaz
            p.transform.SetParent(transform.parent);
            p.GetComponent<Renderer>().sharedMaterial = rend.sharedMaterial;   // köprüyle aynı görünsün
            p.AddComponent<Rigidbody>().isKinematic = true; // hareket eden collider, robot titremesin diye
            parts[i] = p.transform;
        }

        // kopruyu gizleme
        rend.enabled = false;
        GetComponent<Collider>().enabled = false;

        UpdateParts();
    }

    void Update()
    {
        bool open = AnyButtonPressed();

        // basılıysa hedef tam açık, değilse sıfır. MoveTowards her karede biraz yaklaştırıyor
        float target = open ? segments : 0;
        float time = open ? extendTime : retractTime;
        progress = Mathf.MoveTowards(progress, target, segments / time * Time.deltaTime);

        UpdateParts();
    }

    bool AnyButtonPressed()
    {
        foreach (PressureButton b in buttons)
        {
            if (b != null && b.IsPressed) return true;
        }
        return false;
    }

    // her parçayı progress'e göre aç / kapat
    void UpdateParts()
    {
        for (int i = 0; i < segments; i++)
        {
            float amount = Mathf.Clamp01(progress - i);   // bu parçanın ne kadarı açık (0-1)
            Transform p = parts[i];

            p.gameObject.SetActive(amount > 0.001f);
            if (amount <= 0.001f) continue;

            float length = Mathf.Max(0.01f, segLength * amount - segmentGap);
            float zStart = startEdge.z + i * segLength;

            p.position = new Vector3(startEdge.x, transform.position.y, zStart + length / 2);
            p.rotation = Quaternion.identity;
            p.localScale = new Vector3(size.x, size.y, length);
        }
    }
}
