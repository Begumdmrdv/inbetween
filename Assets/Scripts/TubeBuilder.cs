using UnityEngine;
using UnityEngine.Splines;

// Cam tüpün yolunu ve ışık halkalarını oluşturur.
// Kullanım: Spline Container + Spline Extrude olan objeye ekle,
// bileşenin ⋮ menüsünden "Tüpü Oluştur"a bas.
[RequireComponent(typeof(SplineContainer))]
public class TubeBuilder : MonoBehaviour
{
    [Tooltip("Tüpün geçeceği noktalar (dünya koordinatı). Obje (0,0,0)'da durmalı.")]
    public Vector3[] points = new Vector3[]
    {
        new Vector3(0.23f, 1.45f, 253f),   // Oda 3 çıkış kapısı
        new Vector3(0.23f, 1.25f, 259f),
        new Vector3(6f,    0.8f,  266f),
        new Vector3(18f,   0.2f,  270f),
        new Vector3(32f,  -0.5f,  268f),
        new Vector3(43f,  -1.3f,  260f),
        new Vector3(49f,  -2.2f,  248f),
        new Vector3(51f,  -3.1f,  232f),
        new Vector3(51f,  -4.0f,  214f),
        new Vector3(51f,  -4.8f,  196f),
        new Vector3(51f,  -5.4f,  182f),   // tüpün sonu (ileride Oda 4)
    };

    [Header("Işık halkaları")]
    public float tubeRadius = 1.5f;
    public float ringSpacing = 4f;
    public int lightsPerRing = 8;
    public float lightSize = 0.16f;
    public Material ringMaterial;    // M_GlowCyan
    public Material mouthMaterial;   // M_HazardOrange (giriş ve çıkış halkası)

    [ContextMenu("Tüpü Oluştur")]
    public void Build()
    {
        SplineContainer container = GetComponent<SplineContainer>();
        Spline spline = container.Spline;
        spline.Clear();
        foreach (Vector3 p in points)
            spline.Add(new BezierKnot(transform.InverseTransformPoint(p)), TangentMode.AutoSmooth);

        SplineExtrude extrude = GetComponent<SplineExtrude>();
        if (extrude != null) extrude.Rebuild();

        BuildRings(container);
        Debug.Log("Tüp oluşturuldu. Uzunluk: " + container.CalculateLength().ToString("0") + " m");
    }

    void BuildRings(SplineContainer container)
    {
        Transform old = transform.Find("Rings");
        if (old != null) DestroyImmediate(old.gameObject);
        Transform root = new GameObject("Rings").transform;
        root.SetParent(transform, false);

        float length = container.CalculateLength();
        int count = Mathf.CeilToInt(length / ringSpacing);
        for (int i = 0; i <= count; i++)
        {
            float t = Mathf.Min(1f, i * ringSpacing / length);
            Vector3 center = container.EvaluatePosition(t);
            Vector3 forward = ((Vector3)container.EvaluateTangent(t)).normalized;
            Vector3 right = Vector3.Cross(Vector3.up, forward).normalized;
            Vector3 up = Vector3.Cross(forward, right);
            bool mouth = (i == 0 || i == count);

            for (int k = 0; k < lightsPerRing; k++)
            {
                float a = k * Mathf.PI * 2f / lightsPerRing;
                GameObject s = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                DestroyImmediate(s.GetComponent<Collider>());   // ışıklar çarpışmasın
                s.name = "Light";
                s.transform.SetParent(root, true);
                s.transform.position = center + (right * Mathf.Cos(a) + up * Mathf.Sin(a)) * tubeRadius;
                s.transform.localScale = Vector3.one * (mouth ? lightSize * 1.8f : lightSize);
                Material m = (mouth && mouthMaterial != null) ? mouthMaterial : ringMaterial;
                if (m != null) s.GetComponent<Renderer>().sharedMaterial = m;
            }
        }
    }
}