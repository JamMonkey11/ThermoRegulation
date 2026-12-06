using Unity.VisualScripting;
using UnityEngine;

public class ProjectileLogic : MonoBehaviour
{
    public float damageDealt; 
    public bool friendly; // Friendly projectiles hurt enemies not player, unfriendly projectiles do the opposite
    [SerializeField] private int pierce; // Pierce is how many targets can be hit before disappearing
    [SerializeField] private float movementSpeed, lifeSpan, startingOffset; // lifeSpan in seconds

    private int targetsHit;

    void Start()
    {
        transform.position += transform.right * startingOffset;
        Destroy(this.gameObject, lifeSpan); // destroy this object after lifeSpan seconds
    }
}
