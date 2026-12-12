using UnityEngine;

[CreateAssetMenu(menuName = "Upgrade/PainStrength")]
public class PainStrength : Upgrade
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

    public override void OnHurt()
    {
        PlayerStatsObject outputObject = PlayerLogic.logicInstance.statsObject;

        ref float statRef = ref ( // Horrible ternary statement of doom
            statChanged == Stat.maxHealth ? ref outputObject.maxHealth :
            ref (statChanged == Stat.healthRegen ? ref outputObject.healthRegen :
            ref (statChanged == Stat.attackSpeed ? ref outputObject.attackSpeed :
            ref (statChanged == Stat.movementSpeed ? ref outputObject.movementSpeed :
            ref outputObject.pointModifier)))
        );

        if(statType == changeType.add)
        {
            statRef += amount;
        }else if(statType == changeType.multiply)
        {
            statRef *= amount;
        }
        PlayerLogic.logicInstance.SetStats(outputObject);
    }
}
