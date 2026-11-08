using UnityEngine;
using UnityEngine.InputSystem;

public class Heaven_Character_Movement : MonoBehaviour
{
    public float moveSpeed;
    public float maxMoveSpeed;
    
    public Rigidbody2D my_rb;


    void Update()
    {
        if (Input.GetKey(KeyCode.RightArrow))
        {
            // Debug.Log("Right Arrow Pressed!");
            my_rb.AddForce(Vector2.right * moveSpeed * Time.deltaTime, ForceMode2D.Impulse);
        }

        if (Input.GetKey(KeyCode.LeftArrow))
        {
            // Debug.Log("Left Arrow Pressed!");
            my_rb.AddForce(Vector2.left * moveSpeed * Time.deltaTime, ForceMode2D.Impulse);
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
