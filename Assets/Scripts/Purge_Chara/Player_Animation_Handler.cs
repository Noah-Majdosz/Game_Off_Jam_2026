using UnityEngine;

public class Player_Animation_Handler : MonoBehaviour
{
    public Animator playerAnimations;
    public Heaven_Character_Jump playerBools;
    public Demon_Health HP;
    public Rigidbody2D playerRB;
    public SpriteRenderer playerSR;
    private bool attacking = false;
    private float attackTime = 0.6f;
    public GameManager gameManagerBools;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {
    if (HP.Health > 0)
    {
        if (attacking == false && playerBools.airDashing == false)
        {
            if (!Input.GetKey(KeyCode.LeftArrow) && !Input.GetKey(KeyCode.RightArrow) && playerRB.linearVelocityY == 0f)
            {
                playerAnimations.Play("Purge_Chara_Stand");
            }
            if ((playerRB.linearVelocityX > 0f || playerRB.linearVelocityX < 0f) && playerRB.linearVelocityY == 0f)
            {
                playerAnimations.Play("Purge_Chara_Walk");
            }
            if ((Input.GetKeyDown(KeyCode.UpArrow) || playerBools.onCloud == true) && playerBools.counter < 2)
            {
                playerAnimations.Play("Purge_Chara_Jump");
            }
            if (playerRB.linearVelocityY < 0f)
            {
                playerAnimations.Play("Purge_Chara_Fall");
            }
        }

        if (playerBools.airDashing == true)
        {
            playerAnimations.Play("Purge_Chara_Airdash");
        }


        if (Input.GetKeyDown(KeyCode.Z) && playerBools.airDashing == false)
        {
            playerAnimations.Play("Purge_Chara_Attack");
            attacking = true;
        }
        if (attacking == true)
        {
            attackTime -= Time.deltaTime;
            if (attackTime <= 0f)
            {
                attackTime = 0.6f;
                attacking = false;
            }
        }
        Flip_Sprite();
    }
    }
    void Flip_Sprite()
    {
        if (Input.GetKeyDown(KeyCode.LeftArrow))
        {
            playerSR.flipX = true;
        }
        if (Input.GetKeyDown(KeyCode.RightArrow))
        {
            playerSR.flipX = false;
        }
    }

}
