using UnityEngine;
using UnityEngine.Tilemaps;

public class WorldRenderer : MonoBehaviour {
    public Tilemap TerrainTilemap;

    public void Render(GridXY<WorldCell> grid, WorldTileset tileset) {
        TerrainTilemap.ClearAllTiles();

        TileBase[] tiles =
            new TileBase[grid.Width * grid.Height];

        for (int y = 0; y < grid.Height; y++) {
            for (int x = 0; x < grid.Width; x++) {
                Vector2Int position = new(x, y);

                WorldCell cell = grid.GetGridObject(position);

                tiles[x + y * grid.Width] =
                    tileset.GetTile(cell.Terrain);
            }
        }

        BoundsInt bounds = new(
            0, 0, 0,
            grid.Width, grid.Height, 1
        );

        TerrainTilemap.SetTilesBlock(bounds, tiles);
        TerrainTilemap.RefreshAllTiles();
    }

    public void Clear() {
        TerrainTilemap.ClearAllTiles();
    }
}