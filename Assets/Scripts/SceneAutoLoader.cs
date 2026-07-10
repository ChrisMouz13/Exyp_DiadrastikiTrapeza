using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneAutoLoader : MonoBehaviour
{
    public float inactivityTimeout = 300f; // 5 minutes in seconds
    public string SceneToLoad;
    private float lastInputTime;

    void Start()
    {
        // Initialize the lastInputTime to the current time
        lastInputTime = Time.time;
    }

    void Update()
    {
        // Check for player input (you can customize this based on your game's input system)
        if (Input.anyKeyDown || Input.GetMouseButtonDown(0))
        {
            // If there is any input, update the lastInputTime
            lastInputTime = Time.time;
        }

        // Check if the inactivity timeout has been reached
        if (Time.time - lastInputTime >= inactivityTimeout)
        {
            // Load the scene by name (change "YourSceneName" to the actual scene name)
            SceneManager.LoadScene(SceneToLoad);
        }
    }
}
