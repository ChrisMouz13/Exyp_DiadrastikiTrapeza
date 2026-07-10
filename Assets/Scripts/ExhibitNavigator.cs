using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI; // Necessary for UI elements like Button and Image

public class ExhibitNavigator : MonoBehaviour
{
    // Public array of GameObjects to hold the exhibit elements.
    public GameObject[] ExhibitElements;

    // Public array of Buttons corresponding to the exhibit elements.
    public Button[] ElementsButtons;

    // Public Image variables for the selected and unselected states.
    public Sprite Selected;
    public Sprite UnSelected;

    // Start is called before the first frame update
    void Start()
    {
        // Initialize the exhibit by activating the first element and setting the first button as selected.
        ActivateExhibitElement(0);

        // Assigning onClick listeners to buttons to handle exhibit element selection.
        for (int i = 0; i < ElementsButtons.Length; i++)
        {
            int index = i; // Local copy of the index for use in the lambda expression below
            ElementsButtons[i].onClick.AddListener(() => OnButtonClicked(index));
        }

        Debug.Log("ExhibitNavigator initialized. Use the buttons to navigate through the exhibit elements.");
    }

    // Method called when an exhibit button is clicked.
    void OnButtonClicked(int index)
    {
        Debug.Log($"Button {index} clicked. Changing exhibit element and button appearance.");
        ActivateExhibitElement(index);
    }

    // Method to activate the specified exhibit element and update button appearances.
    void ActivateExhibitElement(int index)
    {
        // Deactivate all elements and reset all buttons to UnSelected state
        for (int i = 0; i < ExhibitElements.Length; i++)
        {
            ExhibitElements[i].SetActive(false);
            if (ElementsButtons[i].image != null)
            {
                ElementsButtons[i].image.sprite = UnSelected;
            }
        }

        // Activate the selected exhibit element and change its button to the Selected state
        ExhibitElements[index].SetActive(true);
        if (ElementsButtons[index].image != null)
        {
            ElementsButtons[index].image.sprite = Selected;
        }

        Debug.Log($"Activated exhibit element {index}.");
    }
}
