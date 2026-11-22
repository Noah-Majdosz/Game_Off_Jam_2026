using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
using static UnityEditor.Experimental.AssetDatabaseExperimental.AssetDatabaseCounters;

public class Heaven_Character_Jump : MonoBehaviour
{
    public Rigidbody2D my_rb;
    public AudioSource airDashSFX;
    public AudioSource jumpSFX;
    public GameManager gameManagerBools;
    public Demon_Health HP;
    public int counter;
    public  bool canAirDash;
    public float timePassed;
    public float timeThreshold;
    public float jumpForce;
    public float airDashForce;
    public bool canJump;
    public bool grounded;
    public bool onCloud;
    public bool isRight = true;
    private bool justLeft = false;
    private float airDashTime = 0.3f;   
    public bool airDashing = false;


    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == ("Ground") || collision.gameObject.tag == ("Enemy"))
        {
            Vector3 normal = collision.GetContact(0).normal;
            if (normal == Vector3.up)
            {
                counter = 0;
                canJump = true;
                canAirDash = true;
                grounded = true;
                Debug.Log("grounded");
            }
        }
    
        if (collision.gameObject.tag == ("Cloud"))
        {
            Vector3 normal = collision.GetContact(0).normal;
            if (normal == Vector3.up)
            {
                counter = 0;
                onCloud = true;
                canJump = true;
                canAirDash = true;
                print("on a cloud");
            }
        }

        if (collision.gameObject.tag == ("DeathZone"))
        {
            canJump = true;
            canAirDash = true;
            HP.Health = 0;                                                                        
        }
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.gameObject.tag == ("Ground") || collision.gameObject.tag == ("Enemy"))
        {
            Vector3 normal = collision.GetContact(0).normal;
            if (normal == Vector3.up)
            {
                counter = 0;
                canJump = true;
                canAirDash = true;
                grounded = true;
                Debug.Log("grounded");
            }
        }
    
    }
    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.tag == ("Ground") || collision.gameObject.tag == ("Enemy"))
        {
            counter = 1;
            grounded = false;
            justLeft = true;
            Debug.Log("UNgrounded");
        }

        if (collision.gameObject.tag == ("Cloud"))
        {
            onCloud = false;
            justLeft = true;
            print("off a cloud");
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == ("DeathZone"))
        {
            canJump = true;
            canAirDash = true;
            HP.Health = 0;                                                                            
        }
    }
    void LateUpdate()
    {
    if (HP.Health > 0)
    {
        // if (justLeft == true)
        // {
        //     my_rb.AddForce(Vector2.down * Time.deltaTime, ForceMode2D.Impulse);
        //     justLeft = false;
        // }
        if (Input.GetKey(KeyCode.RightArrow))
        {
            isRight = true;
        }
        if (Input.GetKey(KeyCode.LeftArrow))
        {
            isRight = false;
        }

        if (canJump == true)
        {
            if (Keyboard.current.upArrowKey.wasPressedThisFrame)
            {
                my_rb.linearVelocityY = jumpForce;
                // my_rb.AddForce(Vector2.up * jumpForce * Time.deltaTime, ForceMode2D.Impulse);
                counter += 1;
                jumpSFX.Play();
            }
        }

        if (canAirDash == true)
        {
            if (Keyboard.current.xKey.wasPressedThisFrame && grounded == false)
            {
                if (Input.GetKeyDown(KeyCode.X) && airDashing == false && canAirDash == true)
                {  
                    airDashing = true;
                    my_rb.gravityScale = 0;
                }
                if (isRight == true)
                {
                    my_rb.linearVelocityX = my_rb.linearVelocityX + airDashForce;
                    airDashSFX.Play();
                    canAirDash = false;
                }
                if (isRight == false)
                {
                    my_rb.linearVelocityX = my_rb.linearVelocityX - airDashForce;
                    airDashSFX.Play();
                    canAirDash = false;
                }
            }

        }
        if (airDashing == true)
        {        
            airDashTime -= Time.deltaTime;
            if (airDashTime <= 0)
            {
                airDashTime = 0.3f;
                airDashing = false;
                my_rb.gravityScale = 2;
            }
         }
        
        if (counter >= 2)
        {
            counter = 2;
            canJump = false;
            // timePassed += Time.deltaTime;
            // if (timePassed >= timeThreshold)
            // {
            //     canJump = true;
            //     timePassed = 0f;
            //     counter = 0;
            // }
        }
    }
    }
}

