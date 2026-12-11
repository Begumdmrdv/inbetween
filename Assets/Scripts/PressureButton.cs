using UnityEngine;
using System.Collections.Generic;

// Üstüne robot veya kutu basınca Gate objesini gizler (Invert açıksa gösterir).
public class PressureButton : MonoBehaviour
{
    [Header("References")]
    public GameObject gate;

    [Tooltip("İşaretliyse buton basılınca objeyi gizlemek yerine GÖSTERİR (ör. gizli köprü).")]
    public bool invert = false;

    [Tooltip("İşaretliyse SADECE kutu basabilir, robotlar basamaz.")]
    public bool boxOnly = false;

    [Tooltip("Butondan inildikten sonra kaç saniye daha basılı sayılsın. 0 = hemen bırakır. (ör. kaçış deliği: 2)")]
    public float releaseDelay = 0f;

    private readonly HashSet<Collider> pressingColliders = new();
    private float lastPressedTime = -999f;

    // Başka script'ler (ör. ExtendingBridge) butonun durumunu buradan okur
    public bool IsPressed => pressingColliders.Count > 0 || Time.time - lastPressedTime < releaseDelay;

    private void Start()
    {
        UpdateGate();
    }

    private void OnTriggerEnter(Collider other)
    {
        bool isBlob = other.GetComponentInParent<BlobController>() != null;
        bool isBox = other.CompareTag("Box");

        if (isBox || (isBlob && !boxOnly))
        {
            pressingColliders.Add(other);
            UpdateGate();
        }
    }

    private void OnTriggerExit(Collider other)
    {
        pressingColliders.Remove(other);
        UpdateGate();
    }

    private void FixedUpdate()
    {
        pressingColliders.RemoveWhere(collider =>
            collider == null ||
            !collider.enabled ||
            !collider.gameObject.activeInHierarchy);

        UpdateGate();
    }

    private void UpdateGate()
    {
        if (pressingColliders.Count > 0) lastPressedTime = Time.time;

        if (gate != null)
        {
            gate.SetActive(invert ? IsPressed : !IsPressed);
        }
    }
}
