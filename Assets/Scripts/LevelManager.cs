using UnityEngine;

public class LevelManager : MonoBehaviour
{
    public int intHeat;
    public float heat, maxHeat, minHeat, heatIncrementTime; // Time in seconds
    public static LevelManager instance {get; private set;}

    // Change heat anywhere with "LevelManager.instance.UpdateHeat(#f)"
    public void UpdateHeat(float heatChange) 
    {
        heat += heatChange;
        if(heat > maxHeat) heat = maxHeat;
        if(heat < minHeat) heat = minHeat;

        intHeat = (int)heat;
    }

    void Awake()
    {
        if(instance == null)  instance = this;
    }

    void Update()
    {
        UpdateHeat(Time.deltaTime / heatIncrementTime);
    }
}
