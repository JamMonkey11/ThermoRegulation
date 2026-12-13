using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PlayerLogic : MonoBehaviour
{
    public int stage = 0;
    [SerializeField] private PlayerStatsObject baseStatsObject;
    public PlayerStatsObject statsObject;
    public float health, xp, targetXp, currentGold, attackTime;
    private float regenTimer;
    [SerializeField] private float levelXpScaling;
    private int level = 1;
    public GameObject projectile;

    public static PlayerLogic logicInstance {get; private set;}
    public static GameObject objectInstance {get; private set;}

    public List<Upgrade> upgradeList = new List<Upgrade>();
    
    private GameObject interactingObject;
    private InteractableObject interactScript;
    public float interactionTime;

    void Awake()
    {
        attackTime = 0;
        targetXp = 100f;

        statsObject = Instantiate(baseStatsObject);
        health = statsObject.maxHealth;

        if(logicInstance == null)  
        {
            logicInstance = this;
            DontDestroyOnLoad(gameObject);
        }else
        {
            Destroy(gameObject);
        }
        if(objectInstance == null)  objectInstance = this.gameObject;
    }
    public void SceneStart(string sceneName)
    {
        health = statsObject.maxHealth;
        if(sceneName != "Gameplay")
        {
            GetComponent<PlayerInput>().enabled = false;
            stage++;
        }else
        {
            transform.position = Vector3.zero;
            GetComponent<PlayerInput>().enabled = true;
        }
        if(sceneName == "Death" || sceneName == "Victory")
        {
            HudManager.instance.ShowStats(xp, currentGold, level, stage);
            Destroy(gameObject);
        }

        HudManager.instance.SetHealth(health, statsObject.maxHealth);
        HudManager.instance.SetXp(xp, targetXp);
        HudManager.instance.SetGold(currentGold);
    }
    void Update()
    {
        regenTimer += Time.deltaTime;

        AddDamage(Mathf.Floor(regenTimer / (1 / statsObject.healthRegen)));
        regenTimer = regenTimer % (1 / statsObject.healthRegen);

        if(interactingObject != null && PlayerController.instance.interactKeyHeld)
        {
            interactionTime += Time.deltaTime * statsObject.interactSpeed;
            HudManager.instance.ShowInteract(
                true,
                interactScript.interactText, 
                interactScript.interactTime - interactionTime, 
                interactScript.interactTime
            );

            if(interactionTime >= interactScript.interactTime) interactScript.CompleteInteraction();
        }else
        {
            interactionTime = 0f;
            if(interactingObject != null)
            {
                HudManager.instance.ShowInteract(
                    true,
                    interactScript.interactText, 
                    interactScript.interactTime - interactionTime, 
                    interactScript.interactTime
                );
            }
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if(other.CompareTag("Interactable"))
        {
            interactingObject = other.gameObject;
            interactScript = interactingObject.GetComponent<InteractableObject>();
            interactionTime = 0f;

            HudManager.instance.ShowInteract(
                true,
                interactScript.interactText, 
                interactScript.interactTime - interactionTime, 
                interactScript.interactTime
            );
        }
    }
    void OnTriggerExit2D(Collider2D other)
    {
        if(other.gameObject == interactingObject)
        {
            interactingObject = null;
            interactionTime = 0f;

            HudManager.instance.ShowInteract(
                false, 
                "", 
                0f, 
                0f
            );
        }
    }

    public void AddDamage(float damageAdded)
    {
        health += damageAdded;
        
        if(damageAdded < 0) DoHurtUpgrades();        
        if(health <= 0) Kill(); // PLAYER IS DEAD PLAYER IS KILL PLAYER IS DEAD PLAYER IS KILL PLAYER IS DEAD PLAYER IS KILL
        
        if(health > statsObject.maxHealth) health = statsObject.maxHealth;
        HudManager.instance.SetHealth(health, statsObject.maxHealth);

    }
    public void AddXp(float xpAdded)
    {
        // Heat scaling formula is y = (2/9)x + (7/9)
        xp += xpAdded * (LevelManager.instance.intHeat * (2f/9f) + (7f/9f) );

        if(xp >= targetXp) LevelUp();

        HudManager.instance.SetXp(xp, targetXp);
    }
    public void AddGold(float goldAdded)
    {
        currentGold += goldAdded;
        HudManager.instance.SetGold(currentGold);
    }
    public void LevelUp()
    {
        UpgradeManager.instance.NewUpgrades();

        level++;
        targetXp = Mathf.Ceil(Mathf.Pow(level, levelXpScaling) * 100);
    }

    public void ShootProjectile(Quaternion shootDirection)
    {
        attackTime = Time.time + projectile.GetComponent<ProjectileLogic>().attackCooldown / statsObject.attackSpeed;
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

    public void SetWeapon(GameObject newWeapon)
    {
        projectile = newWeapon;
        PlayerController.instance.UpdateWeaponVisuals();
    }

    public void Kill()
    {
        ManageScenes.instance.loadScene("Death");
    }

    public void IncrementStage()
    {
        stage += 1;
    }
}
