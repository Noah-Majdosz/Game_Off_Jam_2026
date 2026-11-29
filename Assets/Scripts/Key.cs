using UnityEngine;

public class Key : MonoBehaviour
{
    public bool switchActivated;
    public AudioSource sfx;
    public SpriteRenderer sr;
    public Sprite activatedSprite;
    public Sprite deactivatedSprite;

    public void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "AttackZone" && switchActivated == false)
        {   
            sfx.Play();
            sr.sprite = activatedSprite;
            switchActivated = true;
        }
    }

    public void Update()
    {
        if (switchActivated == false)
        {
            sr.sprite = deactivatedSprite;
        }
    }
}
