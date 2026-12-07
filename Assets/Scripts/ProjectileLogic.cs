using Unity.VisualScripting;
using UnityEngine;

public class ProjectileLogic : MonoBehaviour
{
    public float damageDealt; 
    public bool friendly; // Friendly projectiles hurt enemies not player, unfriendly projectiles do the opposite
    [SerializeField] private int pierce; // Pierce is how many targets can be hit before disappearing
    [SerializeField] private float movementSpeed, lifeSpan, startingOffset; // LifeSpan in seconds

    private int targetsHit;

    void Start()
    {
        transform.position += transform.right * startingOffset;
        Destroy(this.gameObject, lifeSpan); // destroy this object after lifeSpan seconds
    }

    void FixedUpdate()
    {
        if(pierce <= 0)
        {
            Destroy(this.gameObject);
        }
        transform.position += transform.right * movementSpeed;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        GameObject otherObject = other.gameObject;
        Debug.Log(otherObject.tag);
        if(friendly)
        {
            if(otherObject.tag == "Enemy")
            {
                --pierce; 
                Debug.Log(otherObject);
            }
        }else
        {
            if(otherObject.tag == "Player")
            {
                --pierce; 
            }
        }
    }
}
