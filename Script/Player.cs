using UnityEngine;


public class Player : MonoBehaviour
{
    private Rigidbody playerRb;
    private Animator playerAnim;
    public ParticleSystem explosionParticle;
    public ParticleSystem dirtParticle;
    private float jumpForce = 15f;
    public bool playerOnGround = true;
    public float gravityModifier;
    public bool gameOver = false;
    
    



    void Start()
    {   
        playerRb = GetComponent<Rigidbody>();
        playerAnim = GetComponent<Animator>();
        Physics.gravity *= gravityModifier;
        
    }




    void Update()
    {
        if (Input.GetKeyDown(KeyCode.UpArrow) && playerOnGround && gameOver == false)
        {
            playerRb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            playerOnGround = false;
            playerAnim.SetTrigger("Jump_trig");
            dirtParticle.Stop();
        }

    }

    private void OnCollisionEnter(Collision collision)
    {

        if (collision.gameObject.CompareTag("Ground"))
        {
            playerOnGround = true;
            dirtParticle.Play();

        }
        else if (collision.gameObject.CompareTag("brick"))
        {
            Debug.Log("GameOver");
            gameOver = true;
            dirtParticle.Stop();
            playerAnim.SetBool("Death_b", true);
            playerAnim.SetInteger("DeathType_int", 1);
            explosionParticle.Play();
            
        }
    }
    
    
}
