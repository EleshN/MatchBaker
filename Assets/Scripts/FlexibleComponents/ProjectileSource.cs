using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ProjectileSource : MonoBehaviour
{
    [SerializeField] Transform projectileOrigin;
    //I suggest using a child gameobject if trying to aim in a constant place
    //  such as always in front of you
    [SerializeField] Transform target;
    //The time between selecting a target and shooting towards that target
    //  for example, if you are trying to shoot at "wherever the player was
    //  half a second ago," set this to 0.5.
    [SerializeField] float delayInSeconds = 0;

    [Header("Projectile Params")]
    [SerializeField] GameObject projectilePrefab;
    [SerializeField] Projectile.ProjectileType projectileType;

    public void ShootProjectile()
    {
        StartCoroutine(shootProjectileWithDelay());
    }

    private IEnumerator shootProjectileWithDelay()
    {
        Vector3 targetPos = target.position;
        yield return new WaitForSeconds(delayInSeconds);
        GameObject proj = Instantiate(projectilePrefab, projectileOrigin.position, Quaternion.identity);
        proj.GetComponent<Projectile>().Init(targetPos, projectileType);

        Physics2D.IgnoreCollision(proj.GetComponent<Collider2D>(), GetComponent<Collider2D>());
    }
}
