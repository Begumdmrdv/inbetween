using UnityEngine;

// checkpoint mantigi her checkpointin bir orderi var . ilerledikce order artiyor olunce buyuk numaradan doguyorsun.
// collider yok, kutu sadece scene ekranında camgöbeği çerçeve olarak görünüyor
public class Checkpoint : MonoBehaviour
{
    public Vector3 size = new Vector3(10f, 6f, 4f);   
    public Transform respawnPoint;                      // bossa bu konumda dogar 
    public int order = 1;

    // static = sahne baştan yüklenince bile unutulmuyor (ölünce sahne yeniden yükleniyor)
    public static bool HasCheckpoint;
    public static Vector3 SavedPosition;
    static int savedOrder = -1;

    // editörde her play'de sıfırla, projede static'ler kendiliğinden sıfırlanmıyor
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetOnPlay() { Clear(); }

    // ana menü ve retry çağırıyor: en baştan başla
    public static void Clear()
    {
        HasCheckpoint = false;
        savedOrder = -1;
    }

    // gamemanager robotu doğururken soruyor: checkpoint varsa orası, yoksa başlangıc
    public static Vector3 GetSpawn(Vector3 defaultPosition)
    {
        if (HasCheckpoint) return SavedPosition;
        return defaultPosition;
    }

    void Update()
    {
        if (order <= savedOrder) return;   // bu ya da daha ilerisi zaten alınmıs

        Bounds area = new Bounds(transform.position, size);
        foreach (BlobController robot in FindObjectsByType<BlobController>())
        {
            if (area.Contains(robot.transform.position))
            {
                HasCheckpoint = true;
                SavedPosition = respawnPoint != null ? respawnPoint.position : transform.position;
                savedOrder = order;
                Debug.Log("Checkpoint alındı: " + name);
                return;
            }
        }
    }

    // scene ekranında alanı çiz (oyunda görünmüyor)
    void OnDrawGizmos()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireCube(transform.position, size);
    }
}
