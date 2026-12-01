using UnityEngine;

public abstract class BaseTrap : MonoBehaviour {
    public TrapDefinition Definition;
    public WorldCell Cell { get; private set; }
    public int Level = 1;

    internal void Initialize(TrapDefinition definition, WorldCell cell) {
        Definition = definition;
        Cell = cell;
    }

    private void OnDestroy() {
        if (Cell?.Trap == this)
            Cell.Trap = null;
    }
}
