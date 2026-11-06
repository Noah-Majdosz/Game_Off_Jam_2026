using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class CameraShift : MonoBehaviour
{
    public AudioSource heavenToHellSFX;
    public AudioSource hellToHeavenSFX;
    public Transform angelChar;
    public Transform demonChar;
    public Rigidbody2D demonRB;
    public Rigidbody2D angelRB;
    public Animator screenTransition;
    private string currentTransition = "";
    public GameObject camera;
    public KeyCode shiftKey;
    private bool onAngel;
    private bool onDevil;
    private bool currentlyShifting;
    private bool currentlyFadingIn;
    private bool currentlyFadingOut;
    private float fadeInTimer = 1f;
    private float fadeOutTimer = 1f;
    private float timeUntilNextShift = 1.5f;
    public float setShiftTime = 1f;
    private float nextShiftTime;

    void Start()
    {
        nextShiftTime = setShiftTime;
        camera.transform.SetParent(angelChar);
        onAngel = true;
    }

    void Update()
    {
         if (Input.GetKeyDown(shiftKey) && currentlyFadingIn == false && currentlyShifting == false)
         {
            currentlyShifting = true;
            FadeIn();
         }
         if (currentlyFadingIn == true)
         {
            fadeInTimer -= Time.deltaTime;
         }
         if (currentlyFadingIn == true && fadeInTimer <= 0)
         {
            currentlyFadingIn = false;
            fadeInTimer = 1f;
            screenTransition.SetBool("isFadingIn", false);
            FadeOut();
         }
         if (currentlyFadingOut == true)
         {
            fadeOutTimer -= Time.deltaTime;
         }
         if (currentlyFadingOut == true && fadeOutTimer <= 0)
         {
            currentlyFadingOut = false;
            fadeOutTimer = 1f;
         }
         if (currentlyShifting == true)
         {
            timeUntilNextShift -= Time.deltaTime;
            if (timeUntilNextShift <= 0)
            {
                currentlyShifting = false;
                timeUntilNextShift = 1.5f;
            }
         }

    }

    void FadeIn()
    {
        screenTransition.SetBool("isFadingIn", true);
        currentlyFadingIn = true;
        heavenToHellSFX.Play();
    }

    void FadeOut()
    {
        currentlyFadingOut = true;
        if (onAngel == true)
        {
            angelRB.constraints = RigidbodyConstraints2D.FreezePosition;
            demonRB.constraints = RigidbodyConstraints2D.None;
            demonRB.gravityScale = 2;
            angelRB.gravityScale = 0;
            camera.transform.SetParent(demonChar);
            camera.transform.position = new Vector3(demonChar.position.x, demonChar.position.y, -99);
            Debug.Log("On Demon.");
            onAngel = false;
            onDevil = true; 
        }
        else if (onDevil == true)
        {
            demonRB.constraints = RigidbodyConstraints2D.FreezePosition;
            angelRB.constraints = RigidbodyConstraints2D.None;
            angelRB.gravityScale = 2;
            demonRB.gravityScale = 0;
            camera.transform.SetParent(angelChar);
            camera.transform.position = new Vector3(angelChar.position.x, angelChar.position.y, -99);
            Debug.Log("On Angel.");
            onAngel = true;
            onDevil = false;
        }
    }
}
