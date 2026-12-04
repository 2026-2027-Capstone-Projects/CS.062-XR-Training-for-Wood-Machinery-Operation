// What the UI sends back. The Interaction Engine (#36) should implement this.
// Until #36 is ready, MockInteractionEngine implements it.
public interface IUIActionHandler
{
    void OnProcedureSelected(ProcedureData procedure);
    void OnMachineControl(string panelId, string actionId);
    void OnExitTraining();
}
