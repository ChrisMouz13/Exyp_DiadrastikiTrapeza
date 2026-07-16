using UnityEngine;
using UnityEngine.UI; // Χρησιμοποίησε TMPro αν έχεις TextMeshPro

public class PanelLocalizer : MonoBehaviour
{
    // Δομή για τα κείμενα
    [System.Serializable]
    public class LocalizedText
    {
        public string description; // Για να ξέρεις τι είναι στον Inspector (π.χ. "Title")
        public Text textComponent; // Αν έχεις TextMeshPro, άλλαξέ το σε TextMeshProUGUI

        [TextArea(3, 10)] // Μεγάλο πεδίο για να χωράνε οι παράγραφοι
        public string greekText;

        [TextArea(3, 10)]
        public string englishText;
    }

    // Δομή για τις εικόνες (π.χ. κουμπιά που αλλάζουν σημαίες ή γραφικά)
    [System.Serializable]
    public class LocalizedImage
    {
        public string description;
        public Image imageComponent;
        public Sprite greekSprite;
        public Sprite englishSprite;
    }

    [Header("Localization Data")]
    public LocalizedText[] textsToTranslate;
    public LocalizedImage[] imagesToTranslate;

    // Καλείται αυτόματα από το Unity κάθε φορά που το GameObject (Bubble) ενεργοποιείται
    private void OnEnable()
    {
        SetGreek();
    }

    // Καλούνται από τα UI Buttons του συγκεκριμένου panel
    public void SetGreek()
    {
        ApplyLanguage(true);
    }

    public void SetEnglish()
    {
        ApplyLanguage(false);
    }

    // Η συνάρτηση που κάνει την αλλαγή ΜΟΝΟ σε αυτό το panel
    private void ApplyLanguage(bool isGreek)
    {
        // Αλλαγή στα κείμενα
        foreach (var item in textsToTranslate)
        {
            if (item.textComponent != null)
            {
                item.textComponent.text = isGreek ? item.greekText : item.englishText;
            }
        }

        // Αλλαγή στις εικόνες
        foreach (var item in imagesToTranslate)
        {
            if (item.imageComponent != null)
            {
                item.imageComponent.sprite = isGreek ? item.greekSprite : item.englishSprite;
            }
        }
    }
}