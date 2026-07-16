using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MapBubbleManager : MonoBehaviour
{
    // Δομή που ομαδοποιεί τα στοιχεία κάθε τοποθεσίας
    [System.Serializable]
    public class MapPoint
    {
        public string pointName;            // Για δική σου οργάνωση στον Inspector
        public RectTransform buttonRect;    // Το RectTransform του κουμπιού χάρτη (για scale)
        public CanvasGroup buttonGroup;     // Το Canvas Group του κουμπιού χάρτη (για interactable/blocksRaycasts)
        public Button openButton;           // Το UI Button του χάρτη

        public RectTransform bubbleRect;    // Το RectTransform ολόκληρου του Bubble (για scale)
        public CanvasGroup bubbleGroup;     // Το Canvas Group ολόκληρου του Bubble (για interactable/blocksRaycasts)
        public Button closeButton;          // Το UI Button (X) μέσα στο Bubble

        public GameObject infoObject;       // Το gameobject με τις πληροφορίες που εμφανίζεται αφού ανοίξει το bubble
    }

    [Header("Map Points Configuration")]
    public List<MapPoint> mapPoints = new List<MapPoint>();

    [Header("Animation Settings")]
    public float scaleDuration = 0.25f;        // Διάρκεια του scale effect σε δευτερόλεπτα
    public Vector3 targetScale = Vector3.one;  // Το τελικό scale για 'ανοιχτό' (συνήθως 1,1,1)

    private void Start()
    {
        InitializeMapPoints();
    }

    private void InitializeMapPoints()
    {
        foreach (var point in mapPoints)
        {
            if (point.buttonRect == null || point.bubbleRect == null || point.buttonGroup == null || point.bubbleGroup == null)
            {
                Debug.LogWarning($"Λείπουν references στο σημείο: {point.pointName}.");
                continue;
            }

            // Αρχική κατάσταση: Κουμπιά χάρτη ενεργά, bubbles και info κρυμμένα
            SetObjectScaleState(point.bubbleRect, point.bubbleGroup, false);
            SetObjectScaleState(point.buttonRect, point.buttonGroup, true);

            if (point.infoObject != null)
            {
                point.infoObject.SetActive(false);
            }

            // Καθαρίζουμε τυχόν παλιά listeners και συνδέουμε τα νέα
            point.openButton.onClick.RemoveAllListeners();
            point.openButton.onClick.AddListener(() => OpenBubble(point));

            if (point.closeButton != null)
            {
                point.closeButton.onClick.RemoveAllListeners();
                point.closeButton.onClick.AddListener(() => CloseBubble(point));
            }
        }
    }

    private void OpenBubble(MapPoint point)
    {
        StartCoroutine(TransitionScale(point, true));
    }

    private void CloseBubble(MapPoint point)
    {
        StartCoroutine(TransitionScale(point, false));
    }

    // Η Coroutine που αναλαμβάνει την εναλλαγή scale βάσει του αν ανοίγουμε ή κλείνουμε
    private IEnumerator TransitionScale(MapPoint point, bool isOpening)
    {
        // Ορίζουμε ποιο στοιχείο κρύβεται και ποιο εμφανίζεται
        RectTransform rectToHide = isOpening ? point.buttonRect : point.bubbleRect;
        CanvasGroup groupToHide = isOpening ? point.buttonGroup : point.bubbleGroup;

        RectTransform rectToShow = isOpening ? point.bubbleRect : point.buttonRect;
        CanvasGroup groupToShow = isOpening ? point.bubbleGroup : point.buttonGroup;

        // Αν κλείνουμε το bubble, απενεργοποιούμε ΑΜΕΣΑ το info πριν ξεκινήσει το scale down
        if (!isOpening && point.infoObject != null)
        {
            point.infoObject.SetActive(false);
        }

        // Απενεργοποιούμε άμεσα τα raycasts του στοιχείου που κρύβεται
        groupToHide.interactable = false;
        groupToHide.blocksRaycasts = false;

        float time = 0;
        Vector3 initialScaleHide = rectToHide.localScale;

        // Ομαλό Scale Out
        while (time < scaleDuration)
        {
            time += Time.deltaTime;
            rectToHide.localScale = Vector3.Lerp(initialScaleHide, Vector3.zero, time / scaleDuration);
            yield return null;
        }
        rectToHide.localScale = Vector3.zero;

        // Ετοιμάζουμε το νέο στοιχείο (scale 0 πριν το scale in)
        rectToShow.localScale = Vector3.zero;

        time = 0;
        Vector3 initialScaleShow = Vector3.zero;

        // Ομαλό Scale In
        while (time < scaleDuration)
        {
            time += Time.deltaTime;
            rectToShow.localScale = Vector3.Lerp(initialScaleShow, targetScale, time / scaleDuration);
            yield return null;
        }
        rectToShow.localScale = targetScale;

        // Ενεργοποιούμε το νέο στοιχείο
        groupToShow.interactable = true;
        groupToShow.blocksRaycasts = true;

        // Αν ανοίξαμε το bubble, ενεργοποιούμε ΤΩΡΑ το info, αφού ολοκληρώθηκε το scale up
        if (isOpening && point.infoObject != null)
        {
            point.infoObject.SetActive(true);
        }
    }

    // Βοηθητική συνάρτηση για την αρχικοποίηση της κατάστασης scale
    private void SetObjectScaleState(RectTransform rt, CanvasGroup cg, bool isVisible)
    {
        rt.localScale = isVisible ? targetScale : Vector3.zero;
        cg.interactable = isVisible;
        cg.blocksRaycasts = isVisible;
    }
}