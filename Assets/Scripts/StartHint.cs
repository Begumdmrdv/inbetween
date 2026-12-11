using UnityEngine;

// Oyun başında ekranda kontrolleri gösteren yazı.
// Belirli bir süre görünür, sonra yavaşça kaybolur.
// Kullanım: Yazının (TextMeshPro) objesine ekle. Script, objeye otomatik CanvasGroup ekler.
[RequireComponent(typeof(CanvasGroup))]
public class StartHint : MonoBehaviour
{
    [Tooltip("Yazı kaç saniye tamamen görünür kalsın.")]
    public float showTime = 6f;
    [Tooltip("Kaybolma süresi (saniye).")]
    public float fadeTime = 1.5f;
    [Tooltip("İşaretliyse oyuncu E'ye (bölünme) basınca yazı hemen kaybolmaya başlar.")]
    public bool hideOnSplitKey = true;

    private CanvasGroup group;
    private float timer;

    void Start()
    {
        //if (Checkpoint.HasCheckpoint) { gameObject.SetActive(false); return; }
        
        group = GetComponent<CanvasGroup>();
        group.alpha = 1f;
        group.interactable = false;
        group.blocksRaycasts = false;
    }

    void Update()
    {
        timer += Time.unscaledDeltaTime;

        if (hideOnSplitKey && Input.GetKeyDown(KeyCode.E) && timer < showTime)
            timer = showTime;

        if (timer > showTime)
        {
            group.alpha = 1f - Mathf.Clamp01((timer - showTime) / Mathf.Max(0.01f, fadeTime));
            if (group.alpha <= 0f) gameObject.SetActive(false);
        }
    }
}
