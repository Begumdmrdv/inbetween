using System.Collections.Generic;
using UnityEngine;

// Odaya özel hareket ayarları.
// Robot (birleşik ya da bölünmüş) bu kutunun içindeyken hızı, zıplaması ve yerçekimi değişir;
// kutudan çıkınca eski değerlerine döner. Her odaya bir tane konabilir.
// Collider kullanmaz (NoSplitTimerZone gibi): kutu Scene ekranında mavi çerçeveyle görünür.
public class RoomPhysicsZone : MonoBehaviour
{
    [Tooltip("Alanın boyutu (objenin pozisyonu merkezdir).")]
    public Vector3 size = new Vector3(40f, 30f, 50f);

    [Header("Çarpanlar (1 = değişiklik yok)")]
    [Tooltip("Yürüme hızı çarpanı. 0.8 = %20 daha yavaş.")]
    public float moveSpeedMultiplier = 1f;
    [Tooltip("Zıplama gücü çarpanı.")]
    public float jumpMultiplier = 1f;
    [Tooltip("Yerçekimi çarpanı. 0.5 = ay gibi süzülür, 1.5 = daha ağır düşer. Odadaki TÜM fizik nesnelerini etkiler.")]
    public float gravityMultiplier = 1f;

    // Her robotun alana girmeden önceki değerleri
    private readonly Dictionary<BlobController, Vector2> originals = new Dictionary<BlobController, Vector2>();

    private static Vector3 defaultGravity;
    private static bool defaultGravitySaved;
    private static RoomPhysicsZone gravityOwner;

    void Awake()
    {
        if (!defaultGravitySaved)
        {
            defaultGravity = Physics.gravity;
            defaultGravitySaved = true;
        }
    }

    void Update()
    {
        Bounds bounds = new Bounds(transform.position, size);
        bool anyInside = false;

        foreach (BlobController blob in FindObjectsByType<BlobController>())
        {
            bool inside = bounds.Contains(blob.transform.position);
            bool tracked = originals.ContainsKey(blob);

            if (inside) anyInside = true;

            if (inside && !tracked)
            {
                originals[blob] = new Vector2(blob.moveSpeed, blob.jumpForce);
                blob.moveSpeed *= moveSpeedMultiplier;
                blob.jumpForce *= jumpMultiplier;
            }
            else if (!inside && tracked)
            {
                Vector2 o = originals[blob];
                blob.moveSpeed = o.x;
                blob.jumpForce = o.y;
                originals.Remove(blob);
            }
        }

        // Bölünme/birleşmede silinen robotları listeden at
        var dead = new List<BlobController>();
        foreach (var kv in originals) if (kv.Key == null) dead.Add(kv.Key);
        foreach (var d in dead) originals.Remove(d);

        // Yerçekimi: içeride robot varken bu alanın ayarı geçerli
        if (anyInside && !Mathf.Approximately(gravityMultiplier, 1f))
        {
            Physics.gravity = defaultGravity * gravityMultiplier;
            gravityOwner = this;
        }
        else if (gravityOwner == this)
        {
            Physics.gravity = defaultGravity;
            gravityOwner = null;
        }
    }

    void OnDisable()
    {
        if (gravityOwner == this)
        {
            Physics.gravity = defaultGravity;
            gravityOwner = null;
        }
    }

    void OnDrawGizmos()
    {
        Gizmos.color = new Color(0.3f, 0.6f, 1f, 0.6f);
        Gizmos.DrawWireCube(transform.position, size);
    }
}
