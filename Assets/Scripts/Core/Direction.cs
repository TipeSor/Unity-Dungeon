using UnityEngine;

public enum Direction {
    Up,
    Left,
    Down,
    Right,
}

public static class DirectionExtensions {
    public static Vector2Int ToVector(this Direction direction) => direction switch {
        Direction.Up => Vector2Int.up,
        Direction.Left => Vector2Int.left,
        Direction.Down => Vector2Int.down,
        Direction.Right => Vector2Int.right,
        _ => Vector2Int.zero
    };

    public static Directions ToFlag(this Direction direction) => (Directions)(1 << (int)direction);
}
