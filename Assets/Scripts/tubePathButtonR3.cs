using UnityEngine;

public class tubePathButtonR3 : MonoBehaviour
{
    public GameObject gate;

    private bool gateOpened = false;

    void OnTriggerEnter(Collider other)
    {
        bool isBlob = other.GetComponentInParent<BlobController>() != null;

        if (isBlob && !gateOpened)
        {
            gateOpened = true;

            if (gate != null)
            {
                gate.SetActive(false);
            }

            Debug.Log("obstacle has been lifted!");
        }
    }
}
