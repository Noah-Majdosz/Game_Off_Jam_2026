using UnityEngine;
using UnityEngine.Tilemaps;

public class Heaven_Tile_Check : MonoBehaviour
{
    public CameraShift heavenCheck;
    private TilemapCollider2D objectCollider;
    private Tilemap tilemap;
    private Color originalColor;    
    private Transform objectTransform;
    private Transform originalTransform;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
       objectCollider = GetComponent<TilemapCollider2D>();
       tilemap = GetComponent<Tilemap>();
       originalColor = tilemap.color;
       objectTransform = GetComponent<Transform>();
       originalTransform = objectTransform;
    }

    // Update is called once per frame
    void Update()
    {
        if (heavenCheck.inHeaven != true)
        {
                objectCollider.enabled = false;
                tilemap.color = new Color (originalColor.r, originalColor.g, originalColor.b, 0.2f);
                objectTransform.position = new Vector3(originalTransform.position.x, originalTransform.position.y, 0f);
        }
        
        if (heavenCheck.inHeaven == true)
        {
                objectCollider.enabled = true;
                tilemap.color = originalColor;
                objectTransform.position = new Vector3(originalTransform.position.x, originalTransform.position.y, originalTransform.position.z);
        }
    }
}
