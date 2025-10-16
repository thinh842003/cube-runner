using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    public float jump;

    Rigidbody2D rgb;

    bool isGround;

    GameController temp_GC;

    public AudioSource AuS;

    public AudioClip jumpsound;
    public AudioClip Gameoversound;
    // Start is called before the first frame update
    void Start()
    {
        rgb = GetComponent<Rigidbody2D>();
        temp_GC = FindObjectOfType<GameController>();
    }

    // Update is called once per frame
    void Update()
    {
        bool isJump = Input.GetKeyDown(KeyCode.Space);

        if(isJump && isGround)
        {
            rgb.AddForce(Vector2.up * jump);
            isGround = false;
            
            if(AuS && jumpsound)
            {
                AuS.PlayOneShot(jumpsound);
            }
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGround = true;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Obstacle"))
        {
            if(AuS && Gameoversound && !temp_GC.GetGameover())
            {
                AuS.PlayOneShot(Gameoversound);
            }

            temp_GC.SetGameover(true);  
        }
    }

    public void Jump()
    {
        if(!isGround)
        {
            return;
        }

        rgb.AddForce(Vector2.up * jump);
        isGround = false;

        if (AuS && jumpsound)
        {
            AuS.PlayOneShot(jumpsound);
        }
    }
}
