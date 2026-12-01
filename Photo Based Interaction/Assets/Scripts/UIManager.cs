using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    TMP_Text text;
    TrainingManager trainingManager;
    [SerializeField] GameObject checklistPrefab;
    [SerializeField] Transform scrollMenu;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        trainingManager = GetComponent<TrainingManager>();
        PopulateChecklist();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void PopulateChecklist()
    {
        foreach (TrainingStep step in trainingManager.Steps)
        {
            GameObject checklistItem = Instantiate(checklistPrefab, scrollMenu);

            checklistItem.GetComponentInChildren<TMP_Text>().text =
                step.stepDescription;
        }

        foreach (Transform child in scrollMenu)
        {
            RectTransform rect = child.GetComponent<RectTransform>();
            TMP_Text text = child.GetComponentInChildren<TMP_Text>();

            Debug.Log(
                $"Item Height: {rect.rect.height}, " +
                $"Preferred Item Height: {LayoutUtility.GetPreferredHeight(rect)}, " +
                $"Preferred Text Height: {text.preferredHeight}"
            );
        }
    }

}
