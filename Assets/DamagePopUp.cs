using UnityEngine;
using TMPro;

public class DamagePopUp : MonoBehaviour
{
    public TextMeshProUGUI textMesh;
    private Vector3 velocity;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void SetText(string value)
    {
        textMesh.text = value;
    }

    public void SetCritColor()
    {
        textMesh.color = new Color(220f,0f,0f);
    }
        
    void Start()
    {
        //textMesh.color = new Color(255f, 255f, 255f);

        velocity = new Vector3(Random.Range(-1f, 1f), 3f, 0f);

        Destroy(gameObject, 1f);
    }

    // Update is called once per frame
    void Update()
    {
        transform.position += velocity * Time.deltaTime;
    }
}
