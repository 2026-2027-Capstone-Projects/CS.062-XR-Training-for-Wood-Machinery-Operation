using UnityEngine;

// Temporary stand in for the real Interaction Engine (#36).
// Walks through the dummy procedure steps so the UI can be tested end to end.
public class MockInteractionEngine : MonoBehaviour, IUIActionHandler
{
    [SerializeField] UIEngine ui;
    [SerializeField] string machinePanelId = "press";

    ProcedureData current;
    int step;

    public void OnProcedureSelected(ProcedureData procedure)
    {
        Debug.Log($"Mock: procedure selected {procedure.procedureId}");
        current = procedure;
        step = 0;
        ui.StartTraining(procedure);
        ui.OpenMachinePanel(machinePanelId);
        ShowStep();
    }

    public void OnMachineControl(string panelId, string actionId)
    {
        Debug.Log($"Mock: machine action {panelId}/{actionId}");
        if (current == null) return;

        ui.ShowFeedback($"'{actionId}' received", true);
        step++;
        if (step < current.steps.Length) ShowStep();
        else
        {
            ui.ShowInstruction("Procedure complete.");
            ui.ClosePanel(panelId);
        }
    }

    public void OnExitTraining()
    {
        Debug.Log("Mock: exit training");
        current = null;
        ui.ShowMainMenu();
    }

    void ShowStep()
    {
        if (current.steps == null || current.steps.Length == 0)
        {
            ui.ShowInstruction("This procedure has no steps.");
            return;
        }
        ui.ShowInstruction($"Step {step + 1}/{current.steps.Length}: {current.steps[step]}");
    }
}
