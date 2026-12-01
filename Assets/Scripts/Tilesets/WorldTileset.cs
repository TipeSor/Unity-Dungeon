using System.Collections.Generic;
using Unity.Tilemaps;
using UnityEngine;

[CreateAssetMenu(menuName = "World/Tileset")]
public class WorldTileset : ScriptableObject {
    [SerializeField]
    private Dictionary<CellTerrain, EntityIdTileBase> _mappings = new();

    public EntityIdTileBase GetTile(CellTerrain terrain) {
        return _mappings.GetValueOrDefault(terrain);
    }
}