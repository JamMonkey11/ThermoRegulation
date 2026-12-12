using UnityEngine;

public class EnemyLogic : MonoBehaviour
{ //
    [SerializeField] float startingHealth, movementSpeed, attackSpeed;
    [SerializeField] float heatMovementSpeed, heatAttackSpeed, heatDamage; 
    [SerializeField] GameObject projectile;

    [SerializeField] float chaseMaxDistance, chaseMinDistance, fleeDistance, attackDistance; // Chase must be greater than attack
    [SerializeField] bool attackWhileFleeing;

    private float currentHealth, nextAttack = 0;
    private bool chasingPlayer, fleeingPlayer, attackingPlayer;

    Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;


    public float xpValue, goldValue;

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
        spriteRenderer = this.GetComponent<SpriteRenderer>();
    }

    void FixedUpdate()
    {
        chasingPlayer = attackingPlayer = fleeingPlayer = false;

        Vector3 playerPosition = PlayerLogic.objectInstance.transform.position;
        Vector2 normalizedRelativePosition = (playerPosition - transform.position).normalized; // Vector with length 1

        LayerMask sightMask = LayerMask.GetMask("Player", "Environment"); // Enemy can only see Player & Environment

        // playerSight is a raycast from current position to the player
        RaycastHit2D playerSight = Physics2D.Raycast(transform.position, normalizedRelativePosition, chaseMaxDistance, sightMask);

        if(playerSight)
        {
            GameObject hitObject = playerSight.collider.gameObject;
            if(hitObject.tag == "Player")
            {
                float playerDistance = playerSight.distance;
                fleeingPlayer = playerDistance <= fleeDistance;
                if(!fleeingPlayer) chasingPlayer = playerDistance <= chaseMaxDistance && playerDistance > chaseMinDistance;
                if(!(fleeingPlayer && !attackWhileFleeing)) attackingPlayer = playerDistance <= attackDistance;
            }
        }

        if(fleeingPlayer) rb.AddForce(-normalizedRelativePosition * movementSpeed - normalizedRelativePosition * (heatMovementSpeed * LevelManager.instance.intHeat));
        if(chasingPlayer) rb.AddForce(normalizedRelativePosition * movementSpeed + normalizedRelativePosition * (heatMovementSpeed * LevelManager.instance.intHeat));
        if(attackingPlayer && nextAttack <= Time.time)
        {
            float fireDirection = Mathf.Atan2(normalizedRelativePosition.y, normalizedRelativePosition.x) * Mathf.Rad2Deg;

            GameObject newProjectile = Instantiate(
                projectile, transform.position, 
                Quaternion.AngleAxis(fireDirection, Vector3.forward)
            );
            newProjectile.GetComponent<ProjectileLogic>().AddDamage(heatDamage * LevelManager.instance.intHeat);

            nextAttack = Time.time + attackSpeed + (heatAttackSpeed * LevelManager.instance.intHeat);
        }

        if(rb.linearVelocity.x < 0)
        {
            spriteRenderer.flipX = true;
        }
        else if(rb.linearVelocity.x > 0)
        {
            spriteRenderer.flipX = false;
        }
    }

    void OnDestroy()
    {
        PlayerLogic.logicInstance.AddXp(xpValue);
        PlayerLogic.logicInstance.AddGold(goldValue);
    }
}
