using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    [Header("References")]
    public GameObject blobPrefab;
    public Transform spawnPoint;
    public TMP_Text splitTimerText;
    public GameObject splitTimerPanel;

    [Header("Split Settings")]
    public float splitTimer = 30f;
    [Tooltip("İşaretliyse süre dolunca Game Over olur. İşaretsizse robotlar başlangıç noktasına dönüp birleşir.")]
    public bool timerCausesGameOver = false;
    public float mergeDistance = 3.0f;
    public KeyCode splitKey = KeyCode.E;

    [Header("Movement Settings")]
    public float moveSpeed = 3.5f;
    public float splitJumpForce = 9f;
    public float mergedJumpForce = 3f;

    [Header("Merge Visual Feedback")]
    public bool showMergeMessages = true;

    private GameObject blobA;
    private GameObject blobB;
    private bool isSplit = false;
    private float currentSplitTimer;
    private bool hasShownCloseMessage = false;
    private Vector3 splitStartPosition;
    private Vector3 originalTimerScale;
    private AudioSource timerAudio;
    private int lastPlayedSecond = -1;
    private bool timerActive = true;   // ODA 2: Sayaçsız bölgede bölününce false olur

    void Start()
    {
        timerAudio = GetComponent<AudioSource>();
        if (splitTimerText != null)
        {
            originalTimerScale = splitTimerText.rectTransform.localScale;
            splitTimerText.gameObject.SetActive(false);
        }
        
        if (splitTimerPanel != null)
        {
            splitTimerPanel.SetActive(false);
        }
        
        if (blobPrefab != null && spawnPoint != null)
        {
            GameObject initialBlob = Instantiate(blobPrefab, Checkpoint.GetSpawn(spawnPoint.position), Quaternion.identity);
            initialBlob.name = "Blob";
            SetupController(initialBlob, KeyCode.A, KeyCode.D, KeyCode.W, KeyCode.S, KeyCode.Space, mergedJumpForce);

            Debug.Log("Blob spawned! WASD to move, SPACE to jump, E to split");
        }
        else
        {
            Debug.LogError("Blob Prefab or Spawn Point not assigned!");
        }
    }

    void Update()
    {
        if (Time.timeScale == 0f) return;   // oyun durmuşsa (Pause / Win / Game Over) tuşları dinleme
        if (Time.timeScale == 0f) return;   // Oyun durmuşsa (Win/Game Over) hiçbir şey yapma
        if (Input.GetKeyDown(splitKey) && !isSplit)
        {
            SplitBlob();
        }

        if (isSplit)
        {
            if (timerActive) currentSplitTimer -= Time.deltaTime;   // ODA 2: sayaçsız bölgede süre akmaz
            if (timerActive && splitTimerText != null)
            {
                float timeLeft = Mathf.Max(0f, currentSplitTimer);

                splitTimerText.text = Mathf.CeilToInt(timeLeft).ToString();
                
                int currentSecond = Mathf.CeilToInt(timeLeft);

                if (currentSecond <= 5 &&
                    currentSecond > 0 &&
                    currentSecond != lastPlayedSecond)
                {
                    if (timerAudio != null)
                    {
                        timerAudio.Play();
                    }

                    lastPlayedSecond = currentSecond;
                }

                if (timeLeft <= 5f)
                {
                    splitTimerText.color = Color.red;

                    float pulse = 1f + Mathf.Sin(Time.time * 6f) * 0.08f;
                    splitTimerText.rectTransform.localScale = originalTimerScale * pulse;
                }
                else
                {
                    splitTimerText.color = Color.white;
                    splitTimerText.rectTransform.localScale = originalTimerScale;
                }
            }
            if (splitTimerPanel != null)
            {
                splitTimerPanel.SetActive(timerActive);   // ODA 2: sayaçsız bölgede panel gizli
            }

            if (blobA == null || blobB == null)
            {
                Debug.LogWarning("One blob was destroyed! Resetting split state.");
                isSplit = false;
                hasShownCloseMessage = false;
                return;
            }
            
            if (timerActive && currentSplitTimer <= 0f)   // ODA 2
            {
                if (timerCausesGameOver)
                {
                    GameOver("You ran out of time");
                    return;
                }
                blobA.transform.position = splitStartPosition;
                blobB.transform.position = splitStartPosition;

                MergeBlobs();
                return;
            }

            float distance = Vector3.Distance(blobA.transform.position, blobB.transform.position);

            if (showMergeMessages && distance < mergeDistance * 1.5f && distance >= mergeDistance)
            {
                if (!hasShownCloseMessage)
                {
                    Debug.Log("Blobs getting close! Distance: " + distance.ToString("F1"));
                    hasShownCloseMessage = true;
                }
            }

            if (distance >= mergeDistance * 1.5f)
            {
                hasShownCloseMessage = false;
            }

            if (distance < mergeDistance &&
                !IsMergeBlocked() &&
                CanMergeSafely())
            {
                MergeBlobs();
            }
        }
    }

    void SplitBlob()
    {
        GameObject originalBlob = GameObject.FindGameObjectWithTag("Player");
        if (originalBlob == null)
        {
            Debug.LogError("No blob found with Player tag!");
            return;
        }

        Vector3 pos = originalBlob.transform.position;
        splitStartPosition = pos;
        Destroy(originalBlob);

        // Blob A: yeşil, WASD + Space
        blobA = Instantiate(blobPrefab, pos + Vector3.left * 2.5f, Quaternion.identity);
        blobA.name = "BlobA";
        blobA.transform.localScale = Vector3.one * 0.7f;
        SetupController(blobA, KeyCode.A, KeyCode.D, KeyCode.W, KeyCode.S, KeyCode.Space, splitJumpForce);
        SetBlobColor(blobA, Color.green);

        // Blob B: mavi, ok tuşları + Sağ Shift
        blobB = Instantiate(blobPrefab, pos + Vector3.right * 2.5f, Quaternion.identity);
        blobB.name = "BlobB";
        blobB.transform.localScale = Vector3.one * 0.7f;
        SetupController(blobB, KeyCode.LeftArrow, KeyCode.RightArrow, KeyCode.UpArrow, KeyCode.DownArrow, KeyCode.RightShift, splitJumpForce);
        SetBlobColor(blobB, Color.cyan);

        isSplit = true;

        // ODA 2: Bölünme sayaçsız bir bölgede (NoSplitTimerZone) olduysa sayaç çalışmaz
        timerActive = !NoSplitTimerZone.Contains(pos);

        if (splitTimerText != null)
        {
            splitTimerText.gameObject.SetActive(timerActive);
        }
        currentSplitTimer = splitTimer;
        lastPlayedSecond = -1;
        hasShownCloseMessage = false;

        Debug.Log("BLOB SPLIT! Green: WASD + Space | Cyan: Arrows + Right Shift");
    }

    void MergeBlobs()
    {
        if (blobA == null || blobB == null)
        {
            isSplit = false;
            hasShownCloseMessage = false;
            return;
        }

        Vector3 midPoint = (blobA.transform.position + blobB.transform.position) / 2f;

        Destroy(blobA);
        Destroy(blobB);

        GameObject mergedBlob = Instantiate(blobPrefab, midPoint, Quaternion.identity);
        mergedBlob.name = "Blob";
        mergedBlob.transform.localScale = Vector3.one;
        SetupController(mergedBlob, KeyCode.A, KeyCode.D, KeyCode.W, KeyCode.S, KeyCode.Space, mergedJumpForce);
        //SetBlobColor(mergedBlob, Color.green);

        isSplit = false;
        if (splitTimerText != null)
        {
            splitTimerText.gameObject.SetActive(false);
        }
        
        if (splitTimerPanel != null)
        {
            splitTimerPanel.SetActive(false);
        }
        
        hasShownCloseMessage = false;

        Debug.Log("BLOBS MERGED! Press E to split again.");
    }
    
    //Checks that if  we have an obstacle between two blobs
    private bool IsMergeBlocked()
    {
        Vector3 start = blobA.transform.position;
        Vector3 end = blobB.transform.position;

        Vector3 direction = end - start;
        float distance = direction.magnitude;

        if (distance <= 0.001f)
            return false;

        RaycastHit[] hits = Physics.RaycastAll(
            start,
            direction.normalized,
            distance,
            Physics.DefaultRaycastLayers,
            QueryTriggerInteraction.Ignore
        );

        foreach (RaycastHit hit in hits)
        {
            if (hit.collider.GetComponentInParent<BlobController>() != null)
                continue;

            return true;
        }

        return false;
    }
    
    //Checks that if the big one blob (the gray one) have enogh area for merge
    private bool CanMergeSafely()
    {
        SphereCollider sphere = blobPrefab.GetComponent<SphereCollider>();

        if (sphere == null)
            return false;

        Vector3 midPoint =
            (blobA.transform.position + blobB.transform.position) / 2f;

        float radius = sphere.radius;

        Vector3 center = midPoint + sphere.center;

        Collider[] overlaps = Physics.OverlapSphere(
            center,
            radius,
            Physics.DefaultRaycastLayers,
            QueryTriggerInteraction.Ignore
        );

        foreach (Collider col in overlaps)
        {
            if (col.GetComponentInParent<BlobController>() != null)
                continue;

            if (col.gameObject.name == "Ground" || col.gameObject.layer == LayerMask.NameToLayer("Ground"))

                continue;

            return false;
        }

        return true;
    }

    // Bir blob'a tuşlarını, hızını ve zıplama gücünü verir
    void SetupController(GameObject blob, KeyCode left, KeyCode right, KeyCode forward, KeyCode back, KeyCode jump, float jumpForce)
    {
        BlobController c = blob.GetComponent<BlobController>();
        if (c == null) return;

        c.leftKey = left;
        c.rightKey = right;
        c.forwardKey = forward;
        c.backKey = back;
        c.jumpKey = jump;
        c.moveSpeed = moveSpeed;
        c.pushSpeedMultiplier = blob.transform.localScale.x < 1f ? 0.75f : 1f;
        c.jumpForce = jumpForce;
    }

    // Robotun gövdesini verilen renge doğru boyar (orijinal doku korunur).
    // Göz ve vizör materyallerine dokunmaz.
    [Header("Split Colors")]
    [Range(0f, 1f)]
    [Tooltip("Rengin ne kadar güçlü olacağı. 0 = orijinal, 1 = tamamen o renk")]
    public float colorStrength = 0.6f;

    void SetBlobColor(GameObject blob, Color color)
    {
        Renderer[] renderers = blob.GetComponentsInChildren<Renderer>();
        foreach (Renderer r in renderers)
        {
            Material[] mats = r.materials;   // her parçanın materyallerinin kopyası
            foreach (Material m in mats)
            {
                string n = m.name.ToLower();
                if (n.Contains("eye") || n.Contains("visor")) continue;   // göz ve vizör kalsın

                string prop = m.HasProperty("_BaseColor") ? "_BaseColor" : "_Color";
                if (!m.HasProperty(prop)) continue;

                Color original = m.GetColor(prop);
                Color tinted = Color.Lerp(original, color, colorStrength);
                tinted.a = original.a;
                m.SetColor(prop, tinted);
            }
            r.materials = mats;
        }
    }

    public bool IsSplit()
    {
        return isSplit;
    }

    public void WinLevel()
    {
        Debug.Log("LEVEL COMPLETE!");

        if (UIManager.Instance != null)
        {
            UIManager.Instance.ShowWin();       // Win ekranını aç
        }
        else
        {
            Invoke("ReloadScene", 2f);          // UIManager yoksa eski davranış
        }
    }

    [Header("Respawn")]
    [Tooltip("İşaretliyse düşünce Game Over ekranı çıkmaz, kısa süre sonra son checkpoint'te doğar.")]
    public bool autoRespawn = true;
    public float respawnDelay = 1f;
    private bool respawning;
    
    public static int lives = 3;

    public void GameOver(string reason)
    {
        Debug.Log("GAME OVER: " + reason);

        // Prevent losing multiple lives at once
        if (respawning) return;

        respawning = true;

        // Lose one life
        lives = lives - 1;

        Debug.Log("Remaining lives: " + lives);

        // Respawn if the player has lives left
        if (lives > 0)
        {
            Invoke("ReloadScene", respawnDelay);
            return;
        }


        if (UIManager.Instance != null)
        {
            UIManager.Instance.ShowGameOver(reason);
        }
        else
        {
            Invoke("ReloadScene", 2f);
        }
    }

    void ReloadScene()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}