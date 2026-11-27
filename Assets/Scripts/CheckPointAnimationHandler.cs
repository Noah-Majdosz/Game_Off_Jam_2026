using UnityEngine;

public class CheckPointAnimationHandler : MonoBehaviour
{
    public Animator animations;
    public BoxCollider2D collider;
    public AudioSource sfx;
    private float playTime = 0.6f;
    private bool passedCheckpoint = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        animations.Play("Checkpoint_Unpassed");
    }

    void Update()
    {
        if (passedCheckpoint == true && playTime > 0)
        {
            playTime -= Time.deltaTime;
            animations.Play("Checkpoint_Passed");
        }

        if (playTime <= 0)
        {
            animations.Play("Checkpoint_Passed_Idle");
        }
    }

    public void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == ("Player") && passedCheckpoint == false)
        {
            collider.isTrigger = true;
            passedCheckpoint = true;
            sfx.Play();
        }
    }
}
