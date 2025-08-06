using Unity.VisualScripting;
using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    public GameObject floatingTextPrefab;

    private float totalEnemyHealth = 20;
    public float currentEnemyHealth;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentEnemyHealth = totalEnemyHealth;
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void TakeDamage(float incomingDamage)
    {
        currentEnemyHealth -= incomingDamage;

        if (floatingTextPrefab != null)
        {
            GameObject textInstance = Instantiate(floatingTextPrefab, transform.position, Quaternion.identity);

            DamagePopUp damagePopUp = textInstance.GetComponent<DamagePopUp>();

            damagePopUp.SetText(incomingDamage.ToString());

            if (incomingDamage >= (0.5 * totalEnemyHealth))
            {
                Debug.Log("Crit!");
                damagePopUp.SetCritColor();
            }
        }


    }
}
