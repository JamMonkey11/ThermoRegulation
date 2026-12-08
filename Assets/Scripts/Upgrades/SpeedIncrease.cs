using UnityEngine;

[CreateAssetMenu(menuName = "Upgrade/SpeedIncrease")]
public class SpeedIncrease : Upgrade
{
    public override PlayerStatsObject OnActivate(PlayerStatsObject inputObject)
    {
        PlayerStatsObject outputObject = inputObject;
        outputObject.movementSpeed *= 1.25f;
        return outputObject;
    }
}