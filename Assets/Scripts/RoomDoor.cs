using UnityEngine;

// Yaklaşınca yana kayarak açılan kapı.
// Kilitlenebilir, "sadece birleşik robot" şartı konabilir, üstteki ışıkla durumunu gösterir.
public class RoomDoor : MonoBehaviour
{
    [Header("Parçalar")]
    public Transform panel;              // Kayan kapı paneli
    public BoxCollider detectionZone;    // Kapının iki yanındaki algılama alanı (Is Trigger)
    public Renderer statusLight;         // Kapının üstündeki durum ışığı

    [Header("Açılma")]
    public Vector3 openOffset = new Vector3(4.2f, 0f, 0f);   // Panel duvarın içine kayar
    public float speed = 6f;

    [Header("Kurallar")]
    [Tooltip("İşaretliyse kapı açılmaz. Bulmaca çözülünce Unlock() çağrılır.")]
    public bool locked = false;
    [Tooltip("İsteğe bağlı: Bu obje AKTİFKEN kapı kilitli sayılır. PressureButton'ın Gate kutusuna verilirse butona basılınca kilit açılır.")]
    public GameObject lockObject;
    [Tooltip("İşaretliyse sadece birleşik robot geçebilir.")]
    public bool requireMerged = true;
    [Tooltip("İşaretliyse: kilit (buton) bir kere açılınca kapı kalıcı olarak kilitsiz kalır.")]
    public bool stayUnlocked = false;

    [Header("Işık Renkleri")]
    public Color lockedColor = new Color(1f, 0.15f, 0.25f);    // Kırmızı: kilitli
    public Color needMergeColor = new Color(1f, 0.7f, 0.1f);   // Sarı: önce birleş
    public Color readyColor = new Color(0.2f, 1f, 0.45f);      // Yeşil: geçebilirsin

    private Vector3 closedPos;
    private Vector3 openPos;
    private GameManager gm;
    private Material lightMat;

    void Start()
    {
        gm = FindAnyObjectByType<GameManager>();

        if (panel != null)
        {
            closedPos = panel.localPosition;
            openPos = closedPos + openOffset;
        }

        if (statusLight != null)
        {
            lightMat = statusLight.material;
            lightMat.EnableKeyword("_EMISSION");
        }
    }

    void Update()
    {

        // Buton bir kere basıldıysa ve "açık kalsın" seçiliyse kilidi kalıcı olarak kaldır
        if (stayUnlocked && lockObject != null && !lockObject.activeInHierarchy)
        {
            lockObject = null;
            locked = false;
        }

        bool isLocked = IsLocked();
        bool needsMerge = requireMerged && gm != null && gm.IsSplit();
        bool blobNearby = IsBlobNearby();
        bool panelIsOpen = panel != null && Vector3.Distance(panel.localPosition, closedPos) > 0.05f;

        // Kilitli değil + birleşik + yakında robot var => açıl.
        // Kapı zaten açıksa ve yakında hâlâ robot varsa kapanmaz (robotu sıkıştırmasın).
        bool shouldOpen = blobNearby && ((!isLocked && !needsMerge) || panelIsOpen);

        if (panel != null)
        {
            Vector3 target = shouldOpen ? openPos : closedPos;
            panel.localPosition = Vector3.MoveTowards(panel.localPosition, target, speed * Time.deltaTime);
        }

        if (lightMat != null)
        {
            Color c = isLocked ? lockedColor : (needsMerge ? needMergeColor : readyColor);
            lightMat.SetColor("_BaseColor", c);
            lightMat.SetColor("_EmissionColor", c * 3f);
        }
    }



    bool IsLocked()
    {
        return locked || (lockObject != null && lockObject.activeInHierarchy);
    }

    bool IsBlobNearby()
    {
        if (detectionZone == null) return false;

        Bounds b = detectionZone.bounds;
        Collider[] hits = Physics.OverlapBox(b.center, b.extents, Quaternion.identity,
                                             Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
        foreach (Collider h in hits)
        {
            if (h.GetComponentInParent<BlobController>() != null) return true;
        }
        return false;
    }

    // Bulmaca script'leri bunları çağırabilir
    public void Unlock() { locked = false; }
    public void Lock()   { locked = true; }
}