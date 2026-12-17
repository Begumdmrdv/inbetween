using System.Collections;
using UnityEngine;

// Düşen zemin karosu (Oda 3).
// isSafe işaretliyse karo güvenli yolun parçasıdır ve asla düşmez.
// İşaretli değilse: robot üstüne basınca önce titrer, sonra aşağı düşer.
// Karolar ayrıca yükseklik değiştirebilir (SetHeight) ve topluca çökertilebilir (Collapse).
[RequireComponent(typeof(Rigidbody))]
public class FallingTile : MonoBehaviour
{
    [Tooltip("İşaretliyse bu karo güvenli yoldadır, hiç düşmez.")]
    public bool isSafe = false;

    [Header("Titreme (uyarı)")]
    [Tooltip("Basıldıktan sonra düşmeden önce kaç saniye titresin. 0 = anında düşer.")]
    public float shakeDuration = 0.1f;
    [Tooltip("Titremenin şiddeti (birim).")]
    public float shakeStrength = 0.06f;

    [Header("Düşme")]
    [Tooltip("İşaretliyse robot bastığı AN karo katılığını kaybeder: robot karoyla birlikte aşağı düşer. Titreme sadece görseldir.")]
    public bool dropColliderInstantly = true;
    [Tooltip("Düşmeye başlarken verilen ilk hız (yerçekimini beklemeden hemen aşağı insin).")]
    public float initialDropSpeed = 8f;
    [Tooltip("Düşerken hafifçe dönsün mü?")]
    public bool tumble = true;
    [Tooltip("Düştükten kaç saniye sonra sahneden silinsin.")]
    public float destroyAfter = 4f;

    // Generator tarafından doldurulur (ızgaradaki yeri)
    [HideInInspector] public int row = -1;
    [HideInInspector] public int col = -1;

    public bool HasFallen => triggered;

    private Rigidbody rb;
    private Collider col3d;
    private bool triggered;
    private Coroutine heightRoutine;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        col3d = GetComponent<Collider>();

        // Basılana kadar havada sabit dursun
        rb.isKinematic = true;
        rb.useGravity = false;
        rb.interpolation = RigidbodyInterpolation.Interpolate;
    }

    void OnCollisionEnter(Collision c) { TryTrigger(c); }
    void OnCollisionStay(Collision c)  { TryTrigger(c); }

    void TryTrigger(Collision c)
    {
        if (isSafe || triggered) return;

        // Sadece robot (birleşik ya da bölünmüş) tetikler
        if (c.collider.GetComponentInParent<BlobController>() == null) return;

        // Yandan sürtünme sayılmasın: robot karonun üstünde olmalı
        if (col3d != null && c.collider.bounds.min.y < col3d.bounds.max.y - 0.15f) return;

        Collapse(0f, true);
    }

    // Karoyu titretip düşürür (delay kadar bekledikten sonra). Güvenli karolarda çalışmaz.
    // steppedOn: robot üstüne bastığı için mi çöküyor (2. butondaki toplu çöküşte false)
    public void Collapse(float delay, bool steppedOn = false)
    {
        if (isSafe || triggered) return;
        triggered = true;
        if (heightRoutine != null) StopCoroutine(heightRoutine);
        StartCoroutine(ShakeThenFall(delay, steppedOn));
    }

    IEnumerator ShakeThenFall(float delay, bool steppedOn)
    {
        if (delay > 0f) yield return new WaitForSeconds(delay);

        // Robot bastıysa karo hemen "boşa" çıkar: robot düşmeye başlar, karo da onunla birlikte iner
        if (steppedOn && dropColliderInstantly && col3d != null) col3d.enabled = false;

        Vector3 startPos = transform.position;
        float t = 0f;

        while (t < shakeDuration)
        {
            Vector3 offset = Random.insideUnitSphere * shakeStrength;
            offset.y *= 0.3f; // Daha çok yana titresin
            transform.position = startPos + offset;
            t += Time.deltaTime;
            yield return null;
        }

        transform.position = startPos;

        // Fiziği aç: yerçekimiyle düşsün
        rb.isKinematic = false;
        rb.useGravity = true;
        rb.linearVelocity = Vector3.down * initialDropSpeed;

        if (tumble)
        {
            rb.AddTorque(Random.insideUnitSphere * 2f, ForceMode.VelocityChange);
        }

        Destroy(gameObject, destroyAfter);
    }

    // Karonun üst yüzeyini yerel y = targetTop yüksekliğine yumuşakça taşır.
    public void SetHeight(float targetTop, float duration)
    {
        if (triggered) return;
        if (heightRoutine != null) StopCoroutine(heightRoutine);
        heightRoutine = StartCoroutine(MoveHeight(targetTop, duration));
    }

    IEnumerator MoveHeight(float targetTop, float duration)
    {
        Transform parent = transform.parent;
        float halfThickness = transform.localScale.y * 0.5f;

        Vector3 startLocal = transform.localPosition;
        Vector3 endLocal = new Vector3(startLocal.x, targetTop - halfThickness, startLocal.z);

        float t = 0f;
        while (t < duration)
        {
            yield return new WaitForFixedUpdate();
            t += Time.fixedDeltaTime;
            float f = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(t / duration));
            Vector3 local = Vector3.Lerp(startLocal, endLocal, f);
            // Fizikle uyumlu taşıma: üstündeki robot düzgün kalkar/iner
            rb.MovePosition(parent != null ? parent.TransformPoint(local) : local);
        }

        heightRoutine = null;
    }

    // Karonun üst yüzeyinin dünya konumu (ışık bunun üstünden geçer)
    public Vector3 TopWorldPosition()
    {
        return transform.position + transform.up * (transform.lossyScale.y * 0.5f);
    }
}
