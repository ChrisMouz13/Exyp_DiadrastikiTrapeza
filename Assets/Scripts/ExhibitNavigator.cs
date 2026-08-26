using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems; // Προσθήκη για τα UI Events

public class ExhibitNavigator : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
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
        for (int i = 0; i < ElementsButtons.Length; i++)
        {
            int index = i; // Local copy of the index for use in the lambda expression below
            ElementsButtons[i].onClick.AddListener(() => OnButtonClicked(index));
        }
    }

    // Καλείται από το Unity Event System όταν ξεκινάει το σύρσιμο ΠΑΝΩ στο GameObject
    public void OnBeginDrag(PointerEventData eventData)
    {
        startTouchPosition = eventData.position;
        isSwiping = true;
    }

    // Καλείται συνεχώς από το Unity όσο διαρκεί το σύρσιμο
    public void OnDrag(PointerEventData eventData)
    {
        if (!isSwiping) return;

        Vector2 distance = eventData.position - startTouchPosition;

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

    // Καλείται όταν σηκωθεί το δάχτυλο/ποντίκι
    public void OnEndDrag(PointerEventData eventData)
    {
        isSwiping = false;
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

        currentIndex = index; // Αποθηκεύουμε το τρέχον index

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