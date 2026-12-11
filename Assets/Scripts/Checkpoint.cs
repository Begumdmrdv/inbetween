using UnityEngine;

// Checkpoint: Robot bu kutunun içine girince kayıt noktası olur.
// Ölünce (Retry / sahne yeniden yüklenince) robot en son checkpoint'te doğar.
// Ana menüden "Play" deyince checkpoint sıfırlanır (MainMenu'de Checkpoint.Clear() çağrılır).
// Collider kullanmaz (NoSplitTimerZone gibi): kutu Scene ekranında camgöbeği çerçeveyle görünür.
public class Checkpoint : MonoBehaviour
{
    [Tooltip("Tetikleme alanının boyutu (objenin pozisyonu merkezdir).")]
    public Vector3 size = new Vector3(10f, 6f, 4f);

    [Tooltip("Robotun doğacağı nokta. Boş bırakılırsa bu objenin pozisyonu kullanılır.")]
    public Transform respawnPoint;

    [Tooltip("Sıra numarası: Oda 2 = 1, Oda 3 = 2... Geri dönen oyuncu eski checkpoint'i tekrar almasın diye.")]
    public int order = 1;

    // Sahne yeniden yüklenince de korunur (static)
    public static bool HasCheckpoint { get; private set; }
    public static Vector3 SavedPosition { get; private set; }
    private static int savedOrder = -1;

    // Editörde Play'e her basışta temiz başlasın
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetOnPlay() { Clear(); }

    public static void Clear()
    {
        HasCheckpoint = false;
        SavedPosition = Vector3.zero;
        savedOrder = -1;
    }

    // GameManager robotu doğururken bunu kullanır
    public static Vector3 GetSpawn(Vector3 defaultPosition)
    {
        return HasCheckpoint ? SavedPosition : defaultPosition;
    }

    void Update()
    {
        if (order <= savedOrder) return;   // Bu checkpoint ya da daha ilerisi zaten alındı

        Bounds b = new Bounds(transform.position, size);
        foreach (BlobController blob in FindObjectsByType<BlobController>())
        {
            if (!b.Contains(blob.transform.position)) continue;

            HasCheckpoint = true;
            SavedPosition = respawnPoint != null ? respawnPoint.position : transform.position;
            savedOrder = order;
            Debug.Log($"Checkpoint alındı: {name}");
            break;
        }
    }

    void OnDrawGizmos()
    {
        Gizmos.color = new Color(0.2f, 0.9f, 1f, 0.7f);
        Gizmos.DrawWireCube(transform.position, size);
        Vector3 p = respawnPoint != null ? respawnPoint.position : transform.position;
        Gizmos.DrawSphere(p, 0.3f);
    }
}
