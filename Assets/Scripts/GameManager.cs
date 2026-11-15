using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class GameManager : MonoBehaviour
{
    public Demon_Health playerHealth;
    public GameObject healthObject;
    public TMP_Text timerText;
    public Image healthImage;
    private float gameTime = 0;
    public Sprite fullHP;
    public Sprite middleHP;
    public Sprite lowHP;
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    // Update is called once per frame
    void Update()
    {
        gameTime += Time.deltaTime;
        timerText.text = "Timer: " + Mathf.Ceil(gameTime * 100f) / 100f;
        if (playerHealth.Health == 3)
        {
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
    }
}
