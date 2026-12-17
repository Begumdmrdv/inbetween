using UnityEngine;

// Oda 3 – 2. buton (karşı taraf): Basılınca sahte karoların hepsi sıra sıra titreyip düşer,
// geriye sadece güvenli yol kalır. Diğer robot rahatça karşıya geçer.
// Tek kullanımlık. PressureButton prefab'ının üstüne eklenebilir (Gate alanını boş bırak).
public class CollapseButton : MonoBehaviour
{
    public TileFloorGenerator floor;

    [Header("Gösterge ışıkları (boşsa 'IndicatorLights' altındakiler kullanılır)")]
    public Renderer[] indicators;
    public Color readyColor = new Color(1f, 0.7f, 0.1f);
    public Color usedColor = new Color(0.2f, 1f, 0.45f);

    private bool used;

    void Start()
    {
        if (floor == null) floor = FindAnyObjectByType<TileFloorGenerator>();

        if (indicators == null || indicators.Length == 0)
        {
            foreach (Transform t in GetComponentsInChildren<Transform>(true))
                if (t.name == "IndicatorLights") { indicators = t.GetComponentsInChildren<Renderer>(); break; }
        }
        SetIndicator(readyColor);
    }

    void OnTriggerEnter(Collider other)
    {
        if (used || other.GetComponentInParent<BlobController>() == null) return;

        used = true;
        if (floor != null) floor.CollapseFakeTiles();
        SetIndicator(usedColor);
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
}
