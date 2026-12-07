using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class UIEngine : MonoBehaviour
{
    [SerializeField] GameObject mainMenuPanel;
    [SerializeField] GameObject trainingPanel;

    [SerializeField] InteractionModule interactionModule;
    [SerializeField] TrainingManager trainingManager;

    [SerializeField] TMP_Dropdown modeDropdown;

    [SerializeField] Transform machineListParent;
    [SerializeField] Transform procedureListParent;
    [SerializeField] Button procedureButtonPrefab;

    [SerializeField] List<MachineDefinition> machines = new();

    [SerializeField] MachineDefinition selectedMachine;
    [SerializeField] TrainingMode selectedMode = TrainingMode.Guided;

    private readonly List<Button> machineButtons = new();
    private readonly List<Button> procedureButtons = new();

    private readonly TrainingMode[] modes =
    {
        TrainingMode.Exploration,
        TrainingMode.Guided,
        TrainingMode.Assessment
    };

    public TrainingProcedure CurrentProcedure { get; private set; }

    void Awake()
    {
        ConfigureModeDropdown();
        BuildMachineList();

        selectedMachine = null;

        ShowMainMenu();
    }

    void OnDestroy()
    {
        if (modeDropdown != null)
            modeDropdown.onValueChanged.RemoveListener(OnModeChanged);
    }

    private void ConfigureModeDropdown()
    {
        modeDropdown.ClearOptions();

        modeDropdown.AddOptions(new List<string>
        {
            "Exploration",
            "Guided",
            "Assessment"
        });

        int index = System.Array.IndexOf(modes, selectedMode);

        if (index < 0)
            index = 1;

        modeDropdown.SetValueWithoutNotify(index);
        modeDropdown.RefreshShownValue();

        selectedMode = modes[index];

        modeDropdown.onValueChanged.AddListener(OnModeChanged);
    }

    private void OnModeChanged(int index)
    {
        selectedMode = modes[index];

        BuildProcedureList();
    }

    private void BuildMachineList()
    {
        ClearButtons(machineButtons);

        foreach (MachineDefinition machine in machines)
        {
            if (machine == null)
                continue;

            MachineDefinition captured = machine;

            Button button = CreateButton(
                machineListParent,
                machine.name,
                () => SelectMachine(captured)
            );

            machineButtons.Add(button);
        }
    }

    public void SelectMachine(MachineDefinition machine)
    {
        selectedMachine = machine;

        BuildProcedureList();
    }

    private void BuildProcedureList()
    {
        ClearButtons(procedureButtons);

        if (selectedMachine == null)
            return;

        if (selectedMode == TrainingMode.Exploration)
        {
            Button button = CreateButton(
                procedureListParent,
                "Explore Machine",
                () => StartTraining(null)
            );

            procedureButtons.Add(button);

            return;
        }

        if (selectedMachine.procedures == null)
            return;

        foreach (TrainingProcedure procedure
                 in selectedMachine.procedures)
        {
            if (procedure == null)
                continue;

            TrainingProcedure captured = procedure;

            Button button = CreateButton(
                procedureListParent,
                procedure.displayName,
                () => StartTraining(captured)
            );

            procedureButtons.Add(button);
        }
    }

    private Button CreateButton(
        Transform parent,
        string label,
        UnityAction callback)
    {
        Button button = Instantiate(
            procedureButtonPrefab,
            parent
        );

        TMP_Text text =
            button.GetComponentInChildren<TMP_Text>(true);

        if (text != null)
            text.text = label;

        button.onClick.AddListener(callback);

        return button;
    }

    private void ClearButtons(List<Button> buttons)
    {
        foreach (Button button in buttons)
        {
            if (button == null)
                continue;

            button.gameObject.SetActive(false);
            Destroy(button.gameObject);
        }

        buttons.Clear();
    }

    public void StartTraining(TrainingProcedure procedure)
    {
        if (selectedMachine == null)
            return;

        if (selectedMode != TrainingMode.Exploration &&
            procedure == null)
        {
            return;
        }

        if (!trainingManager.BeginTraining(
            selectedMachine,
            procedure,
            selectedMode))
        {
            return;
        }

        CurrentProcedure = trainingManager.Procedure;

        mainMenuPanel.SetActive(false);
        trainingPanel.SetActive(true);
    }

    public void ShowMainMenu()
    {
        mainMenuPanel.SetActive(true);
        trainingPanel.SetActive(false);
    }

    public void ExitTraining()
    {
        interactionModule.ClearSelection();

        trainingManager.EndSession();

        CurrentProcedure = null;
        selectedMachine = null;

        ClearButtons(procedureButtons);

        ShowMainMenu();
    }

    public void ExitApplication()
    {
        Application.Quit();
    }

}