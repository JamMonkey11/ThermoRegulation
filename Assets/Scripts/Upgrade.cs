using System;
using System.Collections.Generic;
using UnityEngine;

public abstract class Upgrade : ScriptableObject
{
    public string upgradeName, upgradeDescription;
    // When first got
    public virtual void OnActivate()
    {
        return;
    }

    // When player attacks
    public virtual void OnAttack(Quaternion attackDirection)
    {
        return;
    }

    // When player gets hurt
    public virtual void OnHurt()
    {
        return;
    }
}