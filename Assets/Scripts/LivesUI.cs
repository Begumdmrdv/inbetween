using UnityEngine;
using UnityEngine.UI;

public class LivesUI : MonoBehaviour
{
    public Image heart1;
    public Image heart2;
    public Image heart3;

    void Update()
    {
        heart1.enabled = GameManager.lives >= 1;
        heart2.enabled = GameManager.lives >= 2;
        heart3.enabled = GameManager.lives >= 3;
    }
}