using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class MainMenuManager : MonoBehaviour
{
    public Button startButton;
    public Button tutorialButton;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
		startButton.onClick.AddListener(GameStart);
		tutorialButton.onClick.AddListener(Tutorial);
    }

    void GameStart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);                                                                            
    }

    void Tutorial()
    {
        SceneManager.LoadScene("Tutorial");                                                                            
    }
}
