using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class Attacking : MonoBehaviour
{
    public GameObject projectilePrefab;
    private Movement movementScript;
    public Collider2D currentTarget;
    private InputAction rightClick;
    public LayerMask enemyLayer;
    public float playerBaseDamage;
    public float playerAttackStartTime;
    public float playerAttackCooldownBase;
    public float playerAttackWindUpBase;
    public float playerAttackFinalTime;
    public bool isWindingUp;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy"))
        {
            Debug.Log("Enemy detected.");
            CancelAttackWindup();
            currentTarget = other;
            StartAttackWindup();
        }
    }

    void Awake()
    {
        movementScript = GetComponent<Movement>();
    }

    void Start()
    {
        rightClick = InputSystem.actions.FindAction("Mouse Right Click");
        playerBaseDamage = 2f;
        playerAttackCooldownBase = 0f;
        playerAttackWindUpBase = 2.5f;
    }

    // Update is called once per frame
    void Update()
    {
        if (currentTarget != null)
        {
            if (Vector3.Distance(transform.position, currentTarget.transform.position) > 6)
            {
                currentTarget = null;
            }
        }
        if (rightClick.IsPressed())
            {
                if (isWindingUp)
                {
                    if (Time.time >= playerAttackFinalTime)
                    {
                        PlayerAttack();
                    }
                }
                else
                {
                    if (Time.time >= playerAttackFinalTime + playerAttackCooldownBase)
                    {
                        StartAttackWindup();
                    }
                    else
                    {
                        Debug.Log("The shot hasn't been wound up.");
                    }
                }
            }
    }

    void StartAttackWindup()
    {
        Debug.Log("Starting wind up.");
        playerAttackFinalTime = Time.time + playerAttackWindUpBase;
        isWindingUp = true;
    }

    void CancelAttackWindup()
    {
        Debug.Log("Wind up cancelled.");
        playerAttackStartTime = Time.time + playerAttackCooldownBase;
        isWindingUp = false;
    }

    void PlayerAttack()
    {
        Vector3 projectileSpawnPosition = transform.position;
        Vector3 projectileDirection = (currentTarget.transform.position - projectileSpawnPosition).normalized;
        GameObject projectileInstance = Instantiate(projectilePrefab, projectileSpawnPosition, Quaternion.identity);
        if (projectileInstance.TryGetComponent<Projectile>(out Projectile Projectile))
        {
            Projectile.SetDirection(projectileDirection);
            Projectile.baseDamage = playerBaseDamage;
        }
        Debug.Log("Shot fired!");
        isWindingUp = false;
        playerAttackStartTime = Time.time + playerAttackCooldownBase;

    }

   /* void GetLineOfSight()
      {
          // Define the ray starting at this object's position, going forward
              Debug.DrawRay(transform.position, transform.forward * 100f, Color.red, 1f);
              Ray ray = new Ray(transform.position, (transform.position));

              // Perform the raycast
              if (Physics.Raycast(ray, out RaycastHit hitInfo, 100f, enemyLayer))
              {
                  // Check if the object we hit is tagged "Enemy"
                  if (hitInfo.collider.CompareTag("Enemy"))
                  {
                      Debug.Log("Raycast hit an enemy: " + hitInfo.collider.name);

                      if (hitInfo.collider.TryGetComponent<EnemyHitbox>(out EnemyHitbox enemyHealth))
                      {
                          enemyHealth.TakeDamage(playerBaseDamage);
                      }
                  }
              }
      }
      */
}
