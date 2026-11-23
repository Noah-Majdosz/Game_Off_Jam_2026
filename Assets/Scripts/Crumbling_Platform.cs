using UnityEngine;

public class Crumbling_Platform : MonoBehaviour
{
    public float crumbleTime;
    public GameObject platform;
    private bool crumbling;
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == ("Player"))
        {
            Vector3 normal = collision.GetContact(0).normal;
            if (normal == Vector3.down)
            {
                crumbling = true;
            }
        }
    }

    private void Update()
    {
        if (crumbling == true && crumbleTime > 0)
        {
            crumbleTime -= Time.deltaTime;
        }

        if (crumbleTime <= 0)
        {
            Destroy(platform);
        }
    }
}
