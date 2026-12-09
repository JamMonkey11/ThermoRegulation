using UnityEngine;

public class PlayerLogic : MonoBehaviour
{
    // Manage upgrades here 
    public float health;
    public Vector2 movementSpeed;
    public GameObject projectile;

    public static PlayerLogic logicInstance {get; private set;}
    public static GameObject objectInstance {get; private set;}


    void Awake()
    {
        if(logicInstance == null)  logicInstance = this;
        if(objectInstance == null)  objectInstance = this.gameObject;
    }
    void Start()
    {
        HudManager.instance.SetHealth(health, 100f);
    }

    public void TakeDamage(float damageTaken)
    {
        health -= damageTaken;
        HudManager.instance.SetHealth(health, 100f);
        
        if(health <= 0) Debug.Log("PLAYER IS DEAD PLAYER IS KILL PLAYER IS DEAD PLAYER IS KILL PLAYER IS DEAD PLAYER IS KILL");
    }

    public void ShootProjectile(Quaternion shootDirection)
    {
        GameObject newProjectile = Instantiate(projectile, transform.position, shootDirection);
    }
}
