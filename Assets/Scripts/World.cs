using System;
using UnityEngine;

public class World : MonoBehaviour {
    public Grid BaseGrid;
    public WorldRenderer Renderer;
    public WorldTileset Tileset;

    private GridXY<WorldCell> _grid;

    public event Action OnWorldGenerated;
}