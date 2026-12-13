using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

// Oyun içi menü:
// - Sağ üstte Durdur (II) ve Ses (hoparlör) butonları
// - ESC veya P ile ya da Durdur butonuyla açılan Pause menüsü:
//   Resume / Restart / Settings / Main Menu / Quit
// - Settings: Ses seviyesi, fare hassasiyeti, kamerayı ters çevir, tam ekran
// - Ayarlar PlayerPrefs ile kaydedilir, oyun kapanıp açılınca hatırlanır.
// Kullanım: Boş bir objeye ekle, alanlara Hierarchy'den sürükle. Butonların OnClick'ini doldurmaya gerek yok.
public class PauseMenu : MonoBehaviour
{
    [Header("Sağ üst butonlar")]
    public Button pauseButton;
    public Button soundButton;
    public Image soundIcon;            // Ses butonunun Image'i
    public Sprite soundOnSprite;       // Icon_Sound_On
    public Sprite soundOffSprite;      // Icon_Sound_Off

    [Header("Pause menüsü")]
    public GameObject pauseOverlay;    // Karartma + Pause paneli + Settings paneli hepsi bunun içinde
    public GameObject pausePanel;
    public Button resumeButton;
    public Button restartButton;
    public Button settingsButton;
    public Button mainMenuButton;
    public Button quitButton;

    [Header("Settings")]
    public GameObject settingsPanel;
    public Slider volumeSlider;        // 0 - 1
    public Slider sensitivitySlider;   // 0.5 - 8
    public Toggle invertYToggle;
    public Toggle fullscreenToggle;
    public Button backButton;

    [Header("Tuşlar")]
    public KeyCode pauseKey = KeyCode.Escape;
    public KeyCode altPauseKey = KeyCode.P;

    [Header("Sahne")]
    public string mainMenuSceneName = "StartMenu";

    private bool isPaused;
    private bool muted;
    private float lastVolume = 1f;     // Ses 0'a çekilince, butonla geri açarken kullanılacak seviye
    private CameraController cam;

    void Start()
    {
        cam = FindAnyObjectByType<CameraController>();

        // Kayıtlı ayarları yükle
        muted = PlayerPrefs.GetInt("muted", 0) == 1;
        float vol = PlayerPrefs.GetFloat("volume", 1f);
        float sens = PlayerPrefs.GetFloat("sensitivity", cam != null ? cam.mouseSensitivity : 3f);
        bool invert = PlayerPrefs.GetInt("invertY", 0) == 1;

        if (volumeSlider != null) { volumeSlider.minValue = 0f; volumeSlider.maxValue = 1f; volumeSlider.SetValueWithoutNotify(vol); volumeSlider.onValueChanged.AddListener(OnVolume); }
        if (sensitivitySlider != null) { sensitivitySlider.minValue = 0.5f; sensitivitySlider.maxValue = 8f; sensitivitySlider.SetValueWithoutNotify(sens); sensitivitySlider.onValueChanged.AddListener(OnSensitivity); }
        if (invertYToggle != null) { invertYToggle.SetIsOnWithoutNotify(invert); invertYToggle.onValueChanged.AddListener(OnInvertY); }
        if (fullscreenToggle != null) { fullscreenToggle.SetIsOnWithoutNotify(Screen.fullScreen); fullscreenToggle.onValueChanged.AddListener(OnFullscreen); }

        if (cam != null) { cam.mouseSensitivity = sens; cam.invertY = invert; }
        ApplyVolume();

        // Butonları koda bağla (Inspector'da OnClick doldurmaya gerek yok)
        Bind(pauseButton, TogglePause);
        Bind(soundButton, ToggleMute);
        Bind(resumeButton, Resume);
        Bind(restartButton, Restart);
        Bind(settingsButton, OpenSettings);
        Bind(mainMenuButton, GoToMainMenu);
        Bind(quitButton, QuitGame);
        Bind(backButton, CloseSettings);

        if (pauseOverlay != null) pauseOverlay.SetActive(false);
    }

    void Update()
    {
        if (Input.GetKeyDown(pauseKey) || Input.GetKeyDown(altPauseKey))
        {
            if (isPaused && settingsPanel != null && settingsPanel.activeSelf) CloseSettings();   // Ayarlardaysa önce geri dön
            else TogglePause();
        }
        if (Input.GetKeyDown(KeyCode.M)) ToggleMute();   // M: sesi aç/kapa kısayolu

        // Win / Game Over ekranı açıkken sağ üst butonları gizle
        bool endScreen = EndScreenOpen();
        if (pauseButton != null) pauseButton.gameObject.SetActive(!endScreen);
        if (soundButton != null) soundButton.gameObject.SetActive(!endScreen);
    }

    // ---------- Pause ----------
    public void TogglePause()
    {
        if (isPaused) Resume();
        else Pause();
    }

    public void Pause()
    {
        if (EndScreenOpen()) return;          // Win / Game Over açıkken menü açılmasın
        isPaused = true;
        Time.timeScale = 0f;                  // Oyun durur, kamera fareyi serbest bırakır
        if (pauseOverlay != null) pauseOverlay.SetActive(true);
        if (pausePanel != null) pausePanel.SetActive(true);
        if (settingsPanel != null) settingsPanel.SetActive(false);
    }

    public void Resume()
    {
        isPaused = false;
        Time.timeScale = 1f;
        if (pauseOverlay != null) pauseOverlay.SetActive(false);
    }

    public void Restart()
    {
        // Son kayıt noktasından başlar (kayıt noktası yoksa bölüm başından)
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void GoToMainMenu()
    {
        Time.timeScale = 1f;
        GameManager.lives = 3;
        Checkpoint.Clear();                   // Menüden yeni oyun başlayınca en baştan başlasın
        SceneManager.LoadScene(mainMenuSceneName);
    }

    public void QuitGame()
    {
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }

    // ---------- Settings ----------
    public void OpenSettings()
    {
        if (pausePanel != null) pausePanel.SetActive(false);
        if (settingsPanel != null) settingsPanel.SetActive(true);
    }

    public void CloseSettings()
    {
        if (settingsPanel != null) settingsPanel.SetActive(false);
        if (pausePanel != null) pausePanel.SetActive(true);
        PlayerPrefs.Save();
    }

    void OnVolume(float v)
    {
        PlayerPrefs.SetFloat("volume", v);
        if (v > 0.001f)
        {
            lastVolume = v;
            if (muted) { muted = false; PlayerPrefs.SetInt("muted", 0); }
        }
        ApplyVolume();
    }

    void OnSensitivity(float v)
    {
        PlayerPrefs.SetFloat("sensitivity", v);
        if (cam != null) cam.mouseSensitivity = v;
    }

    void OnInvertY(bool on)
    {
        PlayerPrefs.SetInt("invertY", on ? 1 : 0);
        if (cam != null) cam.invertY = on;
    }

    void OnFullscreen(bool on)
    {
        Screen.fullScreen = on;               // Editörde etkisi yok, build'de çalışır
    }

    // ---------- Ses ----------
    public void ToggleMute()
    {
        // Ses slider'dan 0'a çekilmişse butona basınca sesi geri aç
        if (CurrentVolume() <= 0.001f)
        {
            muted = false;
            float back = lastVolume > 0.001f ? lastVolume : 0.8f;
            if (volumeSlider != null) volumeSlider.SetValueWithoutNotify(back);
            PlayerPrefs.SetFloat("volume", back);
        }
        else
        {
            muted = !muted;
        }
        PlayerPrefs.SetInt("muted", muted ? 1 : 0);
        ApplyVolume();
    }

    float CurrentVolume()
    {
        return volumeSlider != null ? volumeSlider.value : PlayerPrefs.GetFloat("volume", 1f);
    }

    void ApplyVolume()
    {
        float vol = CurrentVolume();
        if (vol > 0.001f) lastVolume = vol;
        bool silent = muted || vol <= 0.001f;          // Kapalı ya da ses 0 ise ikon "kapalı" görünsün
        AudioListener.volume = silent ? 0f : vol;
        if (soundIcon != null && soundOnSprite != null && soundOffSprite != null)
            soundIcon.sprite = silent ? soundOffSprite : soundOnSprite;
    }

    // ---------- Yardımcılar ----------
    bool EndScreenOpen()
    {
        UIManager ui = UIManager.Instance;
        if (ui == null) return false;
        return (ui.winPanel != null && ui.winPanel.activeSelf) || (ui.gameOverPanel != null && ui.gameOverPanel.activeSelf);
    }

    void Bind(Button b, UnityEngine.Events.UnityAction action)
    {
        if (b != null) b.onClick.AddListener(action);
    }
}