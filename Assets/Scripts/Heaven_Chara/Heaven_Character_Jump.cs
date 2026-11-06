using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEditor.Experimental.AssetDatabaseExperimental.AssetDatabaseCounters;

public class Heaven_Character_Jump : MonoBehaviour
{
    public Rigidbody2D my_rb;
    public AudioSource airDashSFX;
    public int counter;
    public float timePassed;
    public float timeThreshold;
    public float jumpForce;
    public bool canJump;
    public bool grounded;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        grounded = true;
        print("grounded");
    }
    private void OnCollisionExit2D(Collision2D collision)
    {
        grounded = false;
    }

    void Update()
    {

        if (canJump == true)
        {
            if (Keyboard.current.upArrowKey.wasPressedThisFrame)
            {
                my_rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
                counter += 1;
                airDashSFX.Play();
            }
            if (Keyboard.current.spaceKey.wasPressedThisFrame && grounded == false)
            {
                my_rb.AddForce(Vector2.right * 2000 * Time.deltaTime, ForceMode2D.Impulse);
                airDashSFX.Play();
            }
        }
        if (counter >= 3)
        {
            canJump = false;
            timePassed += Time.deltaTime;
            if (timePassed >= timeThreshold)
           {
                canJump = true;
                timePassed = 0f;
                counter = 0;
            }
        }
    }
}
