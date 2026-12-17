using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Oda 3: Güvenli yolu gösteren kuyruklu yıldız.
// Kendi kendine çalışmaz; PathRevealButton çağırınca (Play) yola çıkar.
// Girişten çıkışa kadar güvenli karoların üstünden geçer, arkasında uzun bir iz bırakır.
// TileFloorGenerator ile AYNI objeye eklenir.
[RequireComponent(typeof(TileFloorGenerator))]
public class PathLightGuide : MonoBehaviour
{
    [Header("Hareket")]
    [Tooltip("Saniyede kaç karo ilerlesin. 5 ile 55 karoluk yol ~11 sn, 7 ile 82 karoluk yol ~12 sn sürer.")]
    public float tilesPerSecond = 5f;
    [Tooltip("Yıldızın karonun üstünden yüksekliği.")]
    public float heightAboveTile = 0.8f;
    [Tooltip("Çıkışa varınca sönmeden önce bekleme.")]
    public float endPause = 0.6f;

    [Header("Görünüm")]
    [Tooltip("İsteğe bağlı: kendi yıldız objen. Boşsa otomatik oluşturulur.")]
    public GameObject cometPrefab;
    public Color cometColor = new Color(0.45f, 0.9f, 1f);
    public float headSize = 0.5f;
    [Tooltip("Kuyruğun ne kadar uzun kalacağı (saniye).")]
    public float trailTime = 1.4f;
    public float lightRange = 7f;
    public float lightIntensity = 4f;

    public bool IsPlaying { get; private set; }

    private TileFloorGenerator generator;
    private GameObject comet;
    private TrailRenderer trail;

    void Awake()
    {
        generator = GetComponent<TileFloorGenerator>();
        comet = cometPrefab != null ? Instantiate(cometPrefab, transform) : CreateDefaultComet();
        trail = comet.GetComponentInChildren<TrailRenderer>();
        comet.SetActive(false);
    }

    // Yolun kaç saniye süreceği (kamera vs. için)
    public float Duration
    {
        get
        {
            int count = generator.GetPathCells().Count;
            return Mathf.Max(0, count - 1) / Mathf.Max(0.1f, tilesPerSecond) + endPause;
        }
    }

    // Yıldızı yola çıkarır; bitene kadar bekletmek için: yield return StartCoroutine(guide.Play());
    public IEnumerator Play()
    {
        List<Vector3> points = generator.GetPathWorldPoints();
        if (points.Count < 2)
        {
            Debug.LogWarning("PathLightGuide: Yol bulunamadı. İlk satırda '#' var mı?");
            yield break;
        }

        IsPlaying = true;
        Vector3 up = Vector3.up * heightAboveTile;

        comet.transform.position = points[0] + up;
        if (trail != null) trail.Clear();
        comet.SetActive(true);

        float segmentTime = 1f / Mathf.Max(0.1f, tilesPerSecond);

        for (int i = 0; i < points.Count - 1; i++)
        {
            Vector3 a = points[i] + up;
            Vector3 b = points[i + 1] + up;
            float t = 0f;

            while (t < segmentTime)
            {
                t += Time.deltaTime;
                comet.transform.position = Vector3.Lerp(a, b, Mathf.Clamp01(t / segmentTime));
                yield return null;
            }
        }

        yield return new WaitForSeconds(endPause);
        comet.SetActive(false);
        IsPlaying = false;
    }

    GameObject CreateDefaultComet()
    {
        GameObject go = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        go.name = "PathComet";
        go.transform.SetParent(transform, false);
        go.transform.localScale = Vector3.one * headSize;

        // Robota çarpmasın
        Destroy(go.GetComponent<Collider>());

        // Her render ayarında çalışan, ışıktan etkilenmeyen basit materyal
        Material mat = new Material(Shader.Find("Sprites/Default"));
        mat.color = cometColor;
        go.GetComponent<Renderer>().material = mat;

        Light l = go.AddComponent<Light>();
        l.type = LightType.Point;
        l.color = cometColor;
        l.range = lightRange;
        l.intensity = lightIntensity;
        l.shadows = LightShadows.None;

        TrailRenderer tr = go.AddComponent<TrailRenderer>();
        tr.time = trailTime;
        tr.minVertexDistance = 0.05f;
        tr.widthCurve = new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(1f, 0f));
        tr.widthMultiplier = headSize * 0.9f;
        tr.material = mat;
        Gradient g = new Gradient();
        g.SetKeys(
            new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(cometColor, 0.25f), new GradientColorKey(cometColor, 1f) },
            new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(0.6f, 0.5f), new GradientAlphaKey(0f, 1f) });
        tr.colorGradient = g;

        return go;
    }
}
