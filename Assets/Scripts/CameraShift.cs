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
    public GameObject screenTransition;
    public GameObject camera;
    public KeyCode shiftKey;
    private bool onAngel;
    private bool onDevil;
    private bool justShifted;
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
        if (Input.GetKeyDown(shiftKey) && onAngel == true && justShifted == false)
        {
            camera.transform.SetParent(demonChar);
            camera.transform.position = new Vector3(demonChar.position.x, demonChar.position.y, -99);
            Debug.Log("On Demon.");
            onAngel = false;
            onDevil = true;
            justShifted = true;
        }

        if (Input.GetKeyDown(shiftKey) && onDevil == true && justShifted == false)
        {
            camera.transform.SetParent(angelChar);
            camera.transform.position = new Vector3(angelChar.position.x, angelChar.position.y, -99);
            Debug.Log("On Angel.");
            onAngel = true;
            onDevil = false;
            justShifted = true;
        }
        
        if (justShifted == true)
        {
            nextShiftTime -= Time.deltaTime;
            if (nextShiftTime <= 0)
            {
                nextShiftTime = setShiftTime;
                justShifted = false;
            }
        }
    }
}
