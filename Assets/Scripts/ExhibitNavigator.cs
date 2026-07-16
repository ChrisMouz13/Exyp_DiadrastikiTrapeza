using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ExhibitNavigator : MonoBehaviour
{
    // Public array of GameObjects to hold the exhibit elements.
    public GameObject[] ExhibitElements;

    // Public array of Buttons corresponding to the exhibit elements.
    public Button[] ElementsButtons;

    // Public Image variables for the selected and unselected states.
    public Sprite Selected;
    public Sprite UnSelected;

    [Header("Swipe Settings")]
    public float swipeThreshold = 50f; // Το ελάχιστο μήκος σε pixels για να θεωρηθεί swipe

    private int currentIndex = 0;
    private Vector2 startTouchPosition;
    private Vector2 currentTouchPosition;
    private bool isSwiping = false;

    // Η OnEnable καλείται κάθε φορά που το GameObject γίνεται Active.
    // Έτσι εξασφαλίζουμε ότι θα ξεκινάει πάντα από το πρώτο στοιχείο.
    void OnEnable()
    {
        ActivateExhibitElement(0);
    }

    void Start()
    {
        // Assigning onClick listeners to buttons to handle exhibit element selection.
        // Αυτό μένει στην Start γιατί θέλουμε να γίνει μόνο μία φορά.
        for (int i = 0; i < ElementsButtons.Length; i++)
        {
            int index = i; // Local copy of the index for use in the lambda expression below
            ElementsButtons[i].onClick.AddListener(() => OnButtonClicked(index));
        }
    }

    void Update()
    {
        HandleSwipeInput();
    }

    private void HandleSwipeInput()
    {
        // Λειτουργεί και με ποντίκι και με touch οθόνες στα Windows 

        // Όταν ακουμπάει η οθόνη
        if (Input.GetMouseButtonDown(0))
        {
            startTouchPosition = Input.mousePosition;
            isSwiping = true;
        }

        // Όσο σέρνει το δάχτυλο/ποντίκι
        if (Input.GetMouseButton(0) && isSwiping)
        {
            currentTouchPosition = Input.mousePosition;
            Vector2 distance = currentTouchPosition - startTouchPosition;

            // Ελέγχουμε αν η απόσταση ξεπέρασε το όριο στον άξονα Χ
            if (Mathf.Abs(distance.x) > swipeThreshold)
            {
                isSwiping = false; // Σταματάμε να ελέγχουμε το τρέχον swipe για να μην αλλάξει πολλές εικόνες μαζί

                if (distance.x < 0)
                {
                    // Swipe Αριστερά -> Επόμενη εικόνα
                    NextElement();
                }
                else if (distance.x > 0)
                {
                    // Swipe Δεξιά -> Προηγούμενη εικόνα
                    PreviousElement();
                }
            }
        }

        // Όταν σηκωθεί το δάχτυλο, κάνουμε reset το state
        if (Input.GetMouseButtonUp(0))
        {
            isSwiping = false;
        }
    }

    public void NextElement()
    {
        int nextIndex = currentIndex + 1;

        // Κυκλική εναλλαγή: Αν φτάσαμε στο τέλος, γυρνάμε στο 0.
        if (nextIndex >= ExhibitElements.Length)
        {
            nextIndex = 0;
        }
        ActivateExhibitElement(nextIndex);
    }

    public void PreviousElement()
    {
        int prevIndex = currentIndex - 1;

        // Κυκλική εναλλαγή: Αν είμαστε στο 0, γυρνάμε στο τελευταίο.
        if (prevIndex < 0)
        {
            prevIndex = ExhibitElements.Length - 1;
        }
        ActivateExhibitElement(prevIndex);
    }

    // Method called when an exhibit button is clicked.
    void OnButtonClicked(int index)
    {
        ActivateExhibitElement(index);
    }

    // Method to activate the specified exhibit element and update button appearances.
    void ActivateExhibitElement(int index)
    {
        if (ExhibitElements == null || ExhibitElements.Length == 0) return;

        currentIndex = index; // Αποθηκεύουμε το τρέχον index για να ξέρει το swipe από πού ξεκινάει

        // Deactivate all elements and reset all buttons to UnSelected state
        for (int i = 0; i < ExhibitElements.Length; i++)
        {
            if (ExhibitElements[i] != null)
                ExhibitElements[i].SetActive(false);

            if (i < ElementsButtons.Length && ElementsButtons[i] != null && ElementsButtons[i].image != null)
            {
                ElementsButtons[i].image.sprite = UnSelected;
            }
        }

        // Activate the selected exhibit element and change its button to the Selected state
        if (ExhibitElements[currentIndex] != null)
            ExhibitElements[currentIndex].SetActive(true);

        if (currentIndex < ElementsButtons.Length && ElementsButtons[currentIndex] != null && ElementsButtons[currentIndex].image != null)
        {
            ElementsButtons[currentIndex].image.sprite = Selected;
        }
    }
}