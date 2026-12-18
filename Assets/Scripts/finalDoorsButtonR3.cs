using UnityEngine;

public class finalDoorsButtonR3 : MonoBehaviour
{
    [Header("Door Settings")]
    public GameObject gate;
    public RoomDoor roomDoor;

    private bool doorsOpened = false;

    private void OnTriggerEnter(Collider other)
    {
        bool isBlob = other.GetComponentInParent<BlobController>() != null;
        bool isBox = other.CompareTag("Box");

        if ((isBlob || isBox) && !doorsOpened)
        {
            doorsOpened = true;

            if (gate != null)
            {
                gate.SetActive(false);
            }

            if (roomDoor != null)
            {
                roomDoor.OpenPermanently();
            }
        }
    }
}
