using UnityEngine;

// Lazeri belirli aralıklarla açıp kapatır. Açılmadan önce yanıp sönerek uyarır.
public class LaserGate : MonoBehaviour
{
    [Tooltip("Açılıp kapanacak lazer objesi (collider + DeathZone + ışın görselleri içinde)")]
    public GameObject laser;

    [Tooltip("Lazer kaç saniye AÇIK kalsın")]
    public float onTime = 2f;

    [Tooltip("Lazer kaç saniye KAPALI kalsın")]
    public float offTime = 2f;

    [Tooltip("Açılmadan kaç saniye önce yanıp sönerek uyarsın")]
    public float warnTime = 0.5f;

    [Tooltip("Birden fazla lazer aynı anda yanmasın diye zamanlama kaydırması (0-1)")]
    [Range(0f, 1f)]
    public float offset = 0f;

    [Tooltip("Uyarı sırasında yanıp sönme hızı")]
    public float blinkSpeed = 10f;

    private Collider[] colliders;
    private Renderer[] renderers;

    void Start()
    {
        if (laser == null)
        {
            Debug.LogWarning("LaserGate: Laser alanı boş!", this);
            enabled = false;
            return;
        }
        colliders = laser.GetComponentsInChildren<Collider>();
        renderers = laser.GetComponentsInChildren<Renderer>();
    }

    void Update()
    {
        float cycle = onTime + offTime;
        float t = (Time.time + offset * cycle) % cycle;

        bool on = t < onTime;                            // Lazer açık mı?
        bool warn = !on && t > cycle - warnTime;         // Açılmak üzere mi?

        // Öldürücü kısım sadece açıkken çalışır
        foreach (Collider c in colliders) c.enabled = on;

        // Görsel: açıkken sabit, uyarıda yanıp söner, kapalıyken görünmez
        bool blink = Mathf.Repeat(Time.time * blinkSpeed, 1f) < 0.5f;
        bool visible = on || (warn && blink);
        foreach (Renderer r in renderers) r.enabled = visible;
    }
}