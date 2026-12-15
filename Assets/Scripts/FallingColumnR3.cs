using UnityEngine;
using System.Collections;

public class FallingColumnR3 : MonoBehaviour
{
    public bool canFall = true;

    public float shakeDuration = 0.5f;
    public float shakeAngle = 8f;

    private bool isFalling = false;

    void OnCollisionEnter(Collision collision)
    {
        bool isBlob = collision.gameObject
            .GetComponentInParent<BlobController>() != null;

        if (!isBlob || !canFall || isFalling)
            return;

        StartCoroutine(ShakeAndFall());
        //coroutine: https://docs.unity.com/en-us/engine/6000.6/script-reference/unityengine/monobehaviour/startcoroutine
    }

    IEnumerator ShakeAndFall()
    {
        isFalling = true;

        Rigidbody rb = GetComponent<Rigidbody>();

        if (rb == null)
        {
            rb = gameObject.AddComponent<Rigidbody>();
        }

        rb.isKinematic = true;

        Quaternion startingRotation = transform.localRotation;
        //quoternion: https://docs.unity.com/en-us/engine/6000.6/manual/scripting/programming-math/unity-engine-math/class-quaternion?utm_source=chatgpt.com


        float passedTime = 0f;

        while (passedTime < shakeDuration)
        {
            float currentAngle =
                Mathf.Sin(passedTime * 40f) * shakeAngle;

            transform.localRotation =
                startingRotation * Quaternion.Euler(0, 0, currentAngle);

            passedTime += Time.deltaTime;

            yield return null;
        }

        transform.localRotation = startingRotation;

        rb.isKinematic = false;
        rb.useGravity = true;
    }
}











