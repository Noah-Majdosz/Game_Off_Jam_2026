using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class MainMenuManager : MonoBehaviour
{
    public GameObject heavenBG;
    public GameObject hellBG;
    private bool onHell = false;
    public KeyCode shiftKey;
    public Button startButton;
    public Button tutorialButton;
    public Button creditsButton;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
		startButton.onClick.AddListener(GameStart);
		tutorialButton.onClick.AddListener(Tutorial);
        creditsButton.onClick.AddListener(Credits);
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

        // if (Input.GetKeyDown(KeyCode.E))
        // {
        //     SceneManager.LoadScene("Ending");                                                                            
        // }
    }

    void GameStart()
    {
        SceneManager.LoadScene("Level 1");                                                                            
    }

    void Tutorial()
    {
        SceneManager.LoadScene("Tutorial");                                                                            
    }
    void Credits()
    {
        SceneManager.LoadScene("Credits");                                                                            
    }
}
