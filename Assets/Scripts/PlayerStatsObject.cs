using System.Security.Cryptography.X509Certificates;
using UnityEngine;

[CreateAssetMenu(fileName = "PlayerStatsObject", menuName = "Stats/Player Stats")]
public class PlayerStatsObject : ScriptableObject
{
    public float maxHealth = 100;
    public float healthRegen = 1;
    public float attackSpeed = 1;
    public float movementSpeed = 5;
    public float pointModifier = 1;
    public float interactSpeed = 1;
}
