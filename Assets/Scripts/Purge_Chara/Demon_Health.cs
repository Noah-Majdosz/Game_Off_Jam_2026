using UnityEngine;
using UnityEngine.SceneManagement;

public class Demon_Health : MonoBehaviour
{
    public int Health = 3;
    public AudioSource hitSFX;
    public Rigidbody2D demonRB;
    public SpriteRenderer playerSprite;
    private Color normalColor;
    public float setInviniciblityFrames;
    private float inviniciblityFrames;
    private bool justHit = false;

    private void Start()
    {
        inviniciblityFrames = setInviniciblityFrames;
        normalColor = playerSprite.color;
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == ("Enemy") && justHit == false)
        {
           Health -= 1;
           justHit = true;
           hitSFX.Play();
        }
    }
    // Update is called once per frame
    void Update()
    {
        demonRB.constraints = RigidbodyConstraints2D.FreezeRotation;
        if (justHit == true)
        {
            inviniciblityFrames -= Time.deltaTime;
            playerSprite.color = new Color(1, 1, 1, 0.5f);
            if (inviniciblityFrames <= 0)
            {
                inviniciblityFrames = setInviniciblityFrames;
                justHit = false;
                playerSprite.color = normalColor;
            }
        }
        if (Health <= 0)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);                                                                            
        }
    }
}
