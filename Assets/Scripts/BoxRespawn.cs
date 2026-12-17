using UnityEngine;

// kutu mapten duserse asagi dusus gozukuyor sonra yukaridan duserek eski yerine geri geliyor
// not: dropHeight baslangic yuksekligine ekleniyor. toplami camdan az olmali yoksa cama carpar 
[RequireComponent(typeof(Rigidbody))]
public class BoxRespawn : MonoBehaviour
{
    public float fallLimit = -5f;   // asagi dusme siniri 
    public float dropHeight = 6f;   // yukaridan tekrar olusma yuksekligi 

    Rigidbody rb;
    Vector3 startPosition;
    Quaternion startRotation;

    void Start()
    {
        rb = GetComponent<Rigidbody>();

        // oyun basindaki kutunun yeri 
        startPosition = transform.position;
        startRotation = transform.rotation;
    }

    void FixedUpdate()
    {
        if (transform.position.y < fallLimit)
            Respawn();
    }

    void Respawn()
    {
        // hizini sifirla yoksa eski hizdan dusmeye devam eder.
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        rb.position = startPosition + Vector3.up * dropHeight;
        rb.rotation = startRotation;

        Debug.Log(name + " respawned");
    }
}
