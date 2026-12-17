using UnityEngine;

// SADECE TEST İÇİN: Play'deyken F1, F2, F3 ... tuşlarıyla robot(lar)ı oyundaki noktalara ışınlar.
// Listedeki 1. nokta = F1, 2. nokta = F2 ... (en fazla 12). Mac'te fn + F tuşu.
// Build alınmış oyunda çalışmaz.
public class DevTeleport : MonoBehaviour
{
    [Tooltip("Sırayla: Element 0 = F1, Element 1 = F2 ...")]
    public Transform[] points;

#if UNITY_EDITOR
    void Update()
    {
        if (Time.timeScale == 0f) return;   // Pause / Win / Game Over ekranında çalışmasın

        for (int i = 0; i < points.Length && i < 12; i++)
        {
            // KeyCode.F1 + 1 = F2, KeyCode.F1 + 2 = F3 ...
            if (Input.GetKeyDown(KeyCode.F1 + i))
            {
                Teleport(points[i]);
            }
        }
    }

    void Teleport(Transform target)
    {
        if (target == null) return;

        // Birleşikse 1 robot, bölünmüşse 2 robot var; yan yana ışınla
        GameObject[] blobs = GameObject.FindGameObjectsWithTag("Player");
        for (int i = 0; i < blobs.Length; i++)
        {
            Vector3 offset = new Vector3((i - (blobs.Length - 1) * 0.5f) * 3.5f, 0f, 0f);
            Vector3 pos = target.position + offset;

            Rigidbody rb = blobs[i].GetComponent<Rigidbody>();
            if (rb != null)
            {
                rb.linearVelocity = Vector3.zero;   // düşüş hızını sıfırla
                rb.position = pos;
            }
            blobs[i].transform.position = pos;
        }
        Debug.Log("Işınlandı: " + target.name);
    }
#endif
}
