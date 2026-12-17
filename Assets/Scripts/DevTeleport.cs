using UnityEngine;

//test icin fn tuslariyla isinlanma (1-7) sadece editörde çalışıyor, oyunun build'inde yok
public class DevTeleport : MonoBehaviour
{
    public Transform[] points;   

#if UNITY_EDITOR
    void Update()
    {   //pause win loose durumunda calismiyor. (oyun durmussa)
        if (Time.timeScale == 0f) return; // 0 durmus 1 devam ediyor

        for (int i = 0; i < points.Length && i < 12; i++)
        {
            // KeyCode.F1 + 1 = F2 fn tusu atamasi
            if (Input.GetKeyDown(KeyCode.F1 + i))
                Teleport(points[i]);
        }
    }

    void Teleport(Transform target)
    {
        if (target == null) return;

        // birleşikse 1 robot var, bölünmüşse 2. yan yana koyuyorum (future da degisebilir kucuk robotlara ayri ayri eklenebilir)
        GameObject[] robots = GameObject.FindGameObjectsWithTag("Player");
        for (int i = 0; i < robots.Length; i++)
        {
            Vector3 offset = new Vector3((i - (robots.Length - 1) * 0.5f) * 3.5f, 0f, 0f);
            Vector3 pos = target.position + offset;

            Rigidbody rb = robots[i].GetComponent<Rigidbody>();
            if (rb != null)
            {
                rb.linearVelocity = Vector3.zero;   // düşerken ışınlanırsa düşmeye devam etmesin
                rb.position = pos;
            }
            robots[i].transform.position = pos;
        }
        Debug.Log("Işınlandı: " + target.name);
    }
#endif
}
