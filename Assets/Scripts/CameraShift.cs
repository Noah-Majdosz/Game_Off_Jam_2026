using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class CameraShift : MonoBehaviour
{
    public Goal goalBools; 
    public AudioSource shiftSFX;
    public GameObject heavenArea;
    public GameObject hellArea;
    public KeyCode shiftKey;
    public  bool inHeaven = true;
    public  bool inHell = false;
    private bool currentlyShifting;
    private float timeUntilNextShift;
    public float setShiftTime = 1f;

    void Start()
    {
        timeUntilNextShift = setShiftTime;
    }

    void Update()
    {
    if (goalBools.reachedGoal == false)
    {

        if (Input.GetKeyDown(shiftKey))
        {
            if (inHeaven == true && currentlyShifting == false)
            {
                shiftSFX.Play();
                hellArea.SetActive(true);
                heavenArea.SetActive(false);
                inHell = true;
                inHeaven = false;
                currentlyShifting = true;
            }

            if (inHell == true && currentlyShifting == false)
            {
                shiftSFX.Play();
                heavenArea.SetActive(true);
                hellArea.SetActive(false);
                inHeaven = true;
                inHell = false;
                currentlyShifting = true;
            }
        }

        if (currentlyShifting == true)
        {
            timeUntilNextShift -= Time.deltaTime;
            if (timeUntilNextShift <= 0)
            {
                currentlyShifting = false;
                timeUntilNextShift = setShiftTime;
            }
        }
        //  if (Input.GetKeyDown(shiftKey) && currentlyFadingIn == false && currentlyShifting == false)
        //  {
        //     currentlyShifting = true;
        //     FadeIn();
        //  }
        //  if (currentlyFadingIn == true)
        //  {
        //     fadeInTimer -= Time.deltaTime;
        //  }
        //  if (currentlyFadingIn == true && fadeInTimer <= 0)
        //  {
        //     currentlyFadingIn = false;
        //     fadeInTimer = 1f;
        //     screenTransition.SetBool("isFadingIn", false);
        //     FadeOut();
        //  }
        //  if (currentlyFadingOut == true)
        //  {
        //     fadeOutTimer -= Time.deltaTime;
        //  }
        //  if (currentlyFadingOut == true && fadeOutTimer <= 0)
        //  {
        //     currentlyFadingOut = false;
        //     fadeOutTimer = 1f;
        //  }
        //  if (currentlyShifting == true)
        //  {
        //     timeUntilNextShift -= Time.deltaTime;
        //     if (timeUntilNextShift <= 0)
        //     {
        //         currentlyShifting = false;
        //         timeUntilNextShift = 1.5f;
        //     }
        //  }

    }
    // void FadeOut()
    // {
    //     currentlyFadingOut = true;
    //     if (onAngel == true)
    //     {

    //         Debug.Log("On Demon.");
    //         onDemon = true;
    //         onAngel = false;

    //     }
    //     else if (onDemon == true)
    //     {

    //         Debug.Log("On Angel.");
    //         onDemon = false;
    //         onAngel = true;            

    //     }
    // }
    }
}
