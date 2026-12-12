using UnityEngine;

// 3. şahıs kamera:
// - Fare ile robotun etrafında döner, tekerlek ile yakınlaşır/uzaklaşır
// - Arkasına duvar girerse duvarın önüne gelir (duvardan geçmez)
// - Bölünmüşken Tab ile robotlar arasında geçiş yapar, biraz uzaklaşır
[RequireComponent(typeof(Camera))]
public class CameraController : MonoBehaviour
{
    [Header("Fare ile Bakış")]
    public float mouseSensitivity = 3f;
    public bool invertY = false;
    public float minPitch = -5f;          // En aşağı bakış açısı
    public float maxPitch = 70f;          // En yukarıdan bakış açısı
    public float startPitch = 25f;        // Başlangıç açısı

    [Header("Mesafe")]
    public float distance = 10f;          // İstenen mesafe
    public float minDistance = 3f;
    public float maxDistance = 18f;
    public float scrollSpeed = 2f;
    public float pivotHeight = 1.2f;      // Kameranın baktığı nokta: robotun biraz üstü

    [Header("Takip")]
    public float followSmooth = 0.08f;    // Küçük = daha sıkı takip

    [Header("Duvar Çarpışması")]
    public float collisionRadius = 0.3f;
    public float collisionPadding = 0.2f; // Duvardan ne kadar önde dursun
    public float returnSpeed = 6f;        // Duvardan uzaklaşınca geri açılma hızı

    [Header("Kontroller")]
    public KeyCode switchTargetKey = KeyCode.Tab;

    [Header("Zoom (bölünmüşken)")]
    public float defaultFOV = 60f;
    public float zoomOutFOV = 75f;
    public float zoomSpeed = 3f;

    private Transform currentTarget;
    private Transform blobA;
    private Transform blobB;
    private GameManager gameManager;
    private Camera cam;
    private bool followingBlobA = true;

    private float yaw;
    private float pitch;
    private float currentDistance;
    private Vector3 pivot;
    private Vector3 pivotVelocity;
    private bool pivotReady = false;
    private bool cursorReleased = false;  // ESC ile fare serbest bırakıldı mı

    void Start()
    {
        gameManager = FindAnyObjectByType<GameManager>();
        cam = GetComponent<Camera>();
        cam.fieldOfView = defaultFOV;

        yaw = 0f;                 // Başta ileriye (+Z, kapılara doğru) bakar
        pitch = startPitch;
        currentDistance = distance;

        FindTarget();
    }

    void LateUpdate()
    {
        bool paused = Time.timeScale == 0f;   // Win / Game Over ekranı açık

        // ESC: fareyi serbest bırak, sol tık: geri kilitle
        if (Input.GetKeyDown(KeyCode.Escape)) cursorReleased = true;
        if (cursorReleased && Input.GetMouseButtonDown(0)) cursorReleased = false;

        // Sol Alt basılıyken fare görünür olur: sağ üstteki butonlara tıklanabilir
        bool altHeld = Input.GetKey(KeyCode.LeftAlt);
        SetCursorLocked(!paused && !cursorReleased && !altHeld);

        // Takip ettiğimiz robot silindiyse (bölünme/birleşme) yenisini bul
        if (currentTarget == null)
        {
            FindTarget();
            if (currentTarget == null) return;
        }

        if (!paused)
        {
            if (Input.GetKeyDown(switchTargetKey)) SwitchTarget();
            if (!cursorReleased && !altHeld) HandleMouse();
        }

        UpdateCameraPosition();
        AdjustZoom();
    }

    void HandleMouse()
    {
        yaw += Input.GetAxis("Mouse X") * mouseSensitivity;

        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;
        pitch += invertY ? mouseY : -mouseY;
        pitch = Mathf.Clamp(pitch, minPitch, maxPitch);

        distance -= Input.mouseScrollDelta.y * scrollSpeed;
        distance = Mathf.Clamp(distance, minDistance, maxDistance);
    }

    void UpdateCameraPosition()
    {
        // 1) Kameranın etrafında döndüğü nokta: robotun biraz üstü (yumuşak takip)
        Vector3 targetPivot = currentTarget.position + Vector3.up * pivotHeight;
        if (!pivotReady)
        {
            pivot = targetPivot;
            pivotReady = true;
        }
        else
        {
            pivot = Vector3.SmoothDamp(pivot, targetPivot, ref pivotVelocity,
                                       followSmooth, Mathf.Infinity, Time.unscaledDeltaTime);
        }

        // 2) Fareden gelen açıya göre kameranın olması gereken yön
        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0f);
        Vector3 backDir = rotation * Vector3.back;

        // 3) Duvar kontrolü: robottan kameraya doğru bir küre gönder, ilk çarptığı yerde dur
        float allowed = distance;
        RaycastHit[] hits = Physics.SphereCastAll(pivot, collisionRadius, backDir, distance,
                                                  Physics.DefaultRaycastLayers,
                                                  QueryTriggerInteraction.Ignore);
        foreach (RaycastHit h in hits)
        {
            if (h.collider.GetComponentInParent<BlobController>() != null) continue; // robotları sayma
            if (h.distance <= 0f) continue;                                         // başlangıçta içindeyse sayma
            allowed = Mathf.Min(allowed, h.distance - collisionPadding);
        }
        allowed = Mathf.Max(allowed, 0.5f);

        // Duvar yaklaşınca hemen öne gel, uzaklaşınca yavaşça geri açıl
        if (allowed < currentDistance)
            currentDistance = allowed;
        else
            currentDistance = Mathf.MoveTowards(currentDistance, allowed, returnSpeed * Time.unscaledDeltaTime);

        transform.position = pivot + backDir * currentDistance;
        transform.rotation = rotation;
    }

    void FindTarget()
    {
        if (gameManager != null && gameManager.IsSplit())
        {
            GameObject a = GameObject.Find("BlobA");
            GameObject b = GameObject.Find("BlobB");
            if (a != null) blobA = a.transform;
            if (b != null) blobB = b.transform;

            currentTarget = followingBlobA ? blobA : blobB;
        }
        else
        {
            GameObject merged = GameObject.FindGameObjectWithTag("Player");
            if (merged != null)
            {
                currentTarget = merged.transform;
                followingBlobA = true;
            }
        }
    }

    void SwitchTarget()
    {
        if (gameManager != null && gameManager.IsSplit())
        {
            followingBlobA = !followingBlobA;
            if (followingBlobA && blobA != null) currentTarget = blobA;
            else if (!followingBlobA && blobB != null) currentTarget = blobB;
        }
    }

    void AdjustZoom()
    {
        float targetFOV = (gameManager != null && gameManager.IsSplit()) ? zoomOutFOV : defaultFOV;
        cam.fieldOfView = Mathf.Lerp(cam.fieldOfView, targetFOV, Time.unscaledDeltaTime * zoomSpeed);
    }

    void SetCursorLocked(bool locked)
    {
        Cursor.lockState = locked ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !locked;
    }

    void OnDestroy()
    {
        SetCursorLocked(false);   // Menüye dönünce fare görünür olsun
    }
}