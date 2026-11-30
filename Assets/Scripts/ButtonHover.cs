using UnityEngine;
using UnityEngine.EventSystems;

// Fare butonun üstüne gelince hafifçe büyütür, çıkınca eski haline döndürür
public class ButtonHover : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public float hoverScale = 1.08f;
    public float speed = 12f;

    private Vector3 normalScale;
    private Vector3 targetScale;

    void Awake()
    {
        normalScale = transform.localScale;
        targetScale = normalScale;
    }

    void OnEnable()
    {
        // Panel tekrar açıldığında buton büyük kalmasın
        if (normalScale != Vector3.zero) transform.localScale = normalScale;
        targetScale = normalScale;
    }

    void Update()
    {
        // unscaledDeltaTime: oyun durdurulduğunda (Game Over) bile çalışsın
        transform.localScale = Vector3.Lerp(transform.localScale, targetScale, Time.unscaledDeltaTime * speed);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        targetScale = normalScale * hoverScale;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        targetScale = normalScale;
    }
}