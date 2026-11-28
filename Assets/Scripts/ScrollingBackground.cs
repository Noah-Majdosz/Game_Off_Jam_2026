using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ScrollingBackground : MonoBehaviour
{
    //CODE FROM ROOT GAMES AS I'VE NEVER DONE SCROLLING BACKGROUNDS BEFORE - HAMZA
   public float speedX;
   public float speedY;

   [SerializeField]
   private Renderer bgRenderer;

    // Update is called once per frame
    void Update()
    {
        bgRenderer.material.mainTextureOffset += new Vector2(speedX * Time.deltaTime, speedY * Time.deltaTime);
    }
}
