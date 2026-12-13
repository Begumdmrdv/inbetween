using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    [Tooltip("Main Menu")]
    public string gameSceneName = "Main";

    // PLAY butonu bunu çağırır
    public void PlayGame()
    {
        Time.timeScale = 1f;   
        GameManager.lives = 3;
        Checkpoint.Clear();
        SceneManager.LoadScene(gameSceneName);
    }

    // QUIT butonu bunu çağırır
    public void QuitGame()
    {
        Debug.Log("Quit pressed");
        Application.Quit();   

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;   
#endif
    }
}