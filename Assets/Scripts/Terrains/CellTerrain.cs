using System.Collections.Generic;

using UnityEngine;

[CreateAssetMenu(menuName = "World/Terrain")]
public class CellTerrain : ScriptableObject {
    public string TerrainName;

    public bool IsSolid;
    public List<TrapDefinition> CompatibleTraps = new();

    public Color EditorColor = Color.gray;

    public bool SupportsTrap(TrapDefinition trap)
        => CompatibleTraps.Contains(trap);
}