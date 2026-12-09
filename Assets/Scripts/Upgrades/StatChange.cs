using System.Runtime.CompilerServices;
using UnityEngine;

[CreateAssetMenu(menuName = "Upgrade/StatChange")]
public class StatChange : Upgrade
{
    public enum Stat
    {
        maxHealth,
        healthRegen,
        attackSpeed,
        movementSpeed,
        pointModifier
    }
    public enum changeType {add, multiply}
    
    public Stat statChanged; 
    public changeType statType;
    public float amount;

    public override PlayerStatsObject OnActivate(PlayerStatsObject inputObject)
    {
        PlayerStatsObject outputObject = inputObject;
        ref float statRef = ref ( // Horrible ternary statement of doom
            statChanged == Stat.maxHealth ? ref outputObject.maxHealth :
            ref (statChanged == Stat.healthRegen ? ref outputObject.healthRegen :
            ref (statChanged == Stat.attackSpeed ? ref outputObject.attackSpeed :
            ref (statChanged == Stat.movementSpeed ? ref outputObject.movementSpeed :
            ref outputObject.pointModifier)))
        );

        if(statType == changeType.add)
        {
            outputObject.healthRegen += amount;
        }else if(statType == changeType.multiply)
        {
            statRef *= amount;
        }
        return outputObject;
    }
}