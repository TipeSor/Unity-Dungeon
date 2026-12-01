using UnityEngine;

[CreateAssetMenu(menuName = "Enemies/Enemy Definition")]
public class EnemyDefinition : ScriptableObject {
    public string Name;

    public int BaseHealth;
    public float BaseSpeed;
    public float BaseWeight;
    public BaseEnemy Prefab;
}