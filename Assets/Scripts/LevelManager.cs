using UnityEngine;

public class LevelManager : MonoBehaviour
{
    public int intHeat;
    public float heat, maxHeat, minHeat, heatIncrementTime; // Time in seconds
    public float timer;
    public float points; // Temporary test value
    public static LevelManager instance {get; private set;}

    // Change heat anywhere with "LevelManager.instance.UpdateHeat(#f)"
    public void AddHeat(float heatValue) 
    {
        heat += heatValue;
        // Keep heat between max and min values
        if(heat > maxHeat) heat = maxHeat;
        if(heat < minHeat) heat = minHeat;

        intHeat = (int)heat;

        HudManager.instance.SetHeat(heat, intHeat);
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
        
        timer += Time.deltaTime;
        HudManager.instance.SetTimer(timer);
    }
}
