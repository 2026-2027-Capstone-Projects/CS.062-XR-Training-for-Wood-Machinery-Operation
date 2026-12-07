using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    [SerializeField] TrainingManager trainingManager;
    [SerializeField] InteractionModule interactionModule;
    [SerializeField] TMP_Text instructions;
    [SerializeField] TMP_Text feedback;
    [SerializeField] TMP_Text progress;
    [SerializeField] GameObject controlPanel;
    [SerializeField] TMP_Text controlTitle;
    [SerializeField] TMP_Text controlDescription;
    [SerializeField] Transform actionContainer;
    [SerializeField] Button actionButtonPrefab;
    [SerializeField] GameObject hintButton;
    [SerializeField] TMP_Text summary;


    void OnEnable()
    {
        interactionModule.InformationRequested += ShowInformation;
        interactionModule.ControlInterfaceRequested += ShowActions;
        interactionModule.SelectionCleared += CloseControl;
        trainingManager.SessionStarted += OnSessionStarted;
        trainingManager.StepChanged += OnStepChanged;
        trainingManager.FeedbackReceived += OnFeedback;
        trainingManager.ScenarioCompleted += ShowSummary;
        OnSessionStarted();
        OnStepChanged(trainingManager.CurrentStep);
        if (trainingManager.TrainingComplete) ShowSummary();
    }

    void OnDisable()
    {
        interactionModule.InformationRequested -= ShowInformation;
        interactionModule.ControlInterfaceRequested -= ShowActions;
        interactionModule.SelectionCleared -= CloseControl;
        trainingManager.SessionStarted -= OnSessionStarted;
        trainingManager.StepChanged -= OnStepChanged;
        trainingManager.FeedbackReceived -= OnFeedback;
        trainingManager.ScenarioCompleted -= ShowSummary;
    }

    private void OnSessionStarted()
    {
        CloseControl();
        if (feedback != null)
            feedback.text = "";

        if (summary != null)
        {
            summary.text = "";
            summary.gameObject.SetActive(false);
        }
    }

    private void OnStepChanged(TrainingStep step)
    {
        CloseControl();
        if (instructions != null) instructions.text = step != null ? step.stepDescription : trainingManager.TrainingComplete ? "Scenario complete." : trainingManager.IsRunning ? "Explore the machine components." : "";
        if (progress != null && trainingManager.Session != null)
        {
            int completed = trainingManager.Session.steps.FindAll(result => result.completed).Count;
            progress.text = trainingManager.Mode == TrainingMode.Exploration ? "" : $"{completed}/{trainingManager.Steps.Count}";
        }
        if (hintButton != null) hintButton.SetActive(step != null && trainingManager.Mode == TrainingMode.Guided);
    }

    private void OnFeedback(TrainingFeedback result, string message) { if (feedback != null) feedback.text = message; }

    private void ShowInformation(MachineComponent component)
    {
        CloseControl();
        if (controlTitle != null) controlTitle.text = component.displayName;
        if (controlDescription != null) controlDescription.text = component.description;
        OpenControl();
    }

    private void ShowActions(MachineComponent component, int version)
    {
        CloseControl();
        if (controlTitle != null) controlTitle.text = component.displayName;
        if (controlDescription != null) controlDescription.text = trainingManager.Mode == TrainingMode.Assessment ? "Select a simulated action." : component.description;
        if (actionContainer != null && actionButtonPrefab != null && component.availableActions != null)
        {
            foreach (string action in component.availableActions)
            {
                if (string.IsNullOrWhiteSpace(action)) continue;
                string selectedAction = action;
                Button button = Instantiate(actionButtonPrefab, actionContainer);
                TMP_Text label = button.GetComponentInChildren<TMP_Text>(true);
                if (label != null) label.text = selectedAction;
                button.onClick.AddListener(() => interactionModule.SubmitAction(component, selectedAction, version));
            }
        }
        OpenControl();
    }

    private void OpenControl()
    {
        if (controlPanel == null)
            return;

        controlPanel.SetActive(true);
        controlPanel.transform.SetAsLastSibling();

        CanvasGroup group = controlPanel.GetComponent<CanvasGroup>();

        if (group != null)
        {
            group.alpha = 1f;
            group.interactable = true;
            group.blocksRaycasts = true;
        }

        foreach (Button button in controlPanel.GetComponentsInChildren<Button>())
        {
            button.interactable = true;
        }

        LayoutRebuilder.ForceRebuildLayoutImmediate(
            controlPanel.GetComponent<RectTransform>()
        );

        Canvas.ForceUpdateCanvases();
    }

    private void CloseControl()
    {
        if (controlPanel != null) controlPanel.SetActive(false);
        if (actionContainer == null) return;
        for (int i = actionContainer.childCount - 1; i >= 0; i--)
        {
            GameObject child = actionContainer.GetChild(i).gameObject;
            child.SetActive(false);
            Destroy(child);
        }
    }

    public void DismissControl() => interactionModule.ClearSelection();
    public void RequestHint()
    {
        string hint = trainingManager.RequestHint();
        if (hint != null && feedback != null) feedback.text = hint;
    }
    public void RestartTraining() => trainingManager.RestartTraining();
    public void SaveSession() => trainingManager.SaveSession();

    private void ShowSummary()
    {
        if (summary == null || trainingManager.Session == null) return;
        var session = trainingManager.Session;
        var text = new StringBuilder($"Completed {session.steps.FindAll(s => s.completed).Count}/{session.steps.Count} steps\nElapsed: {session.elapsedSeconds:F1}s\n");
        int errors = 0, hints = 0, attempts = 0;
        foreach (TrainingStepResult step in session.steps) { errors += step.errors; hints += step.hints; attempts += step.attempts; }
        text.AppendLine($"Attempts: {attempts} | Errors: {errors} | Hints: {hints}");
        foreach (TrainingStepResult step in session.steps) text.AppendLine($"{step.stepID}: {step.errors} errors, {step.hints} hints, {step.elapsedSeconds:F1}s");
        text.AppendLine("Simulation completion is not authorization to operate machinery.");
        summary.text = text.ToString();
        summary.gameObject.SetActive(true);
    }
}
