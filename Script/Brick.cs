using UnityEngine;

public class Brick : MonoBehaviour
{

    private float speed = 20f;
    private Player PlayerScript;
    
    void Start()
    {
        PlayerScript = GameObject.Find("Player").GetComponent<Player>();
        
    }

    
    void Update()
    {
        if (PlayerScript.gameOver == false)
        {
            transform.Translate(Vector3.left * speed * Time.deltaTime);
        }

        if (transform.position.x < -15)
        {
            Destroy(gameObject);
        }
        
        
    }
}
