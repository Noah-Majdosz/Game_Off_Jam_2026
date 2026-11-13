using UnityEngine;
using UnityEngine.InputSystem;

public class Heaven_Character_Movement : MonoBehaviour
{
    public Heaven_Character_Jump jumpCount;
    public float moveSpeed;
    public float maxMoveSpeed;
    public float setAirDashTime;
    private float airDashTime;   
    private bool airDashing = false;
    public Rigidbody2D my_rb;

    void Start()
    {
        airDashTime = setAirDashTime;
    }

    void Update()
    {
        if (airDashing == true)
        {        
            airDashTime -= Time.deltaTime;
            Debug.Log(airDashTime);
            if (airDashTime <= 0)
            {
                airDashTime = setAirDashTime;
                airDashing = false;
                my_rb.gravityScale = 2;
            }
        }
        if (Input.GetKeyDown(KeyCode.X) && airDashing == false && jumpCount.counter < 3)
        {  
            airDashing = true;
            my_rb.gravityScale = 0;

        }
        if (Input.GetKey(KeyCode.RightArrow) && airDashing == false)
        {
            // Debug.Log("Right Arrow Pressed!");
            my_rb.linearVelocityX = moveSpeed;
        }

        if (Input.GetKey(KeyCode.LeftArrow) && airDashing == false)
        {
            // Debug.Log("Left Arrow Pressed!");
            my_rb.linearVelocityX = -moveSpeed;
        }

        if (Input.GetKeyUp(KeyCode.LeftArrow))
        {
            my_rb.linearVelocityX = 0f;
        }

        if (Input.GetKeyUp(KeyCode.RightArrow))
        {
            my_rb.linearVelocityX = 0f;
        }

    }

    void FixedUpdate()
    {
        if(my_rb.linearVelocity.magnitude > maxMoveSpeed)
        {
            my_rb.linearVelocity = my_rb.linearVelocity.normalized * maxMoveSpeed;
        }
    }
}
