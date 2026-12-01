using System;
using System.Collections.Generic;

using UnityEngine;

[Serializable]
public class WorldCell {
    public GridXY<WorldCell> Grid { get; }
    public Vector2Int Position { get; }
    public CellTerrain Terrain { get; }

    public BaseTrap Trap;
    public List<BaseEnemy> Enemies = new();

    public bool HasEnemies => Enemies.Count != 0;
    public bool HasTrap => Trap != null;

    public event EventHandler<BaseEnemy> OnEnemyEnter;
    public event EventHandler<BaseEnemy> OnEnemyExit;

    public WorldCell(GridXY<WorldCell> grid, Vector2Int position, CellTerrain terrain) {
        Grid = grid;
        Position = position;
        Terrain = terrain;
    }

    public void SetTrap(BaseTrap trap) {
        Trap = trap;
        Grid.TriggerGridObjectChanged(Position);
    }

    public void EnemyEnter(BaseEnemy enemy) {
        Enemies.Add(enemy);
        OnEnemyEnter?.Invoke(this, enemy);
    }

    public void EnemyExit(BaseEnemy enemy) {
        if (Enemies.Remove(enemy))
            OnEnemyExit?.Invoke(this, enemy);
    }
}