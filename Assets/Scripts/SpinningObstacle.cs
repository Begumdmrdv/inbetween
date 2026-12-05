using UnityEngine;

// Objeyi kendi ekseni etrafında sürekli döndürür ve çarptığı robotu/kutuyu iter.
[RequireComponent(typeof(Rigidbody))]
public class SpinningObstacle : MonoBehaviour
{
    [Tooltip("Saniyede kaç derece dönsün. Eksi değer = ters yöne döner.")]
    public float degreesPerSecond = 60f;

    [Tooltip("Hangi eksen etrafında dönsün (0,1,0) = yatay pervane")]
    public Vector3 axis = Vector3.up;

    private Rigidbody rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.isKinematic = true;   // Yerçekimi etkilemesin ama çarptığını itsin
        rb.useGravity = false;
        rb.interpolation = RigidbodyInterpolation.Interpolate;
    }

    void FixedUpdate()
    {
        Quaternion step = Quaternion.AngleAxis(degreesPerSecond * Time.fixedDeltaTime, axis.normalized);
        rb.MoveRotation(rb.rotation * step);
    }
}