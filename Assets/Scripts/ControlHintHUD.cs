using UnityEngine;

// Ekranın sol altındaki kontrol paneli (eski StartHint yazısının yerine).
// - Oyun başında "Controls" paneli birkaç saniye görünür, sonra yavaşça kaybolur.
// - İlk bölünmede "Split Mode" paneli görünür (yeşil / cyan robotun tuşları).
// - Panel kaybolunca köşede küçük bir "H  Controls" etiketi kalır; H'ye basınca panel tekrar açılır/kapanır.
// - Win / Game Over / Pause sırasında (oyun durduğunda) hepsi gizlenir.
// Kullanım: Boş bir objeye ekle, üç Image'in CanvasGroup'larını sürükle.
public class ControlHintHUD : MonoBehaviour
{
    [Header("Paneller (her birinde CanvasGroup olmalı)")]
    public CanvasGroup mergedPanel;   // HUD_Controls_Merged
    public CanvasGroup splitPanel;    // HUD_Controls_Split
    public CanvasGroup chip;          // HUD_Chip  ("H  Controls")

    [Header("Zamanlama")]
    [Tooltip("Panel kaç saniye açık kalsın.")]
    public float showTime = 8f;
    [Tooltip("Açılma / kapanma süresi (saniye).")]
    public float fadeTime = 0.5f;
    [Tooltip("Paneli tekrar açıp kapatan tuş.")]
    public KeyCode toggleKey = KeyCode.H;
    [Tooltip("Köşedeki küçük etiketin görünürlüğü (0-1).")]
    public float chipAlpha = 0.85f;

    private GameManager gm;
    private CanvasGroup current;      // Şu an gösterilen panel (yoksa null)
    private float timer;
    private bool wasSplit;
    private bool splitShownOnce;

    void Start()
    {
        gm = FindAnyObjectByType<GameManager>();
        Prepare(mergedPanel); Prepare(splitPanel); Prepare(chip);

        // Kayıt noktasından devam ediliyorsa paneli açma, sadece etiket kalsın
        if (!Checkpoint.HasCheckpoint) Show(mergedPanel);
    }

    void Update()
    {
        bool split = gm != null && gm.IsSplit();

        // İlk bölünmede Split Mode panelini göster; panel açıkken bölünüp birleşince doğru panele geç
        if (split != wasSplit)
        {
            wasSplit = split;
            if (split && !splitShownOnce) { splitShownOnce = true; Show(splitPanel); }
            else if (current != null) Show(split ? splitPanel : mergedPanel);
        }

        // H: aç / kapat
        if (Input.GetKeyDown(toggleKey))
        {
            if (current != null && timer < showTime) current = null;
            else Show(split ? splitPanel : mergedPanel);
        }

        timer += Time.unscaledDeltaTime;
        bool paused = Time.timeScale == 0f;          // Win / Game Over ekranı açıkken
        bool panelOn = current != null && timer < showTime && !paused;

        Fade(mergedPanel, panelOn && current == mergedPanel ? 1f : 0f);
        Fade(splitPanel, panelOn && current == splitPanel ? 1f : 0f);
        Fade(chip, !panelOn && !paused ? chipAlpha : 0f);

        if (current != null && timer >= showTime && current.alpha <= 0f) current = null;
    }

    void Show(CanvasGroup panel)
    {
        current = panel;
        timer = 0f;
    }

    void Fade(CanvasGroup g, float target)
    {
        if (g == null) return;
        g.alpha = Mathf.MoveTowards(g.alpha, target, Time.unscaledDeltaTime / Mathf.Max(0.01f, fadeTime));
    }

    void Prepare(CanvasGroup g)
    {
        if (g == null) return;
        g.alpha = 0f;
        g.interactable = false;
        g.blocksRaycasts = false;
    }
}
