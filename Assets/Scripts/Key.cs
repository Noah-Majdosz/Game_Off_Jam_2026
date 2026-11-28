using UnityEngine;

public class Key : MonoBehaviour
{
    public bool switchActivated;
    public AudioSource sfx;
    public SpriteRenderer sr;
    public Sprite activatedSprite;

    public void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "AttackZone")
        {   
            sfx.Play();
            sr.sprite = activatedSprite;
            switchActivated = true;
        }
    }
}
