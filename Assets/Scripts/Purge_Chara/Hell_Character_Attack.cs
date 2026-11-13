using UnityEngine;

public class Hell_Character_Attack : MonoBehaviour
{
    private GameObject attackArea = default;

    bool attacking = false;

    private float timeToAttack = 0.25f;
    private float timer = 0;
    void Start()
    {
        attackArea = transform.GetChild(0).gameObject;

    }

    
    void Update()
    {
        if (Input.GetKey(KeyCode.Z))
        {
            Attack();
        }

        if (attacking == true)
        {
            timer += Time.deltaTime;

            if (timer >= timeToAttack) 
            {
                timer = 0;
                attacking = false;
                attackArea.SetActive(attacking);
            }
        }
    }

    private void Attack() 
    {
        //Debug.Log("Attacking");
        attacking = true;
        attackArea.SetActive(attacking);
    }

}
