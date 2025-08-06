using UnityEngine;

public class RegularEnemyHitbox : MonoBehaviour
{
    public EnemyHealth enemyHealth;
    public float enemyHitboxSize;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        enemyHitboxSize = 3f;
    }

    // Update is called once per frame
    void Update()
    {

    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Projectile"))
        {
            Debug.Log("projectile hit");
            Projectile incomingProjectile = collision.GetComponent<Projectile>();

            enemyHealth.TakeDamage(incomingProjectile.baseDamage);

            incomingProjectile.DestroySelf();

            Debug.Log("Enemy's health is now" + enemyHealth.currentEnemyHealth);
        }
    }
}
