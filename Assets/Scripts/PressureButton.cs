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

    private readonly HashSet<Collider> pressingColliders = new();
    //for bridge 1
    public bool IsPressed => pressingColliders.Count > 0;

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
        if (gate != null)
        {
            bool isPressed = pressingColliders.Count > 0;
            gate.SetActive(invert ? isPressed : !isPressed);
        }
    }
}