using Unity.VisualScripting;
using UnityEngine;

public class Hell_Character_Movement : MonoBehaviour
{
    public float moveSpeed = 5;

    private Rigidbody2D rb;
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    
    void Update()
    {
        if (Input.GetKey(KeyCode.RightArrow))
        {
            // Debug.Log("Right Arrow Pressed!");
            rb.AddForce(Vector2.right * moveSpeed * Time.deltaTime, ForceMode2D.Impulse);
        }

        else if (Input.GetKey(KeyCode.LeftArrow))
        {
            // Debug.Log("Left Arrow Pressed!");
            rb.AddForce(Vector2.left * moveSpeed * Time.deltaTime, ForceMode2D.Impulse);
        }
    }
}
