using UnityEngine;

public class LevelManager : MonoBehaviour
{
    public int intHeat;
    public float heat, maxHeat, minHeat, heatIncrementTime; // Time in seconds
    public float timer;
    public static LevelManager instance {get; private set;}
    private float heatDamage, heatDamageTime;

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
    void FixedUpdate()
    {
        
        if(heat >= 11)
        {
            HudManager.instance.ShowOverheat(true);
            heatDamageTime += Time.fixedDeltaTime;
            if(heatDamageTime >= 1)
            {
                heatDamageTime--;
                PlayerLogic.logicInstance.AddDamage(-Mathf.Floor(heatDamage));            
                heatDamage = Mathf.Pow(heatDamage, 1.25f);
            }
        }else
        {
            HudManager.instance.ShowOverheat(false);
            heatDamageTime = 0;
            heatDamage = 2;
        } 
    }
}
