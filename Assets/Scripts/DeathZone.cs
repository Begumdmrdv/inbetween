using UnityEngine;

// Haritanın altındaki görünmez alan: robot buraya düşerse Game Over
public class DeathZone : MonoBehaviour
{
    public string reason = "You fell into the void";

    void OnTriggerEnter(Collider other)
    {
        Debug.Log("DeathZone'a giren: " + other.name);   // Test için: ne girdiğini yazar

        // Çarpan şey blob mu? (Collider ana objede veya robotun bir alt parçasında olabilir)
        bool isBlob = other.CompareTag("Player")
                      || other.GetComponentInParent<BlobController>() != null;

        if (!isBlob) return;

        GameManager gm = FindAnyObjectByType<GameManager>();
        if (gm != null) gm.GameOver(reason);
    }
}