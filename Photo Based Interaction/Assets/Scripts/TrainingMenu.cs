using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TrainingMenu : MonoBehaviour
{
    [SerializeField] TrainingManager trainingManager;
    [SerializeField] MachineDefinition[] machines;
    [SerializeField] TMP_Dropdown machineDropdown;
    [SerializeField] TMP_Dropdown procedureDropdown;
    [SerializeField] Toggle safetyAcknowledged;
    [SerializeField] GameObject menuPanel;

    void OnEnable()
    {
        var names = new List<string>();
        if (machines != null)
            foreach (MachineDefinition machine in machines) names.Add(machine != null ? machine.displayName : "Unassigned machine");
        machineDropdown.ClearOptions();
        machineDropdown.AddOptions(names);
        machineDropdown.onValueChanged.AddListener(OnMachineChanged);
        OnMachineChanged(machineDropdown.value);
    }

    void OnDisable() => machineDropdown.onValueChanged.RemoveListener(OnMachineChanged);

    private MachineDefinition SelectedMachine => machines != null && machineDropdown.value >= 0 && machineDropdown.value < machines.Length ? machines[machineDropdown.value] : null;

    private void OnMachineChanged(int index)
    {
        var names = new List<string>();
        MachineDefinition machine = SelectedMachine;
        if (machine != null && machine.procedures != null)
            foreach (TrainingProcedure procedure in machine.procedures) names.Add(procedure != null ? procedure.displayName : "Unassigned procedure");
        procedureDropdown.ClearOptions();
        procedureDropdown.AddOptions(names);
        if (safetyAcknowledged != null) safetyAcknowledged.isOn = false;
    }

    public void BeginExploration() => Begin(TrainingMode.Exploration);
    public void BeginGuided() => Begin(TrainingMode.Guided);
    public void BeginAssessment() => Begin(TrainingMode.Assessment);

    private void Begin(TrainingMode mode)
    {
        MachineDefinition machine = SelectedMachine;
        if (machine == null) return;
        TrainingProcedure procedure = null;
        if (mode != TrainingMode.Exploration)
        {
            if (safetyAcknowledged == null || !safetyAcknowledged.isOn) return;
            int index = procedureDropdown.value;
            if (machine.procedures == null || index < 0 || index >= machine.procedures.Length) return;
            procedure = machine.procedures[index];
        }
        if (trainingManager.BeginTraining(machine, procedure, mode) && menuPanel != null) menuPanel.SetActive(false);
    }

    public void OpenMenu()
    {
        if (safetyAcknowledged != null) safetyAcknowledged.isOn = false;
        if (menuPanel != null) menuPanel.SetActive(true);
    }
}
