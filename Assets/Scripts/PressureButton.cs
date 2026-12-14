using UnityEngine;
using System.Collections.Generic;

// Üstüne robot veya kutu basınca Gate objesini gizler (Invert açıksa gösterir).
// Butonun ışıkları durumu gösterir:
//   KIRMIZI = kimse basmıyor
//   YEŞİL   = üstünde robot/kutu var
//   KIRMIZI-SİYAH YANIP SÖNME = inildi, Release Delay süresi doluyor (son 2 sn hızlanır)
public class PressureButton : MonoBehaviour
{
    [Header("References")]
    public GameObject gate;

    [Tooltip("İşaretliyse buton basılınca objeyi gizlemek yerine GÖSTERİR (ör. gizli köprü).")]
    public bool invert = false;

    [Tooltip("İşaretliyse SADECE kutu basabilir, robotlar basamaz.")]
    public bool boxOnly = false;

    [Tooltip("Butondan inildikten sonra kaç saniye daha basılı sayılsın. 0 = hemen bırakır. (ör. kaçış deliği: 5)")]
    public float releaseDelay = 0f;

    [Header("Işık Renkleri")]
    public Color offColor = Color.red;
    public Color onColor = Color.green;

    private readonly HashSet<Collider> pressingColliders = new();
    private float lastPressedTime = -999f;

    // Modeldeki parlayan ışık parçalarının malzemeleri (rengini bunlarla değiştiriyoruz)
    private readonly List<Material> lightMaterials = new();

    // Başka script'ler (ör. ExtendingBridge) butonun durumunu buradan okur
    public bool IsPressed => pressingColliders.Count > 0 || Time.time - lastPressedTime < releaseDelay;

    private void Start()
    {
        // Buton modelindeki ışıkların malzemesinin adı "Cyan". Onları bulup listeye ekliyoruz.
        foreach (Renderer r in GetComponentsInChildren<Renderer>())
        {
            foreach (Material m in r.materials)
            {
                if (m.name.StartsWith("Cyan")) lightMaterials.Add(m);
            }
        }

        UpdateGate();
    }

    private void OnTriggerEnter(Collider other)
    {
        bool isBlob = other.GetComponentInParent<BlobController>() != null;
        bool isBox = other.CompareTag("Box");

        if (isBox || (isBlob && !boxOnly))
        {
            pressingColliders.Add(other);
            UpdateGate();
        }
    }

    private void OnTriggerExit(Collider other)
    {
        pressingColliders.Remove(other);
        UpdateGate();
    }

    private void FixedUpdate()
    {
        // Yok olan / kapanan objeleri (ör. birleşince silinen robot) listeden çıkar
        pressingColliders.RemoveWhere(collider =>
            collider == null ||
            !collider.enabled ||
            !collider.gameObject.activeInHierarchy);

        UpdateGate();
    }

    private void UpdateGate()
    {
        if (pressingColliders.Count > 0) lastPressedTime = Time.time;

        if (gate != null)
        {
            gate.SetActive(invert ? IsPressed : !IsPressed);
        }

        UpdateColor();
    }

    private void UpdateColor()
    {
        Color c;
        if (pressingColliders.Count > 0) c = onColor;     // üstünde biri var
        else if (IsPressed)                               // inildi, süre doluyor: sarı yanıp söner
        {
            float remaining = releaseDelay - (Time.time - lastPressedTime);
            float blinkSpeed = remaining < 2f ? 8f : 3f;  // son 2 saniyede hızlanır
            bool blinkOn = Mathf.Repeat(Time.time * blinkSpeed, 1f) < 0.5f;
            c = blinkOn ? offColor : Color.black;
        }               // inildi, süre doluyor
        else c = offColor;                                // boşta

        foreach (Material m in lightMaterials)
        {
            // Model glTF olarak geldiği için renk adları farklı olabiliyor, ikisini de deniyoruz
            if (m.HasProperty("baseColorFactor")) m.SetColor("baseColorFactor", c);
            if (m.HasProperty("emissiveFactor")) m.SetColor("emissiveFactor", c);
            if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", c);
            if (m.HasProperty("_EmissionColor")) m.SetColor("_EmissionColor", c);
        }
    }
}
