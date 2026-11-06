using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class CameraShift : MonoBehaviour
{
    public Transform angelChar;
    public Transform demonChar;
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
         if (currentlyFadingIn && fadeInTimer <= 0)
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
    }

    void FadeOut()
    {
        currentlyFadingOut = true;
        if (onAngel == true)
        {
            camera.transform.SetParent(demonChar);
            camera.transform.position = new Vector3(demonChar.position.x, demonChar.position.y, -99);
            Debug.Log("On Demon.");
            onAngel = false;
            onDevil = true; 
        }
        else if (onDevil == true)
        {
            camera.transform.SetParent(angelChar);
            camera.transform.position = new Vector3(angelChar.position.x, angelChar.position.y, -99);
            Debug.Log("On Angel.");
            onAngel = true;
            onDevil = false;
        }
    }
}
