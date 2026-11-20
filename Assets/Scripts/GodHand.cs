using UnityEngine;

public class GodHand : MonoBehaviour
{
    private Vector3 originalPos;
    public BoxCollider2D boxCollider;
    private Rigidbody2D rb;
    private Vector3 targetPos;
    public float fallSpeed = -10f;
    public float verticalOffSet = -3f;
    public float setFallTime;
    public float setUpTime;
    private float fallTime;
    private float upTime;
    private bool grounded = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        fallTime = 0;
        upTime = setUpTime;
        rb = GetComponent<Rigidbody2D>();
        originalPos = new Vector3(rb.transform.position.x, rb.transform.position.y, rb.transform.position.z);
        Debug.Log(targetPos);
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == ("Ground"))
        {
            grounded = true;
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (fallTime <= 0)
        {
            fallTime = 0;
            if (grounded == false)
                {
                    rb.linearVelocityY = fallSpeed;
                    upTime = setUpTime;
                }
            else
                {
                    rb.linearVelocityY = 0f;
                    upTime -= Time.deltaTime;
                }
        }

        if (upTime <= 0)
        {
            upTime = 0;
            if (grounded = true && rb.transform.position.y < originalPos.y)
                {
                    rb.linearVelocityY = -fallSpeed;
                    fallTime = setFallTime;
                }
            else
                {
                    rb.linearVelocityY = 0f;
                    fallTime -= Time.deltaTime;
                }
        }
        
    }
}

