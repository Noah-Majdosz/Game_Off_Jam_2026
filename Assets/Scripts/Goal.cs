using UnityEngine;

public class Goal : MonoBehaviour
{
    public bool reachedGoal = false;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            reachedGoal = true;
        }
    }
}
