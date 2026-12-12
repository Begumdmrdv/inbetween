using System.Collections;
using UnityEngine;
using UnityEngine.Splines;

// Tüpün girişindeki trigger'a konur. Birleşik robot girince kontrolü alır,
// robotu top yapıp tüp boyunca hızlanarak kaydırır, sonunda Win ekranını açar.
public class TubeRide : MonoBehaviour
{
    [Tooltip("Cam tüp objesi (Spline Container olan)")]
    public SplineContainer tube;

    [Header("Hız")]
    public float startSpeed = 5f;      // girişteki hız (m/sn)
    public float maxSpeed = 16f;       // en yüksek hız
    public float acceleration = 4f;    // saniyede ne kadar hızlansın

    [Tooltip("Robot tüpün tabanında kaysın diye merkezden aşağı kaydırma")]
    public float heightOffset = -0.95f;

    [Header("Bitiş")]
    public bool winAtEnd = true;
    public float winDelay = 0.5f;

    private bool riding;

    void OnTriggerEnter(Collider other)
    {
        if (riding || tube == null) return;
        BlobController blob = other.GetComponentInParent<BlobController>();
        if (blob == null) return;

        GameManager gm = FindAnyObjectByType<GameManager>();
        if (gm != null && gm.IsSplit()) return;   // tüpe sadece birleşik girilir

        StartCoroutine(Ride(blob, gm));
    }

    IEnumerator Ride(BlobController blob, GameManager gm)
    {
        riding = true;
        Rigidbody rb = blob.GetComponent<Rigidbody>();
        Animator anim = blob.GetComponentInChildren<Animator>();

        blob.enabled = false;                       // oyuncu kontrolü kapanır
        if (rb != null) { rb.linearVelocity = Vector3.zero; rb.isKinematic = true; }
        if (anim != null) { anim.SetBool("Walk_Anim", false); anim.SetBool("Roll_Anim", true); }

        float length = tube.CalculateLength();
        float dist = 0f;
        float speed = startSpeed;

        while (dist < length)
        {
            speed = Mathf.Min(maxSpeed, speed + acceleration * Time.deltaTime);
            dist += speed * Time.deltaTime;
            float t = Mathf.Clamp01(dist / length);

            Vector3 pos = (Vector3)tube.EvaluatePosition(t) + Vector3.up * heightOffset;
            Vector3 dir = tube.EvaluateTangent(t);
            dir.y = 0f;

            if (rb != null) rb.position = pos;
            blob.transform.position = pos;
            if (dir.sqrMagnitude > 0.001f)
                blob.transform.rotation = Quaternion.LookRotation(dir.normalized);
            yield return null;
        }

        if (winAtEnd && gm != null)
        {
            yield return new WaitForSeconds(winDelay);
            gm.WinLevel();
        }
        else
        {
            if (anim != null) anim.SetBool("Roll_Anim", false);
            if (rb != null) rb.isKinematic = false;
            blob.enabled = true;
            riding = false;
        }
    }
}