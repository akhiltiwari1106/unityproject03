using UnityEngine;

public class Background : MonoBehaviour
{
    private float speed = 8f;
    private float StartX = 28f;
    private float EndX = -28f;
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


            if (transform.position.x <= EndX)
            {
                Vector3 restart = transform.position;
                restart.x = StartX;
                transform.position = restart;
            }
        }

    }
}
