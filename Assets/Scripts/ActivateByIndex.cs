using UnityEngine;

public class ActivateByIndex : MonoBehaviour
{
    [Header("Targets to toggle")]
    public GameObject[] targets;

    int currentIndex = 0;

    // Καλείται αυτόματα από το Unity κάθε φορά που το GameObject ενεργοποιείται
    void OnEnable()
    {
       ActivateOnly(0); 
    }

    // Ενεργοποιεί μόνο το αντικείμενο με το συγκεκριμένο index
    public void ActivateOnly(int index)
    {
        if (targets == null || targets.Length == 0) return;

        currentIndex = Mathf.Clamp(index, 0, targets.Length - 1);

        for (int i = 0; i < targets.Length; i++)
        {
            if (targets[i] != null)
                targets[i].SetActive(i == currentIndex);
        }
    }

    public void GoNext()
    {
        if (targets == null || targets.Length == 0) return;

        currentIndex = (currentIndex + 1) % targets.Length;
        ActivateOnly(currentIndex);
    }

    public void GoPrevious()
    {
        if (targets == null || targets.Length == 0) return;

        currentIndex = (currentIndex - 1 + targets.Length) % targets.Length;
        ActivateOnly(currentIndex);
    }
}