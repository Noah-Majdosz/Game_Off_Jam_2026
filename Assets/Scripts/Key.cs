using UnityEngine;

public class Key : MonoBehaviour
{
    public bool switchActivated;

    public void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "AttackZone")
        {
            switchActivated = true;
        }
    }
}
