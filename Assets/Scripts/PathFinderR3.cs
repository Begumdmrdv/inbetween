
using UnityEngine;
using System.Collections.Generic;

public class PathFinderR3 : MonoBehaviour
{
    public Transform columnParent;

    private HashSet<Vector2Int> visited = new HashSet<Vector2Int>();

    private List<Vector2Int> savedPath = new List<Vector2Int>();

    private Vector2Int startPoint;
    private Vector2Int endPoint;

    private int rows;
    private int columnCount;
    public int maxPathLength = 20;


    void Start()
    {
        MazeGeneratorR3 maze = columnParent.GetComponent<MazeGeneratorR3>();

        rows = maze.rows;
        columnCount = maze.columns;

        ChooseStartAndEnd();

        bool pathFound = FindPathFrom(startPoint.x, startPoint.y);

        if (pathFound)
        {
            SetSafeColumns();
        }
    }

    void ChooseStartAndEnd()
    {
        int startCol = Random.Range(0, columnCount);
        int endCol = Random.Range(0, columnCount);

        startPoint = new Vector2Int(0, startCol);
        endPoint = new Vector2Int(rows - 1, endCol);
    }

    void SetSafeColumns()
    {
    foreach (Vector2Int point in savedPath)
    {
        string columnName = "Column_" + point.x + "_" + point.y; 
        //path üzerindeki columnların isimlerini alıyor

        Transform column = columnParent.Find(columnName);

        if (column != null)
        {
            FallingColumnR3 fallingColumn = column.GetComponent<FallingColumnR3>();

            if (fallingColumn != null)
            {
                fallingColumn.canFall = false;
            }
        }
    }
    }

    bool FindPathFrom(int row, int col)
    {
        if (savedPath.Count >= maxPathLength)
        {
            return false;
        }

        Vector2Int currentPoint = new Vector2Int(row, col);

        visited.Add(currentPoint);
        savedPath.Add(currentPoint);

        // Check if the destination is reached
        if (currentPoint == endPoint)
        {
            return true;
        }

        List<Vector2Int> neighbors = new List<Vector2Int>();

        // Find all existing neighboring columns
        for (int rowChange = -1; rowChange <= 1; rowChange++)
        {
            for (int colChange = -1; colChange <= 1; colChange++)
            {
                if (rowChange == 0 && colChange == 0)
                    continue;

                int nextRow = row + rowChange;
                int nextCol = col + colChange;

                string columnName = "Column_" + nextRow + "_" + nextCol;
                //bu komşuların iismlerini almak için 

                Transform nextColumn = columnParent.Find(columnName);

                if (nextColumn == null)
                    continue;

                Vector2Int nextPoint = new Vector2Int(nextRow, nextCol);

                if (!visited.Contains(nextPoint))
                {
                    neighbors.Add(nextPoint);
                }
            }
        }

        // Shuffle the neighbors
        for (int i = 0; i < neighbors.Count; i++)
        {
            int randomIndex = Random.Range(i, neighbors.Count);

            Vector2Int temp = neighbors[i];
            neighbors[i] = neighbors[randomIndex];
            neighbors[randomIndex] = temp;
        }

        // Try each neighboring column
        foreach (Vector2Int neighbor in neighbors)
        {
            if (FindPathFrom(neighbor.x, neighbor.y))
            {
                return true;
            }
        }

        // Go back if no path is found
        visited.Remove(currentPoint);
        savedPath.RemoveAt(savedPath.Count - 1);

        return false;
    }

    public List<Vector2Int> GetPath()
    {
        return savedPath;
    }
}
