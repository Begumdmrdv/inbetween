using UnityEngine;

// Engeli başlangıç noktası ile (başlangıç + moveOffset) arasında git-gel yaptırır.
[RequireComponent(typeof(Rigidbody))]
public class MovingObstacle : MonoBehaviour
{
    [Tooltip("Engelin başlangıç noktasından ne kadar ve hangi yöne gideceği (X = sağ/sol, Y = yukarı/aşağı, Z = ileri/geri)")]
    public Vector3 moveOffset = new Vector3(3f, 0f, 0f);

    [Tooltip("Bir uçtan diğer uca gidiş süresi (saniye). Küçüldükçe hızlanır.")]
    public float travelTime = 2f;

    [Tooltip("Uçlarda yavaşlayıp yumuşak dönsün mü?")]
    public bool smooth = true;

    [Tooltip("Engeller aynı anda hareket etmesin diye zamanlama kaydırması (0-1 arası). 0.5 = diğerinin tam tersi yönde.")]
    [Range(0f, 1f)]
    public float timeOffset = 0f;

    private Rigidbody rb;
    private Vector3 startPos;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.isKinematic = true;   // Yerçekimi ve çarpmalardan etkilenmesin, ama topu itebilsin
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        startPos = transform.position;
    }

    void FixedUpdate()
    {
        float t = Mathf.PingPong(Time.time / Mathf.Max(0.01f, travelTime) + timeOffset * 2f, 1f);
        if (smooth) t = Mathf.SmoothStep(0f, 1f, t);
        rb.MovePosition(startPos + moveOffset * t);
    }

    // Engel seçiliyken Scene ekranında gideceği yolu sarı çizgiyle gösterir
    void OnDrawGizmosSelected()
    {
        Vector3 from = Application.isPlaying ? startPos : transform.position;
        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(from, from + moveOffset);
        Gizmos.DrawWireCube(from + moveOffset, transform.lossyScale);
    }
}
