using UnityEngine;
using UnityEngine.Serialization;

public abstract class DirectionalTrap : BaseTrap {
    [FormerlySerializedAs("Facing")]
    [SerializeField, HideInInspector] private Direction _facing;
    [Min(1)] public int Range = 3;

    public Direction Facing => _facing;

    internal void Initialize(TrapDefinition definition, WorldCell cell, Direction facing) {
        if (Cell != null)
            return;

        _facing = facing;
        transform.rotation = Quaternion.Euler(0, 0, GetRotationAngle());
        Initialize(definition, cell);
    }

    public int GetRotationAngle() => Facing switch {
        Direction.Up => 90,
        Direction.Left => 180,
        Direction.Down => 270,
        _ => 0
    };

    public Vector2Int GetDirectionVector() => Facing.ToVector();

    protected WorldCell GetFacingCell(int distance)
        => Cell.Grid.GetGridObject(Cell.Position + GetDirectionVector() * distance);

    private void OnDrawGizmosSelected() {
        if (Cell == null || Cell.Grid?.BaseGrid == null)
            return;

        Gizmos.color = Color.green;

        for (int distance = 1; distance <= Range; distance++) {
            WorldCell cell = GetFacingCell(distance);

            if (cell?.Terrain == null || cell.Terrain.IsSolid)
                break;

            Gizmos.DrawWireCube(cell.Grid.GetWorldCenter(cell.Position),
                cell.Grid.BaseGrid.cellSize);
        }
    }
}
