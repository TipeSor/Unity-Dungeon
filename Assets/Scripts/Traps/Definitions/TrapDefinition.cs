using UnityEngine;

[CreateAssetMenu(menuName = "Traps/Trap Definition")]
public class TrapDefinition : ScriptableObject {
    public string Name;

    [TextArea]
    public string Description;

    public Sprite Icon;
    public int Cost;

    public BaseTrap Prefab;
    public bool BlocksEnemyPath;
}
