using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class TrainingManager : MonoBehaviour
{
    [SerializeField] MachineDefinition startingMachine;
    [SerializeField] TrainingProcedure startingProcedure;
    [SerializeField] TrainingMode startingMode = TrainingMode.Exploration;
    [SerializeField] bool startOnPlay = true;

    private readonly HashSet<string> states = new(StringComparer.Ordinal);
    private int currentIndex;
    private float sessionStart;
    private float stepStart;
    private bool submitting;
    private static readonly TrainingStep[] noSteps = Array.Empty<TrainingStep>();

    public MachineDefinition Machine { get; private set; }
    public TrainingProcedure Procedure { get; private set; }
    public TrainingMode Mode { get; private set; }
    public TrainingSession Session { get; private set; }
    public bool IsRunning => Session != null && !Session.completed && string.IsNullOrEmpty(Session.endedUtc);
    public bool TrainingComplete => Session != null && Session.completed;
    public IReadOnlyList<TrainingStep> Steps => Procedure != null && Procedure.steps != null ? (IReadOnlyList<TrainingStep>)Procedure.steps : noSteps;
    public TrainingStep CurrentStep => IsRunning && Mode != TrainingMode.Exploration && currentIndex >= 0 && currentIndex < Steps.Count ? Steps[currentIndex] : null;

    public event Action SessionStarted;
    public event Action<TrainingStep> StepChanged;
    public event Action<TrainingStep> StepCompleted;
    public event Action<TrainingFeedback, string> FeedbackReceived;
    public event Action StateChanged;
    public event Action<TrainingStep, int> HintRequested;
    public event Action ScenarioCompleted;

    void Start()
    {
        if (startOnPlay && Session == null)
            BeginTraining(startingMachine, startingProcedure, startingMode);
    }

    public void StartTraining(TrainingProcedure procedure)
    {
        TryStartTraining(procedure);
    }

    public bool TryStartTraining(TrainingProcedure procedure)
    {
        if (procedure == null)
            return ConfigurationError("No procedure selected.");

        if (startingMode == TrainingMode.Exploration)
            return ConfigurationError(
                "Select Guided or Assessment mode to start a procedure."
            );

        return BeginTraining(
            startingMachine,
            procedure,
            startingMode
        );
    }

    public bool BeginTraining(MachineDefinition machine, TrainingProcedure procedure, TrainingMode mode)
    {
        if (submitting || !ValidateDefinition(machine, procedure, mode)) return false;
        if (IsRunning) EndSession();

        Machine = machine;
        Procedure = mode == TrainingMode.Exploration ? null : procedure;
        Mode = mode;
        currentIndex = 0;
        states.Clear();
        if (Procedure != null) AddStates(Procedure.initialStates);

        Session = new TrainingSession
        {
            sessionID = Guid.NewGuid().ToString("N"),
            machineID = machine.machineID,
            procedureID = Procedure != null ? Procedure.procedureID : "",
            mode = mode.ToString(),
            startedUtc = DateTime.UtcNow.ToString("o")
        };

        foreach (TrainingStep step in Steps)
            Session.steps.Add(new TrainingStepResult { stepID = step.stepID });

        sessionStart = stepStart = Time.unscaledTime;
        SessionStarted?.Invoke();
        StateChanged?.Invoke();
        StepChanged?.Invoke(CurrentStep);
        return true;
    }

    public bool RestartTraining()
    {
        return BeginTraining(Machine, Procedure, Mode);
    }

    public bool ValidateSelection(MachineComponent component)
    {
        if (!IsRunning || component == null || submitting) return false;
        if (Mode == TrainingMode.Exploration)
        {
            Record("selection", component, "", "explored");
            return true;
        }
        if (CurrentStep == null) return false;
        if (component != CurrentStep.expectedComponent)
        {
            Reject(component, "", "selection", IsLater(component) ? TrainingFeedback.OutOfSequence : TrainingFeedback.IncorrectComponent);
            return false;
        }
        Record("selection", component, "", "selected");
        return true;
    }

    public bool SubmitAction(MachineComponent component, string action)
    {
        if (submitting || CurrentStep == null || component == null) return false;
        submitting = true;
        try
        {
            TrainingStep step = CurrentStep;
            if (component != step.expectedComponent)
                return Reject(component, action, "action", IsLater(component) ? TrainingFeedback.OutOfSequence : TrainingFeedback.IncorrectComponent);
            if (!component.SupportsAction(action) || !string.Equals(action, step.expectedAction, StringComparison.Ordinal))
                return Reject(component, action, "action", step.verificationStep ? TrainingFeedback.IncompleteVerification : TrainingFeedback.IncorrectAction);
            if (step.requiredStates != null)
                foreach (string state in step.requiredStates)
                    if (!HasState(state)) return Reject(component, action, "action", TrainingFeedback.MissingPrerequisite);

            TrainingStepResult result = Session.steps[currentIndex];
            result.attempts++;
            result.completed = true;
            result.elapsedSeconds = Time.unscaledTime - stepStart;
            Record("action", component, action, TrainingFeedback.Success.ToString());
            if (step.clearStates != null)
                foreach (string state in step.clearStates) states.Remove(state);
            AddStates(step.setStates);

            currentIndex++;
            stepStart = Time.unscaledTime;
            bool finished = currentIndex >= Steps.Count;
            if (finished)
            {
                Session.completed = true;
                Session.endedUtc = DateTime.UtcNow.ToString("o");
                Session.elapsedSeconds = Time.unscaledTime - sessionStart;
            }
            StateChanged?.Invoke();
            StepCompleted?.Invoke(step);
            FeedbackReceived?.Invoke(TrainingFeedback.Success, "Step completed.");
            StepChanged?.Invoke(CurrentStep);
            if (finished)
            {
                SaveSession();
                ScenarioCompleted?.Invoke();
            }
            return true;
        }
        finally { submitting = false; }
    }

    public bool HasState(string state) => !string.IsNullOrEmpty(state) && states.Contains(state);

    public bool IsStepCompleted(string stepID)
    {
        if (Session == null) return false;
        return Session.steps.Exists(result => result.stepID == stepID && result.completed);
    }

    public string RequestHint()
    {
        TrainingStep step = CurrentStep;
        if (Mode != TrainingMode.Guided || step == null) return null;
        TrainingStepResult result = Session.steps[currentIndex];
        int hintIndex = result.hints++;
        Record("hint", null, "", "requested");
        HintRequested?.Invoke(step, hintIndex);
        return step.hints != null && step.hints.Length > 0 ? step.hints[Mathf.Min(hintIndex, step.hints.Length - 1)] : "Look for the control associated with this step.";
    }

    private bool Reject(MachineComponent component, string action, string eventType, TrainingFeedback feedback)
    {
        TrainingStepResult result = Session.steps[currentIndex];
        result.attempts++;
        result.errors++;
        result.elapsedSeconds = Time.unscaledTime - stepStart;
        Record(eventType, component, action, feedback.ToString());
        string message = Mode == TrainingMode.Assessment ? "Incorrect interaction." : feedback switch
        {
            TrainingFeedback.IncorrectComponent => "Incorrect component selected.",
            TrainingFeedback.IncorrectAction => "Incorrect control action.",
            TrainingFeedback.OutOfSequence => "This component belongs to a later step.",
            TrainingFeedback.MissingPrerequisite => "A required simulated machine condition is missing.",
            TrainingFeedback.IncompleteVerification => "Verification is incomplete.",
            _ => "Incorrect interaction."
        };
        FeedbackReceived?.Invoke(feedback, message);
        return false;
    }

    private bool IsLater(MachineComponent component)
    {
        for (int i = currentIndex + 1; i < Steps.Count; i++)
            if (Steps[i].expectedComponent == component) return true;
        return false;
    }

    private void AddStates(string[] values)
    {
        if (values == null) return;
        foreach (string value in values)
            if (!string.IsNullOrWhiteSpace(value)) states.Add(value);
    }

    private void Record(string eventType, MachineComponent component, string action, string result)
    {
        TrainingStep step = CurrentStep;
        Session.events.Add(new TrainingEvent
        {
            stepID = step?.stepID ?? "",
            expectedComponentID = step?.expectedComponent != null ? step.expectedComponent.componentID : "",
            expectedAction = step?.expectedAction ?? "",
            componentID = component != null ? component.componentID : "",
            action = action,
            eventType = eventType,
            result = result,
            elapsedSeconds = Time.unscaledTime - sessionStart
        });
    }

    public void EndSession()
    {
        if (!IsRunning || submitting) return;
        if (CurrentStep != null) Session.steps[currentIndex].elapsedSeconds = Time.unscaledTime - stepStart;
        Session.elapsedSeconds = Time.unscaledTime - sessionStart;
        Session.endedUtc = DateTime.UtcNow.ToString("o");
        SaveSession();
        StepChanged?.Invoke(null);
    }

    public string SaveSession()
    {
        if (Session == null) return null;
        if (IsRunning)
        {
            Session.elapsedSeconds = Time.unscaledTime - sessionStart;
            if (CurrentStep != null) Session.steps[currentIndex].elapsedSeconds = Time.unscaledTime - stepStart;
        }
        try
        {
            string folder = Path.Combine(Application.persistentDataPath, "TrainingSessions");
            Directory.CreateDirectory(folder);
            string path = Path.Combine(folder, Session.sessionID + ".json");
            File.WriteAllText(path, JsonUtility.ToJson(Session, true));
            return path;
        }
        catch (Exception ex)
        {
            Debug.LogError("Could not save training session: " + ex.Message);
            return null;
        }
    }

    void OnApplicationPause(bool paused)
    {
        if (paused && IsRunning) SaveSession();
    }

    void OnApplicationQuit()
    {
        if (IsRunning) EndSession();
    }

    private bool ValidateDefinition(MachineDefinition machine, TrainingProcedure procedure, TrainingMode mode)
    {
        if (machine == null || string.IsNullOrWhiteSpace(machine.machineID)) return ConfigurationError("Missing machine or machine ID.");
        if (mode == TrainingMode.Exploration) return true;
        if (procedure == null || machine.procedures == null || Array.IndexOf(machine.procedures, procedure) < 0 || string.IsNullOrWhiteSpace(procedure.procedureID) || procedure.steps == null || procedure.steps.Count == 0)
            return ConfigurationError("Select a nonempty procedure registered on the machine.");
        var ids = new HashSet<string>(StringComparer.Ordinal);
        var controls = new Dictionary<string, MachineComponent>(StringComparer.Ordinal);
        var predicted = new HashSet<string>(StringComparer.Ordinal);
        if (procedure.initialStates != null) foreach (string value in procedure.initialStates) if (!string.IsNullOrWhiteSpace(value)) predicted.Add(value);
        foreach (TrainingStep step in procedure.steps)
        {
            if (step == null || string.IsNullOrWhiteSpace(step.stepID) || !ids.Add(step.stepID) || step.expectedComponent == null || string.IsNullOrWhiteSpace(step.expectedComponent.componentID) || !step.expectedComponent.SupportsAction(step.expectedAction))
                return ConfigurationError("Invalid step ID, component or expected action.");
            string id = step.expectedComponent.componentID;
            if (controls.TryGetValue(id, out MachineComponent existing) && existing != step.expectedComponent)
                return ConfigurationError("Duplicate component ID: " + id);
            controls[id] = step.expectedComponent;
            if (step.requiredStates != null)
                foreach (string value in step.requiredStates)
                    if (string.IsNullOrWhiteSpace(value) || !predicted.Contains(value)) return ConfigurationError("Unreachable prerequisite at step " + step.stepID + ": " + value);
            if (step.clearStates != null) foreach (string value in step.clearStates) predicted.Remove(value);
            if (step.setStates != null) foreach (string value in step.setStates) if (!string.IsNullOrWhiteSpace(value)) predicted.Add(value);
        }
        return true;
    }

    private bool ConfigurationError(string message)
    {
        Debug.LogError("Training configuration: " + message);
        return false;
    }
}
