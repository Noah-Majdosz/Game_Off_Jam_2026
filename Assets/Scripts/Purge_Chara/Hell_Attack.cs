using UnityEngine;

public class PlayerAttack : MonoBehaviour
{
    public AudioSource swingSFX;
    public GameObject attackAreaR;
    public GameObject attackAreaL;
    public Heaven_Character_Jump rightCheck;
    

    private bool attacking = false;

    private float timeToAttack = 0.25f;
    private float timer = 0f;



    void Update()
    {
        
        if (Input.GetKeyDown(KeyCode.Z) && attacking == false)
        {
            Attack();
        }

        if (attacking)
        {
            timer += Time.deltaTime;

            if (timer >= timeToAttack)
            {
                timer = 0;
                attacking = false;
                attackAreaR.SetActive(attacking);
                attackAreaL.SetActive(attacking);
            }

        }
    }

    private void Attack()
    {
        if (rightCheck.isRight == true)
        {
            attacking = true;
            attackAreaR.SetActive(attacking);
            swingSFX.Play(); 
        }
        else
        {
            attacking = true;
            attackAreaL.SetActive(attacking);
            swingSFX.Play();
        }
    }
}