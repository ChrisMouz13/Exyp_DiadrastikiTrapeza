using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DualScreen : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        // Check if more than one display is connected
        if (Display.displays.Length > 1)
        {
            // Activate the second display
            Display.displays[1].Activate();
        }

        // Add similar blocks for more displays if needed
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
