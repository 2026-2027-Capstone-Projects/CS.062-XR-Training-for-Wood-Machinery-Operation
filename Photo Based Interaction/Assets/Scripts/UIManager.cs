using UnityEngine;
using TMPro;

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
        int ii = 0;
        foreach (TrainingStep step in trainingManager.Steps)
        {
            GameObject checklistItem = Instantiate(checklistPrefab, scrollMenu);
            checklistItem.transform.localPosition += new Vector3(0, -25 * ii,0);
            checklistItem.GetComponentInChildren<TMP_Text>().text = step.stepDescription;
            ii++;
        }
    }

}
