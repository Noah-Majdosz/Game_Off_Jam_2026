using UnityEngine;

public class LimitFPS : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Application.targetFrameRate = 60; //Sets the games max framerate to 60 at the start off the game
    }
   
}

