using UnityEngine;

public class Hell_Check : MonoBehaviour
{
    public CameraShift hellCheck;
    private BoxCollider2D objectCollider;
    private SpriteRenderer objectSpriteRenderer;
    public SpriteRenderer lavaGeyserSprite = null;
    private Color originalColor;
    private Color lavaColor;
    private Transform objectTransform;
    private Transform originalTransform;

    void Start()
    {
       objectCollider = GetComponent<BoxCollider2D>();
       objectSpriteRenderer = GetComponent<SpriteRenderer>();
       if(lavaGeyserSprite != null)
       {
        lavaColor = lavaGeyserSprite.color;
       }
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
                if (lavaGeyserSprite != null)
                {
                    lavaGeyserSprite.color = new Color (lavaColor.r, lavaColor.g, lavaColor.b, 0.2f);
                }
                objectTransform.position = new Vector3(originalTransform.position.x, originalTransform.position.y, 0f);
        }
        
        if (hellCheck.inHell == true)
        {
                objectCollider.enabled = true;
                objectSpriteRenderer.color = originalColor;
                if (lavaGeyserSprite != null)
                {
                    lavaGeyserSprite.color = lavaColor;
                }                
                objectTransform.position = new Vector3(originalTransform.position.x, originalTransform.position.y, -1f);
        }
    }
}
