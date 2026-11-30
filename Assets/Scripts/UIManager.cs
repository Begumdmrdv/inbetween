using UnityEngine;
using UnityEngine.SceneManagement;

// Oyun içindeki ekranları (Win, ileride Game Over) yönetir
public class UIManager : MonoBehaviour
{
    public static UIManager Instance;   // Diğer script'ler UIManager.Instance ile ulaşır

    [Header("Panels")]
    public GameObject winPanel;

    [Header("Scenes")]
    public string mainMenuSceneName = "StartMenu";

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        Time.timeScale = 1f;
        if (winPanel != null) winPanel.SetActive(false);   // Oyun başında Win ekranı kapalı
    }

    void Update()
    {
#if UNITY_EDITOR
        // TEST: Çıkış kapısı henüz yok. F9 ile kazanmayı taklit ediyoruz (sadece editörde çalışır)
        if (Input.GetKeyDown(KeyCode.F9))
        {
            GameManager gm = FindAnyObjectByType<GameManager>();
            if (gm != null) gm.WinLevel();
        }
#endif
    }

    // Kazanınca çağrılır
    public void ShowWin()
    {
        if (winPanel != null) winPanel.SetActive(true);
        Time.timeScale = 0f;   // Oyunu dondur
    }

    // Main Menu butonu bunu çağırır
    public void GoToMainMenu()
    {
        Time.timeScale = 1f;   // Dondurmayı kaldır, yoksa menü de donuk açılır
        SceneManager.LoadScene(mainMenuSceneName);
    }

    // İleride Game Over'daki Retry butonu kullanacak
    public void RestartLevel()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}