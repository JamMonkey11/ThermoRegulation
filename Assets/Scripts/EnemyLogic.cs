using UnityEngine;

public class EnemyLogic : MonoBehaviour
{
    [SerializeField] float startingHealth, movementSpeed, attackSpeed;
    [SerializeField] GameObject projectile;
    private float currentHealth;

    void Awake()
    {
        currentHealth = startingHealth;
    }
    public void TakeDamage(float damageTaken, Vector2 knockbackForce)
    {
        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        currentHealth -= damageTaken;
        if(currentHealth <= 0) // enemy is kil
        { 
            Destroy(this.gameObject); // Remember private void OnDestroy()
        }else
        {
            rb.AddForce(knockbackForce);
        }
    }
}
