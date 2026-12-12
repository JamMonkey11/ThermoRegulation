using UnityEngine;

[CreateAssetMenu(menuName = "Upgrade/BackProjectile")]
public class BackProjectile : Upgrade
{
    public GameObject projectile;
    public float spread;

    public override void OnAttack(Quaternion attackDirection)
    {
        Vector3 location = PlayerLogic.objectInstance.transform.position;
        float randomSpread = Random.Range(spread/2, -spread/2);
        Quaternion direction = attackDirection * Quaternion.Euler(0f, 0f, 180f + randomSpread);

        Instantiate(projectile, location, direction);
    }
}
