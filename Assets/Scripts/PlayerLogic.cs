using System;
using System.Collections.Generic;
using UnityEngine;

public class PlayerLogic : MonoBehaviour
{
    // Manage upgrades here 
    [SerializeField] private PlayerStatsObject baseStatsObject;
    public PlayerStatsObject statsObject;
    public float health;
    public GameObject projectile;

    public static PlayerLogic logicInstance {get; private set;}
    public static GameObject objectInstance {get; private set;}

    public List<Upgrade> upgradeList = new List<Upgrade>();
    public Upgrade tempUpgrade;

    public float attackTime;


    void Awake()
    {
        attackTime = 0;

        statsObject = Instantiate(baseStatsObject);
        health = statsObject.maxHealth;

        if(logicInstance == null)  logicInstance = this;
        if(objectInstance == null)  objectInstance = this.gameObject;

        AddUpgrade(tempUpgrade);
    }
    void Start()
    {
        HudManager.instance.SetHealth(health, 100f);
    }

    public void AddDamage(float damageAdded)
    {
        health += damageAdded;
        if(damageAdded < 0) DoHurtUpgrades();
        HudManager.instance.SetHealth(health, statsObject.maxHealth);
        
        if(health <= 0) Debug.Log("PLAYER IS DEAD PLAYER IS KILL PLAYER IS DEAD PLAYER IS KILL PLAYER IS DEAD PLAYER IS KILL");
        if(health > statsObject.maxHealth) health = statsObject.maxHealth;
    }

    public void ShootProjectile(Quaternion shootDirection)
    {
        attackTime = Time.time + projectile.GetComponent<ProjectileLogic>().attackCooldown /statsObject.attackSpeed;
        GameObject newProjectile = Instantiate(projectile, transform.position, shootDirection);
    }

    public void AddUpgrade(Upgrade inputUpgrade)
    {
        upgradeList.Add(inputUpgrade);
        inputUpgrade.OnActivate();
    }
    public void DoAttackUpgrades(Quaternion attackDirection)
    {
        foreach(Upgrade thisUpgrade in upgradeList)
        {
            thisUpgrade.OnAttack(attackDirection);
        }
    }
    public void DoHurtUpgrades()
    {
        foreach(Upgrade thisUpgrade in upgradeList)
        {
            thisUpgrade.OnHurt();
        }
    }

    public void SetStats(PlayerStatsObject newStatsObject)
    {
        statsObject = newStatsObject;
    }
}
