using UnityEngine;

public class Taps : MonoBehaviour
{
    public GameObject tapText;
    private bool gameStarted = false;
    
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (!gameStarted && Input.GetKeyDown(KeyCode.Space))
        {
            gameStarted = true;
            tapText.SetActive(false);
        }
        
    }
}
