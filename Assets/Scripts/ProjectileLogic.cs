using System.Runtime.CompilerServices;
using UnityEngine;

public class ProjectileLogic : MonoBehaviour
{ 
    [SerializeField] bool friendly; // Friendly projectiles hurt enemies not player, unfriendly projectiles do the opposite
    [SerializeField] bool persistOnNoPierce; // Should the projectile be destroyed or stay there as visual only 
    [SerializeField] private int pierce; // Pierce is how many targets can be hit before disappearing, -1 for infinite
    [SerializeField] private float damageDealt, movementSpeed, lifeSpan, startingOffset, knockbackStrength; // LifeSpan in seconds
    public float attackCooldown;

    private int targetsHit;

    void Start()
    {
        transform.position += transform.right * startingOffset; // transform.right is forwards based on rotation
        Destroy(this.gameObject, lifeSpan); // Destroy this object after lifeSpan seconds
    }

    void FixedUpdate()
    {
        transform.position += transform.right * movementSpeed * Time.fixedDeltaTime;
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        Debug.Log("AHSDH<Dhf,m ");
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        GameObject otherObject = other.gameObject;

        if(otherObject.tag == "Environment") pierce = 0;
        Debug.Log(otherObject.tag);

        if(friendly)
        {
            if(otherObject.tag == "Enemy")
            {
                --pierce;
                // If the other object has EnemyLogic component... (referenced with the otherScript variable) 
                if(otherObject.TryGetComponent<EnemyLogic>(out EnemyLogic otherScript))
                {
                    Vector2 knockbackForce = transform.right * knockbackStrength; // Knockback in movement direction 
                    otherScript.TakeDamage(damageDealt, knockbackForce); // Deal damage to target
                }
            }
        }else
        {
            if(otherObject.tag == "Player") 
            {
                --pierce;
                PlayerLogic.logicInstance.AddDamage(-damageDealt);
            }
        }
        
        if(pierce == 0)
        {
            if(!persistOnNoPierce)
            {
                Destroy(this.gameObject); // Remember private void OnDestroy()
            }
            else
            {
                // If there is a Collider2D component... (referenced with the thisCollider variable) 
                if(this.gameObject.TryGetComponent<Collider2D>(out Collider2D thisCollider))
                {
                    Destroy(thisCollider); 
                }
            }
        }
    }
    public void AddDamage(float damageAdded)
    {
        damageDealt += damageAdded;
    }
}
