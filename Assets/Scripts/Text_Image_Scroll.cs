using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class Text_Image_Scroll : MonoBehaviour
{
    [Tooltip("Drag your UI Image GameObjects here in order.")]
    public GameObject[] imagesToFlip;

    [Tooltip("Drag the object named 'GameObject' here that you want to turn off.")]
    
    public GameObject targetGameObject;
    public TMP_Text textIndexDisplay;
    public int indexAmount;
    public Button menuButton;
    public GameObject heavenBG;
    public GameObject hellBG;
    private bool onHell = false;
    public KeyCode shiftKey;

    private int currentIndex = 0; // -1 means all images are currently off

    void Start()
    {
	    Button mnu = menuButton.GetComponent<Button>();
		mnu.onClick.AddListener(MainMenu);
    }

    void Update()
    {
        if (Input.GetKeyDown(shiftKey))
        {
            if (onHell == false)
            {
                heavenBG.SetActive(false);
                hellBG.SetActive(true);
                onHell = true;
            }
            else
            {
                heavenBG.SetActive(true);
                hellBG.SetActive(false); 
                onHell = false;
            }
        }
        // Check if the Space key was pressed (Go Forward)
        if (Input.GetKeyDown(KeyCode.RightArrow))
        {
            NextImage();
        }

        // Check if the Backspace key was pressed (Go Backward)
        if (Input.GetKeyDown(KeyCode.LeftArrow))
        {
            PreviousImage();
        }

        textIndexDisplay.text = (currentIndex + 1) + "/" + indexAmount.ToString();
    }

    void NextImage()
    {
        currentIndex++;

        // If we've gone past the last image, wrap around to -1 (all images off)
        if (currentIndex >= imagesToFlip.Length)
        {
            currentIndex = 0;
        }

        ApplyImageStates();
    }

    void PreviousImage()
    {
        currentIndex--;

        // If we go below -1, wrap around to the last image in the array
        if (currentIndex < 0)
        {
            currentIndex = imagesToFlip.Length - 1;
        }

        ApplyImageStates();
    }

    void ApplyImageStates()
    {
        // Loop through all images to ensure ONLY the current one is active
        for (int i = 0; i < imagesToFlip.Length; i++)
        {
            if (imagesToFlip[i] != null)
            {
                // Active only if this index matches the currentIndex
                imagesToFlip[i].SetActive(i == currentIndex);
            }
        }

        // Turn off the target "GameObject" when swapping/flipping
        if (targetGameObject != null)
        {
            targetGameObject.SetActive(false);
        }
    }

    void MainMenu()
    {
        SceneManager.LoadScene("MainMenu");                                                                            
    }
}