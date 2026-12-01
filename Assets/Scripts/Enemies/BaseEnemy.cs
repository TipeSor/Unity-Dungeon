using UnityEngine;

public abstract class BaseEnemy : MonoBehaviour {
    public EnemyDefinition Definition;
    public WorldCell Cell;
    
    public float Health;
    public float Speed;
    public float Weight;

    public void Initialize(EnemyDefinition definition) {
        Definition = definition;
        Health = definition.BaseHealth;
        Speed = definition.BaseSpeed;
        Weight = definition.BaseWeight;
    }
}