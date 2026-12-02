using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class GridStorage : MonoBehaviour
{
    private GameObject[,] grid;

    private List<Vector3> path;

    static int numMade = 0;

    private void Awake()
    {
        if(numMade > 0)
        {
            Destroy(gameObject);
        }
        numMade++;
    }

    public GameObject[,] getGrid()
    {
        return grid;
    }

    public void setGrid(GameObject[,] newGrid)
    {
        grid = newGrid;
    }

    public List<Vector3> getPath()
    {
        return path;
    }

    public void setPath(List<Vector3> newPath)
    {
        path = newPath;
    }
}
