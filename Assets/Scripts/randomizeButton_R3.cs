
using UnityEngine;
using System.Collections;

public class randomizeButton_R3 : MonoBehaviour
{
    public Transform columnParent;
    public float cooldownDuration = 3f;
    public float maxHeightDifference = 4f;

    private bool isCoolingDown = false;
    private MazeGeneratorR3 mazeGenerator;

    void Start()
    {
        mazeGenerator = columnParent.GetComponent<MazeGeneratorR3>();
    }

    void OnTriggerEnter(Collider other)
    {
        bool isBlob = other.GetComponentInParent<BlobController>() != null;
        bool isBox = other.CompareTag("Box");

        if ((isBlob || isBox) && !isCoolingDown)
        {
            StartCoroutine(ButtonRoutine());
        }
    }

    IEnumerator ButtonRoutine()
    {
        isCoolingDown = true;

        // Path will be shown here later.

        yield return new WaitForSeconds(cooldownDuration);

        RandomizeHeights();

        isCoolingDown = false;
    }

    void RandomizeHeights()
    {
        for (int i = 0; i < columnParent.childCount; i++)
        {
            Transform column = columnParent.GetChild(i);

            float oldHeight = column.localScale.y;

            int change = Random.Range(-2, 3);
            float newHeight = oldHeight + change;

            if (newHeight < mazeGenerator.minHeight ||
                newHeight > mazeGenerator.maxHeight)
            {
                continue;
            }

            if (CanChangeHeight(column, newHeight))
            {
                float difference = newHeight - oldHeight;

                column.localScale = new Vector3(
                    column.localScale.x,
                    newHeight,
                    column.localScale.z
                );

                column.localPosition += new Vector3(
                    0,
                    difference / 2f,
                    0
                );
            }
        }
    }

    bool CanChangeHeight(Transform changedColumn, float newHeight)
    {
        float lowest = newHeight;
        float highest = newHeight;

        for (int i = 0; i < columnParent.childCount; i++)
        {
            Transform column = columnParent.GetChild(i);

            if (column == changedColumn)
                continue;

            float height = column.localScale.y;

            if (height < lowest)
                lowest = height;

            if (height > highest)
                highest = height;
        }

        return highest - lowest <= maxHeightDifference;
    }
}
