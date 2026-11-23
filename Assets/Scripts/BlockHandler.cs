using UnityEngine;

public class BlockHandler : MonoBehaviour

{
    public Key keyBools;
    public GameObject block;
    public Demon_Health HP;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    // Update is called once per frame
    void Update()
    {
        if (keyBools.switchActivated == true)
        {
            block.SetActive(false);
        }

        if (HP.Health <= 0)
        {
            keyBools.switchActivated = false;
            block.SetActive(true);
        }
        
    }
}
