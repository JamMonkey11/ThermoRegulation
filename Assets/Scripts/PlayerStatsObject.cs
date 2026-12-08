using UnityEngine;

[CreateAssetMenu(fileName = "PlayerStatsObject", menuName = "Stats/Player Stats")]
public class PlayerStatsObject : ScriptableObject
{
    public float maxHealth = 100;
    public float healthRegen = 1;
    public float attackSpeed = 1;
    public Vector2 movementSpeed = new Vector2(5, 5);
    public float pointModifier = 1;
}
