using UnityEngine;
using System.Collections.Generic;

public class TileManager : MonoBehaviour
{
    public int width = 50;
    public int height = 50;
    private Dictionary<Vector2Int, Tile> tiles = new();

    public void Initialize()
    {
        Debug.Log("Tile grid initialized.");
    }
}