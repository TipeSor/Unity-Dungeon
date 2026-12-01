using System;

using UnityEngine;

[Serializable]
public class GridXY<TGridObject> {
    public int Width;
    public int Height;
    public Grid BaseGrid;

    public Vector2Int Size => new(Width, Height);

    private readonly TGridObject[,] _objects;

    public event EventHandler<Vector2Int> OnGridObjectChanged;

    public GridXY(int width, int height, Grid baseGrid, GridObjectFactory factory) {
        Width = width;
        Height = height;
        BaseGrid = baseGrid;

        _objects = new TGridObject[width, height];

        for (int y = 0; y < height; y++) {
            for (int x = 0; x < width; x++) {
                _objects[x, y] = factory(this, new(x, y));
            }
        }
    }

    public GridXY(Vector2Int size, Grid baseGrid, GridObjectFactory factory)
        : this(size.x, size.y, baseGrid, factory) { }

    public Vector2Int GetGridPosition(Vector2 position) {
        return (Vector2Int)BaseGrid.WorldToCell(position);
    }

    public Vector2 GetWorldPosition(Vector2Int position) {
        return BaseGrid.CellToWorld((Vector3Int)position);
    }

    public Vector2 GetWorldCenter(Vector2Int position)
        => BaseGrid.GetCellCenterWorld((Vector3Int)position);

    public TGridObject GetGridObject(Vector2Int position) {
        if (!InBounds(position)) return default;
        return _objects[position.x, position.y];
    }

    public void SetGridObject(Vector2Int position, TGridObject gridObject) {
        _objects[position.x, position.y] = gridObject;
        TriggerGridObjectChanged(position);
    }

    public void TriggerGridObjectChanged(Vector2Int position) {
        OnGridObjectChanged?.Invoke(this, position);
    }

    private bool InBounds(Vector2Int position)
        => position.x >= 0 && position.x < Width &&
           position.y >= 0 && position.y < Height;

    public delegate TGridObject GridObjectFactory(GridXY<TGridObject> grid, Vector2Int position);
}