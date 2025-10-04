using UnityEngine;

public class BrickSpawner : MonoBehaviour
{
    public GameObject Brick;
    public float spawnRate = 2f; 
    public Vector3 spawnPosition;
    private Player PlayerScript;

    void Start()
    {
        PlayerScript = GameObject.Find("Player").GetComponent<Player>();
        InvokeRepeating(nameof(SpawnBrick), 1f, spawnRate);
    }

    void SpawnBrick()
    {
        if (PlayerScript.gameOver == false)
        {
            Instantiate(Brick, spawnPosition, Quaternion.identity);
        }
    }
}
