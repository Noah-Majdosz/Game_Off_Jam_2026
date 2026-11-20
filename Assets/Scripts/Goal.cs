using UnityEngine;

public class Goal : MonoBehaviour
{
    public SpriteRenderer goalSR;
    public Sprite heavenClosed;
    public Sprite heavenOpened;
    public Sprite hellClosed;
    public Sprite hellOpened;
    public CameraShift areaCheck;

    public bool reachedGoal = false;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            reachedGoal = true;
        }
    }

    private void Update()
    {
        if (areaCheck.inHeaven == true && reachedGoal == false)
        {
            goalSR.sprite = heavenClosed;
        }

        if (areaCheck.inHeaven == false && reachedGoal == false)
        {
            goalSR.sprite = hellClosed;
        }

        if (areaCheck.inHeaven == true && reachedGoal == true)
        {
            goalSR.sprite = heavenOpened;
        }

        if (areaCheck.inHeaven == false && reachedGoal == true)
        {
            goalSR.sprite = hellOpened;
        }
    }
}
