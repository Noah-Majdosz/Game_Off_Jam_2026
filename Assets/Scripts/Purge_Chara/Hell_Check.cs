using UnityEngine;

public class Hell_Check : MonoBehaviour
{
    public CameraShift hellCheck;
    private BoxCollider2D objectCollider;
    private SpriteRenderer objectSpriteRenderer;
    private Color originalColor;
    private Transform objectTransform;
    private Transform originalTransform;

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
        if (hellCheck.inHell != true)
        {
                objectCollider.enabled = false;
                objectSpriteRenderer.color = new Color (originalColor.r, originalColor.g, originalColor.b, 0.2f);
                objectTransform.position = new Vector3(originalTransform.position.x, originalTransform.position.y, 0f);
        }
        
        if (hellCheck.inHell == true)
        {
                objectCollider.enabled = true;
                objectSpriteRenderer.color = originalColor;
                objectTransform.position = new Vector3(originalTransform.position.x, originalTransform.position.y, -1f);
        }
    }
}
