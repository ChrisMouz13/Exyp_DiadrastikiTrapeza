using UnityEngine;
using UnityEngine.UI;

[ExecuteAlways] // Επιτρέπει στο script να τρέχει και στο Editor Mode
public class PanelLocalizer : MonoBehaviour
{
    // Δομή για τα κείμενα
    [System.Serializable]
    public class LocalizedText
    {
        public string description;
        public Text textComponent;

        [TextArea(3, 10)]
        public string greekText;

        [TextArea(3, 10)]
        public string englishText;
    }

    // Δομή για τις εικόνες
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

    [Header("Editor Preview")]
    [Tooltip("Τσέκαρέ το για να δεις τα Αγγλικά στον Editor. Στο Play Mode η γλώσσα ρυθμίζεται κανονικά από το OnEnable.")]
    public bool previewEnglish;

    // Καλείται αυτόματα από το Unity κάθε φορά που το GameObject ενεργοποιείται
    private void OnEnable()
    {
        if (Application.isPlaying)
        {
            // Η κανονική συμπεριφορά όταν τρέχει η εφαρμογή
            SetGreek();
        }
        else
        {
            // Η συμπεριφορά όταν είμαστε στον Editor
            ApplyLanguage(!previewEnglish);
        }
    }

#if UNITY_EDITOR
    // Καλείται αυτόματα κάθε φορά που αλλάζεις μια τιμή στον Inspector
    private void OnValidate()
    {
        // Βάζουμε ένα μικρό delay γιατί το Unity βγάζει warnings αν προσπαθήσεις 
        // να αλλάξεις UI elements την ίδια ακριβώς στιγμή που κάνει validate τον Inspector.
        UnityEditor.EditorApplication.delayCall += () =>
        {
            if (this == null) return;
            ApplyLanguage(!previewEnglish);
        };
    }
#endif

    [ContextMenu("Set Greek")] // Προσθέτει επιλογή στο δεξί κλικ του script στον Inspector
    public void SetGreek()
    {
        ApplyLanguage(true);
    }

    [ContextMenu("Set English")] // Προσθέτει επιλογή στο δεξί κλικ του script στον Inspector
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