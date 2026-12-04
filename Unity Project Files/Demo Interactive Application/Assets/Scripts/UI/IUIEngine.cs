// What other systems (Interaction Engine, Training Engine) can ask the UI to do.
// Issue #33: shared contract between UI Engine and Interaction Engine.
public interface IUIEngine
{
    void ShowMainMenu();
    void StartTraining(ProcedureData procedure);
    void ShowInstruction(string text);
    void ShowFeedback(string text, bool isPositive);
    void OpenMachinePanel(string panelId);
    void ClosePanel(string panelId);
}
