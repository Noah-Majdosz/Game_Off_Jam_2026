using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class GameManager : MonoBehaviour
{
    public Demon_Health playerHealth;
    public AudioSource pauseSFX;
    public AudioSource winSFX;
    public Rigidbody2D playerRB;
    public Transform playerPos;
    public GameObject healthObject;
    public GameObject winScreen;
    public GameObject pauseScreen;
    public AudioSource music;
    public TMP_Text timerText;
    public GameObject UI;
    public TMP_Text finalTime;
    private bool stopTimer = false;
    public Image healthImage;
    public Image winImage;
    public Sprite heavenWin;
    public Sprite hellWin;
    private float gameTime = 0;
    public Sprite fullHP;
    public Sprite middleHP;
    public Sprite lowHP;
    public Goal goalBools;
    public bool paused = false;
    private bool justWon = false;
    public Button winRestartButton;
    public Button winMenuButton;
    public Button winNextButton;
    public Button pauseRestartButton;
    public Button pauseMenuButton;
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    void Start()
    {
		winRestartButton.onClick.AddListener(Restart);
        winMenuButton.onClick.AddListener(Menu);
        winNextButton.onClick.AddListener(NextLevel);
        pauseMenuButton.onClick.AddListener(Menu);
		pauseRestartButton.onClick.AddListener(Restart);
    }
    // Update is called once per frame
    void Update()
    {
        // if (Input.GetKeyDown(KeyCode.N))
        // {
        //     NextLevel();
        // }
        if (goalBools.place == "Heaven")
        {
            winImage.sprite = heavenWin;
        }
        if (goalBools.place == "Hell")
        {
            winImage.sprite = hellWin;
        }
        if (stopTimer == false)
        {
            gameTime += Time.deltaTime;
        }
        timerText.text = "Time: " + Mathf.Ceil(gameTime * 100f) / 100f;
        if (playerHealth.Health == 3)
        {
            healthObject.SetActive(true);
            healthImage.sprite = fullHP;
        }
        else if (playerHealth.Health == 2)
        {
            healthImage.sprite = middleHP;
        } 
        else if (playerHealth.Health == 1)
        {
            healthImage.sprite = lowHP;
        }
        else 
        {
            healthObject.SetActive(false);
        }

        if (goalBools.reachedGoal == true)
        {
            playerRB.constraints = RigidbodyConstraints2D.FreezePosition;
            playerRB.gravityScale = 0;
            playerPos.position = new Vector3(playerPos.position.x, playerPos.position.y, 50);
            stopTimer = true;
            finalTime.text = "Your Time: " +  Mathf.Ceil(gameTime * 100f) / 100f;
            if (justWon == false)
            {
                music.Pause();
                winSFX.Play();
                justWon = true;
            }
            winScreen.SetActive(true);
            UI.SetActive(false);
            // nextStage.SetActive(true);
        }
        
        if (Input.GetKeyDown(KeyCode.R) == true)
        {
            Restart();
        }

        if (Input.GetKeyDown(KeyCode.P) == true && goalBools.reachedGoal == false)                                                                                       
        {         
            pauseSFX.Play();                                                      
            if (Time.timeScale != 0)
            {
                Time.timeScale = 0;
                paused = true;
                pauseScreen.SetActive(true);
                Debug.Log("PAUSED");
                music.Pause();
            }  
            else
            {
                pauseScreen.SetActive(false);
                paused = false;
                Time.timeScale = 1;
                music.UnPause();
            }                                                                      
        } 		
    }
    void Restart()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);                                                                            
    }
    void Menu()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene("MainMenu");
    }
    void NextLevel()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);                                                                       
    }
}
