using UnityEngine;

public class LevelManager : MonoBehaviour
{
    public int intHeat;
    public float heat, maxHeat, minHeat, heatIncrementTime; // Time in seconds
    public float points; // Temporary test value
    public static LevelManager instance {get; private set;}

    // Change heat anywhere with "LevelManager.instance.UpdateHeat(#f)"
    public void AddHeat(float heatValue) 
    {
        heat += heatValue;
        if(heat > maxHeat) heat = maxHeat;
        if(heat < minHeat) heat = minHeat;

        intHeat = (int)heat;
    }

    public void AddPoints(float pointValue)
    {
        points += pointValue;
    }

    void Awake()
    {
        if(instance == null)  instance = this;
    }

    void Update()
    {
        AddHeat(Time.deltaTime / heatIncrementTime);
    }
}
