using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

// Oyun içindeki ekranları (Win, Game Over) yönetir
public class UIManager : MonoBehaviour
{
    public static UIManager Instance;   // Diğer script'ler UIManager.Instance ile ulaşır

    [Header("Panels")]
    public GameObject winPanel;
    public GameObject gameOverPanel;

    [Header("Game Over")]
    public TMP_Text reasonText;         // "You fell..." / "You ran out of time"

    [Header("Scenes")]
    public string mainMenuSceneName = "StartMenu";

    private bool screenOpen = false;    // Aynı anda iki ekran açılmasın

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        Time.timeScale = 1f;
        if (winPanel != null) winPanel.SetActive(false);
        if (gameOverPanel != null) gameOverPanel.SetActive(false);
    }

    void Update()
    {
#if UNITY_EDITOR
        // TEST KISAYOLLARI (sadece editörde çalışır)
        if (Input.GetKeyDown(KeyCode.F9))
        {
            GameManager gm = FindAnyObjectByType<GameManager>();
            if (gm != null) gm.WinLevel();
        }
        if (Input.GetKeyDown(KeyCode.F10))
        {
            GameManager gm = FindAnyObjectByType<GameManager>();
            if (gm != null) gm.GameOver("Test: Game Over");
        }
#endif
    }

    // Kazanınca çağrılır
    public void ShowWin()
    {
        Debug.Log("ShowGameOver -> obje: " + gameObject.name + " | panel: " + gameOverPanel + " | screenOpen: " + screenOpen);
        if (screenOpen) return;
        screenOpen = true;

        if (winPanel != null) winPanel.SetActive(true);
        Time.timeScale = 0f;
    }

    // Kaybedince çağrılır
    public void ShowGameOver(string reason)
    {
        if (screenOpen) return;
        screenOpen = true;

        if (reasonText != null) reasonText.text = reason;
        if (gameOverPanel != null) gameOverPanel.SetActive(true);
        Time.timeScale = 0f;
    }

    // Main Menu butonları
    public void GoToMainMenu()
    {
        Time.timeScale = 1f;
        GameManager.lives = 3;
        
        Checkpoint.Clear();     // Menüden yeni oyuna başlayınca en baştan başlasın
        SceneManager.LoadScene(mainMenuSceneName);
    }

    // Retry butonu: bölümü baştan başlatır
    public void RestartLevel()
    {
        Time.timeScale = 1f;
        
        GameManager.lives = 3;
        Checkpoint.Clear();

        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    // Quit butonu
    public void QuitGame()
    {
        Debug.Log("Quit pressed");
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}