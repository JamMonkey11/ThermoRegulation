using UnityEngine;

public class EnemyLogic : MonoBehaviour
{
    [SerializeField] float startingHealth, movementSpeed, attackSpeed;
    [SerializeField] GameObject projectile;

    [SerializeField] float chaseDistance, attackDistance; // Chase must be greater than attack

    private float currentHealth;
    private bool chasingPlayer, attackingPlayer;
    Rigidbody2D rb;

    public void TakeDamage(float damageTaken, Vector2 knockbackForce)
    {
        currentHealth -= damageTaken;
        if(currentHealth <= 0) // enemy is kil
        { 
            Destroy(this.gameObject); // Remember private void OnDestroy()
        }else
        {
            rb.AddForce(knockbackForce);
        }
    }

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        currentHealth = startingHealth;
    }

    void FixedUpdate()
    {
        chasingPlayer = attackingPlayer = false;

        Vector3 playerPosition = PlayerController.instance.gameObject.transform.position;
        Vector2 normalizedRelativePosition = (playerPosition - transform.position).normalized; // Vector with length 1

        LayerMask sightMask = LayerMask.GetMask("Player", "Environment"); // Enemy can only see Player & Environment

        // playerSight is a raycast from current position to the player
        RaycastHit2D playerSight = Physics2D.Raycast(transform.position, normalizedRelativePosition, chaseDistance, sightMask);

        if(playerSight)
        {
            GameObject hitObject = playerSight.collider.gameObject;
            if(hitObject.tag == "Player")
            {
                chasingPlayer = playerSight.distance <= chaseDistance; 
                attackingPlayer = playerSight.distance <= attackDistance;
            }
        }

        if(chasingPlayer) rb.AddForce(normalizedRelativePosition * movementSpeed);
        if(attackingPlayer) return; // Attack player
    }
}
