using UnityEngine;

public class CameraMovement : MonoBehaviour
{
    public GameObject player;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (player.GetComponent<Attacking>().currentTarget != null)
        {
            Vector3 meanPoint;
            meanPoint.x = (player.transform.position.x * 8 + player.GetComponent<Attacking>().currentTarget.transform.position.x * 2) / 10;
            meanPoint.y = (player.transform.position.y * 8 + player.GetComponent<Attacking>().currentTarget.transform.position.y * 2) / 10;
            meanPoint.z = -10;
            transform.position = meanPoint;
        }
        else
        {
            transform.position = new Vector3(player.transform.position.x, player.transform.position.y, -10);
        }
    }
}
