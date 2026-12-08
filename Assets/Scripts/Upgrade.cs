using System;
using System.Collections.Generic;
using UnityEngine;

public abstract class Upgrade : ScriptableObject
{
    // When first got
    public virtual PlayerStatsObject OnActivate(PlayerStatsObject inputObject)
    {
        return inputObject;
    }

    // When player attacks
    public virtual PlayerStatsObject OnAttack(PlayerStatsObject inputObject)
    {
        return inputObject;
    }

    // When player gets hurt
    public virtual PlayerStatsObject OnHurt(PlayerStatsObject inputObject)
    {
        return inputObject;
    }
}