
using UnityEngine;

public class MazeGeneratorR3 : MonoBehaviour
{
    [Header("Maze Settings")]
    public int rows = 10;
    public int columns = 10;

    public float columnWidth = 1.5f;
    public float gap = 0.8f;
    public float columnHeight = 2f;

    [Header("Height Limits")]
    public float minHeight = 1f;
    public float maxHeight = 5f;

    [ContextMenu("Generate Maze")]
    public void GenerateMaze()
    {
        float spacing = columnWidth + gap;

        for (int row = 0; row < rows; row++)
        {
            for (int col = 0; col < columns; col++)
            {
                GameObject column = GameObject.CreatePrimitive(
                    PrimitiveType.Cube
                );

                column.name = "Column_" + row + "_" + col;

                column.transform.SetParent(transform);

                float x = (col - (columns - 1) / 2f) * spacing;
                float z = (row - (rows - 1) / 2f) * spacing;

                column.transform.localPosition = new Vector3(
                    x,
                    columnHeight / 2f,
                    z
                );

                column.transform.localScale = new Vector3(
                    columnWidth,
                    columnHeight,
                    columnWidth
                );

                column.layer = LayerMask.NameToLayer("Ground");

                FallingColumnR3 fallingColumn = column.AddComponent<FallingColumnR3>();

                fallingColumn.canFall = true;
            }
        }
    }
}
