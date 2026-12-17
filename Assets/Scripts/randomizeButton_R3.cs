
using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class randomizeButton_R3 : MonoBehaviour
{
    public Transform columnParent;
    public float cooldownDuration = 3f;
    public float maxHeightDifference = 4f;
    public PathFinderR3 pathFinder;
    public Color pathColor = Color.cyan;

    private List<Renderer> pathRenderers = new List<Renderer>();
    private List<Color> originalColors = new List<Color>();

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

         Debug.Log("BUTTON ENTERED");

        if ((isBlob || isBox) && !isCoolingDown)
        {
            Debug.Log("BUTTON ACTIVATED");
            StartCoroutine(ButtonRoutine());
        }
    }

    IEnumerator ButtonRoutine()
    {
        isCoolingDown = true;

        ShowPath();

        yield return new WaitForSeconds(cooldownDuration);

        HidePath();

        RandomizeHeights();

        isCoolingDown = false;
    }

    void ShowPath()
    {
        List<Vector2Int> path = pathFinder.GetPath();

        pathRenderers.Clear();
        originalColors.Clear();

        foreach (Vector2Int point in path)
        {
            string columnName = "Column_" + point.x + "_" + point.y;

            Transform column = columnParent.Find(columnName);

            if (column != null)
            {
                Renderer columnRenderer = column.GetComponent<Renderer>();

                pathRenderers.Add(columnRenderer);
                originalColors.Add(columnRenderer.material.color);

                columnRenderer.material.color = pathColor;
            }
        }
    }

    void HidePath()
    {
        for (int i = 0; i < pathRenderers.Count; i++)
        {
            pathRenderers[i].material.color = originalColors[i];
        }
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
