using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class EndingManager : MonoBehaviour
{
    private float frame1Time = 3f;
    private float buttonAppearTime = 5f;
    public GameObject frame1;
    public GameObject frame2;
    public GameObject landScape;
    public GameObject menuButtonObject;
    public Rigidbody2D frame2Speed;
    private bool moveFrame2 = false;

    public Button menuButton;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
		menuButton.onClick.AddListener(Credits);
    }

    void Credits()
    {
        SceneManager.LoadScene("Credits");                                                                            
    }

    void Update()
    {
        frame1Time -= Time.deltaTime;
        if (frame1Time <= 0)
        {
            frame1.SetActive(false);
            frame2.SetActive(true);
            moveFrame2 = true;
        }

        if (moveFrame2 == true && frame2.transform.position.y < 79.64)
        {
            frame2Speed.linearVelocityY = 1f;
        }
        else
        {
            frame2Speed.linearVelocityY = 0f;
            moveFrame2 = false;
            buttonAppearTime -= Time.deltaTime;
        }
        if (buttonAppearTime <= 0)
        {
            menuButtonObject.SetActive(true);
        }

    }

}
