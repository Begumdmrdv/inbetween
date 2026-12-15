using UnityEngine;

// SADECE TEST İÇİN: Play'deyken F6 / F7 / F8 /F9 ile robot(lar)ı ilgili noktaya ışınlar.
// Build alınmış oyunda çalışmaz.
public class DevTeleport : MonoBehaviour
{
    [Header("F5 / F6 / F7 / F8 ile ışınlanılacak noktalar")]
    public Transform pointF5;
    public Transform pointF6;
    public Transform pointF7;
    public Transform pointF8;
    public Transform pointF12;

#if UNITY_EDITOR
    void Update()
    {
        if (Time.timeScale == 0f) return;   // Win / Game Over ekranında çalışmasın
        if (Input.GetKeyDown(KeyCode.F5)) Teleport(pointF5);
        if (Input.GetKeyDown(KeyCode.F6)) Teleport(pointF6);
        if (Input.GetKeyDown(KeyCode.F7)) Teleport(pointF7);
        if (Input.GetKeyDown(KeyCode.F8)) Teleport(pointF8);
        if (Input.GetKeyDown(KeyCode.F9)) Teleport(pointF12);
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
                rb.linearVelocity = Vector3.zero;
                rb.position = pos;
            }
            blobs[i].transform.position = pos;
        }
        Debug.Log("Işınlandı: " + target.name);
    }
#endif
}