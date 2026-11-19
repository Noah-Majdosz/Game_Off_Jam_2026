using UnityEngine;

public class Cloud_Script : MonoBehaviour
{
    public Rigidbody2D playerRB;
    public float cloudBounce = 15;
    public Animator animations;
    private bool playJump;
    private float jumpTime = 0.3f;
    public Heaven_Character_Jump playerBools;
    public AudioSource cloudSFX;

    // Update is called once per frame
    void FixedUpdate()
    {
        if (playerBools.onCloud == true)
        {
            playerRB.linearVelocity = new Vector3(0, cloudBounce, 0);
            playJump = true;
            cloudSFX.Play();
        }

        if (playJump == true)
        {
            animations.Play("Jump_Bouncy_Cloud_Smallanim");
            jumpTime -= Time.deltaTime;
        }

        if (jumpTime <= 0)
        {
            playJump = false;
            animations.Play("Idle_Bouncy_Cloud_Small");
            jumpTime = 0.3f;
        }

    }
}
