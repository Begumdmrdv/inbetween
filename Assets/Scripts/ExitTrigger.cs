using UnityEngine;

// Çıkış kapısının hemen arkasındaki alan: birleşik robot girince oyun kazanılır
public class ExitTrigger : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        if (other.GetComponentInParent<BlobController>() == null) return;

        GameManager gm = FindAnyObjectByType<GameManager>();
        if (gm == null) return;
        if (gm.IsSplit()) return;      // Sadece birleşik robot kazanır (orijinaldeki gibi)

        gm.WinLevel();
    }
}