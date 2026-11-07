using UnityEngine;

public class Cloud_Script : MonoBehaviour
{
    public Rigidbody2D playerRB;
    public float cloudBounce = 15;
    public Heaven_Character_Jump playerBools;

    // Update is called once per frame
    void FixedUpdate()
    {
        if (playerBools.onCloud == true)
        {
            playerRB.linearVelocity = new Vector3(0, cloudBounce, 0);
        }
    }
}
