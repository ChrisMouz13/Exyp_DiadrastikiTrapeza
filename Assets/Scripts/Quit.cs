using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Quit : MonoBehaviour
{
    private int pressCounter = 0;
    private float timeBetweenPresses = 10.0f; // Time allowed between button presses
    private float nextResetTime;

    public void QuitGame()
    {
        pressCounter++;

        if (pressCounter == 1)
        {
            // Start the timer for the next button press
            nextResetTime = Time.time + timeBetweenPresses;
            StartCoroutine(ResetPressCounter());
            Debug.Log("Button pressed once. Press two more times to quit.");
        }
        else if (pressCounter == 2)
        {
            Debug.Log("Button pressed twice. Press one more time to quit.");
        }
        else if (pressCounter == 3)
        {
            Application.Quit();
            Debug.Log("Quit!");
        }
    }

    IEnumerator ResetPressCounter()
    {
        yield return new WaitForSeconds(timeBetweenPresses);

        if (Time.time >= nextResetTime)
        {
            pressCounter = 0;
            Debug.Log("Time elapsed. Press counter reset.");
        }
    }
}
