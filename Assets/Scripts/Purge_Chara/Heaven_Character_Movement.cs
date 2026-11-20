using UnityEngine;
using UnityEngine.InputSystem;

public class Heaven_Character_Movement : MonoBehaviour
{
    public Heaven_Character_Jump jumpCount;
    public float moveSpeed;
    public float maxMoveSpeed;
    public Rigidbody2D my_rb;
    public GameManager gameManagerBools;


    void Update()
    {
        if (Input.GetKey(KeyCode.RightArrow) && jumpCount.airDashing == false)
        {
            // Debug.Log("Right Arrow Pressed!");
            my_rb.linearVelocityX = moveSpeed;
        }

        if (Input.GetKey(KeyCode.LeftArrow) && jumpCount.airDashing == false)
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
