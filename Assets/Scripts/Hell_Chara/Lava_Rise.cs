using UnityEngine;

public class Lava_Rise : MonoBehaviour

{
    private Vector3 originalPos;
    private Rigidbody2D rb;
    private Vector3 targetPos;
    public float riseSpeed = 5f;
    public float verticalOffSet = 3f;
    public float setRiseTime;
    public float setDownTime;
    private float riseTime;
    private float downTime;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        riseTime = 0;
        downTime = setDownTime;
        rb = GetComponent<Rigidbody2D>();
        originalPos = new Vector3(rb.transform.position.x, rb.transform.position.y, rb.transform.position.z);
        targetPos = originalPos;
        targetPos.y = targetPos.y + verticalOffSet;
        Debug.Log(targetPos);
    }

    // Update is called once per frame
    void Update()
    {
        if (riseTime <= 0)
        {
            riseTime = 0;
            if (rb.transform.position.y > originalPos.y)
                {
                    rb.linearVelocityY = -riseSpeed;
                    downTime = setDownTime;
                }
            else
                {
                    rb.linearVelocityY = 0f;
                    downTime -= Time.deltaTime;
                }
        }

        if (downTime <= 0)
        {
            downTime = 0;
            if (rb.transform.position.y < targetPos.y)
                {
                    rb.linearVelocityY = riseSpeed;
                    riseTime = setRiseTime;
                }
            else
                {
                    rb.linearVelocityY = 0f;
                    riseTime -= Time.deltaTime;
                }
        }
        
    }
}
