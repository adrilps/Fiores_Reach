using UnityEngine;

public class Projectile : MonoBehaviour
{
    public float speed = 15f;
    private Vector3 moveDirection;
    public float baseDamage;

    // This function will be called by the enemy to tell the projectile where to go
    public void SetDirection(Vector3 direction)
    {
        moveDirection = direction.normalized;
    }

    void Update()
    {
        // Move the projectile forward
        if (moveDirection != Vector3.zero)
        {
            transform.position += moveDirection * speed * Time.deltaTime;
        }

        // Optional: Destroy the projectile after some time to clean up the scene
        //Destroy(gameObject, 5f);
    }

    public void DestroySelf()
    {
        Destroy(this.gameObject);
    }
}