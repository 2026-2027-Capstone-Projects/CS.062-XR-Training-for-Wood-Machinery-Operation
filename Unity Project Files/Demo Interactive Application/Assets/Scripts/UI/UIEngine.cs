using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Issue #33: manages menus, navigation, instructions/feedback, and machine panels.
// All user actions are forwarded to an IUIActionHandler (the Interaction Engine).
public class UIEngine : MonoBehaviour, IUIEngine
{
    [Header("Screens")]
    [SerializeField] GameObject mainMenuPanel;
    [SerializeField] GameObject trainingPanel;

    [Header("Main menu")]
    [SerializeField] Transform procedureListParent;
    [SerializeField] Button procedureButtonPrefab;
    [SerializeField] List<ProcedureData> procedures = new List<ProcedureData>();

    [Header("Training")]
    [SerializeField] TMP_Text titleText;
    [SerializeField] TMP_Text instructionText;
    [SerializeField] TMP_Text feedbackText;
    [SerializeField] Button exitButton;

    [Header("Machine panels")]
    [SerializeField] List<MachinePanel> machinePanels = new List<MachinePanel>();

    [Header("Interaction Engine (must implement IUIActionHandler)")]
    [SerializeField] MonoBehaviour actionHandlerSource;

    IUIActionHandler actionHandler;

    void Awake()
    {
        actionHandler = actionHandlerSource as IUIActionHandler;
        if (actionHandler == null)
            Debug.LogWarning("UIEngine: actionHandlerSource does not implement IUIActionHandler");

        exitButton.onClick.AddListener(() => actionHandler?.OnExitTraining());
        foreach (var panel in machinePanels) panel.Init(this);

        BuildProcedureList();
        ShowMainMenu();
    }

    void BuildProcedureList()
    {
        foreach (var procedure in procedures)
        {
            Button button = Instantiate(procedureButtonPrefab, procedureListParent);
            button.GetComponentInChildren<TMP_Text>().text = procedure.displayName;
            ProcedureData captured = procedure;
            button.onClick.AddListener(() => actionHandler?.OnProcedureSelected(captured));
        }
    }

    public void ShowMainMenu()
    {
        mainMenuPanel.SetActive(true);
        trainingPanel.SetActive(false);
        foreach (var panel in machinePanels) panel.gameObject.SetActive(false);
    }

    public void StartTraining(ProcedureData procedure)
    {
        mainMenuPanel.SetActive(false);
        trainingPanel.SetActive(true);
        titleText.text = procedure.displayName;
        instructionText.text = "";
        feedbackText.text = "";
    }

    public void ShowInstruction(string text)
    {
        instructionText.text = text;
    }

    public void ShowFeedback(string text, bool isPositive)
    {
        feedbackText.text = text;
        feedbackText.color = isPositive ? Color.green : Color.red;
    }

    public void OpenMachinePanel(string panelId)
    {
        MachinePanel panel = FindPanel(panelId);
        if (panel != null) panel.gameObject.SetActive(true);
    }

    public void ClosePanel(string panelId)
    {
        MachinePanel panel = FindPanel(panelId);
        if (panel != null) panel.gameObject.SetActive(false);
    }

    // Called by MachinePanel buttons. Routes the action back to the Interaction Engine.
    public void ForwardMachineAction(string panelId, string actionId)
    {
        actionHandler?.OnMachineControl(panelId, actionId);
    }

    MachinePanel FindPanel(string panelId)
    {
        MachinePanel panel = machinePanels.Find(p => p.panelId == panelId);
        if (panel == null) Debug.LogWarning($"UIEngine: no machine panel with id '{panelId}'");
        return panel;
    }
}
