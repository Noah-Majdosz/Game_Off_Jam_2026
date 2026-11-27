using UnityEngine;

public class Hell_Crumbling_Platform : MonoBehaviour
{
    public float crumbleTime;
    public float respawnTime = 1f;
    public BoxCollider2D collider;
    public Animator animations;
    private bool crumbling;
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public void Start()
    {
        animations.Play("Hell_Crumbling_Idle");
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == ("Player"))
        {
            Vector3 normal = collision.GetContact(0).normal;
            if (normal == Vector3.down)
            {
                crumbling = true;
                Debug.Log("CRUMBLING");
            }
        }
    }

    private void Update()
    {
        if (crumbling == true && crumbleTime > 0)
        {
            crumbleTime -= Time.deltaTime;
            animations.Play("Hell_Crumbling_Platform");
            respawnTime -= Time.deltaTime;
        }

        if (crumbleTime <= 0)
        {
            collider.enabled = false;
            respawnTime -= Time.deltaTime;
        }

        if (respawnTime <= 0)
        {
            collider.enabled = true;
            animations.Play("Hell_Crumbling_Idle");
            respawnTime = 3f;
            crumbleTime = 0.9f;
            crumbling = false;
        }
    }
}

