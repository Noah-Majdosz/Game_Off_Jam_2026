using UnityEngine;

public class Heaven_Check : MonoBehaviour
{
    public CameraShift heavenCheck;
    public bool godHandCheck;
    private BoxCollider2D objectCollider;
    private SpriteRenderer objectSpriteRenderer;
    private Color originalColor;    
    private Transform objectTransform;
    private Transform originalTransform;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
       objectCollider = GetComponent<BoxCollider2D>();
       objectSpriteRenderer = GetComponent<SpriteRenderer>();
       originalColor = objectSpriteRenderer.color;
       objectTransform = GetComponent<Transform>();
       originalTransform = objectTransform;
    }

    // Update is called once per frame
    void Update()
    {
        if (heavenCheck.inHeaven != true)
        {
                godHandCheck = false;
                objectCollider.enabled = false;
                objectSpriteRenderer.color = new Color (originalColor.r, originalColor.g, originalColor.b, 0.2f);
                objectTransform.position = new Vector3(originalTransform.position.x, originalTransform.position.y, 0f);
        }
        
        if (heavenCheck.inHeaven == true)
        {
                godHandCheck = true;
                objectCollider.enabled = true;
                objectSpriteRenderer.color = originalColor;
                objectTransform.position = new Vector3(originalTransform.position.x, originalTransform.position.y, originalTransform.position.z);
        }
    }
}
