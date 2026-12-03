using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;

public class GridLoader : MonoBehaviour
{
    [SerializeField] private GridManager gridManager;

    private GridStorage storage;
    private void Start()
    {
        storage = GameObject.FindGameObjectWithTag("Grid").GetComponent<GridStorage>();

        GameObject[,] grid = storage.getGrid();

        gridManager.changeGridItems(grid.GetLength(0), grid.GetLength(1), grid);
    }


    public List<Vector3> getPath()
    {
        return storage.getPath();
    }
    
}
