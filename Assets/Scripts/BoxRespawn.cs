using UnityEngine;

// Kutu haritadan aşağı düşerse, başladığı yerin biraz yukarısında yeniden belirir
// ve oraya "gökten" düşer. Böylece kutu kaybolup bulmaca kilitlenmez.
[RequireComponent(typeof(Rigidbody))]
public class BoxRespawn : MonoBehaviour
{
    [Tooltip("Kutu bu yüksekliğin altına inerse düşmüş sayılır.")]
    public float fallLimit = -5f;

    [Tooltip("Başlangıç noktasının kaç birim yukarısından tekrar düşsün.")]
    public float dropHeight = 6f;

    private Rigidbody rb;
    private Vector3 startPosition;
    private Quaternion startRotation;

    void Start()
    {
        rb = GetComponent<Rigidbody>();

        // Oyun başladığında kutunun durduğu yeri hatırla
        startPosition = transform.position;
        startRotation = transform.rotation;
    }

    void FixedUpdate()
    {
        if (transform.position.y < fallLimit)
        {
            Respawn();
        }
    }

    void Respawn()
    {
        // Düşüş hızını sıfırla, yoksa yeni yerinde de hızla düşmeye devam eder
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        // Başlangıç noktasının yukarısına taşı
        rb.position = startPosition + Vector3.up * dropHeight;
        rb.rotation = startRotation;

        Debug.Log(name + " düştü, başlangıç noktasına geri geldi.");
    }
}
