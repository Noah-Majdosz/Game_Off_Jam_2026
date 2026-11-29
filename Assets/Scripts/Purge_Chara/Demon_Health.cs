using UnityEngine;
using UnityEngine.SceneManagement;

public class Demon_Health : MonoBehaviour
{
    public int Health = 3;
    public AudioSource deathSFX;
    public Transform playerTransform;
    public Transform checkpointTransform;
    public CameraShift swapToHeaven;
    public Vector3 startPos;
    public AudioSource hitSFX;
    public Animator deathAnimation;
    public Rigidbody2D demonRB;
    public SpriteRenderer playerSprite;
    private Color normalColor;
    public float setInviniciblityFrames;
    private float inviniciblityFrames;
    public bool justHit = false;
    private bool justDied = false;
    private bool reachedCheckpoint;
    private float deathTime = 2f;

    private void Start()
    {
        startPos = new Vector3(playerTransform.position.x, playerTransform.position.y, playerTransform.position.z);
        inviniciblityFrames = setInviniciblityFrames;
        normalColor = playerSprite.color;
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == ("Enemy") && justHit == false && Health > 0)
        {
           Health -= 1;
           justHit = true;
           hitSFX.Play();
        }
        if (collision.gameObject.tag == ("Checkpoint") && reachedCheckpoint == false)
        {
            startPos = new Vector3(checkpointTransform.position.x, checkpointTransform.position.y, playerTransform.position.z);
            reachedCheckpoint = true;
        }
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.gameObject.tag == ("Enemy") && justHit == false && Health > 0)
        {
           Health -= 1;
           justHit = true;
           hitSFX.Play();
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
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
            if (justDied == false)
            {
                deathSFX.Play();
            }
            justDied = true;
            deathAnimation.Play("Purge_Chara_Death");
            deathTime -= Time.deltaTime;                                                                   
        }

        if (deathTime <= 0)
        {
            Health = 3;
            justDied = false;
            playerTransform.position = startPos;
            deathTime = 2f;
            swapToHeaven.heavenArea.SetActive(true);
            swapToHeaven.hellArea.SetActive(false);
            swapToHeaven.inHeaven = true;
            swapToHeaven.inHell = false;
        }
    }
}
