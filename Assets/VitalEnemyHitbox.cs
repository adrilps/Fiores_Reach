using UnityEngine;

public class VitalEnemyHitbox : MonoBehaviour
{
    public EnemyHealth enemyHealth;
    //public GameObject floatingTextPrefab;

    public float enemyHitboxSize;
    public float vitalDamageMultiplier;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        enemyHitboxSize = 3f;
        vitalDamageMultiplier = 5f;
    }

    // Update is called once per frame
    void Update()
    {

    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Projectile"))
        {
            Projectile incomingProjectile = collision.GetComponent<Projectile>();

            Debug.Log("Critical hit! " + (incomingProjectile.baseDamage * vitalDamageMultiplier));

            enemyHealth.TakeDamage(incomingProjectile.baseDamage*vitalDamageMultiplier);

             /*GameObject textInstance = Instantiate(floatingTextPrefab, transform.position, Quaternion.identity);

            floatingTextPrefab floatingText = textInstance.GetComponent<FloatingText>();

            floatingText.SetText(damage.ToString());
            */

            incomingProjectile.DestroySelf();

            Debug.Log("Enemy's health is now " + enemyHealth.currentEnemyHealth);
        }
    }

}
