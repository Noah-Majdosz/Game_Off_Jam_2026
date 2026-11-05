using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEditor.Experimental.AssetDatabaseExperimental.AssetDatabaseCounters;

public class Heaven_Character_Jump : MonoBehaviour
{
    public Rigidbody2D my_rb;
    public int counter;
    public float timePassed;
    public float jumpForce;
    public bool canJump;
    

    void Update()
    {

        if (canJump == true)
        {
            if (Keyboard.current.upArrowKey.wasPressedThisFrame)
            {
                my_rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
                counter += 1;
            }
        }
        if (counter >= 3)
        {
            canJump = false;
            timePassed += Time.deltaTime;
            if (timePassed >= 3f)
           {
                canJump = true;
                timePassed = 0f;
                counter = 0;
            }
        }
    }
}
