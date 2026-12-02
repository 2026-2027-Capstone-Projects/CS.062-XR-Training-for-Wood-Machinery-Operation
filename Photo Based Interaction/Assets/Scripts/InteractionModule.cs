using System;
using UnityEngine;

public class InteractionModule : MonoBehaviour
{
    [SerializeField] TrainingManager trainingManager;

    private int selectionVersion;
    public MachineComponent SelectedComponent { get; private set; }
    public event Action<MachineComponent> InformationRequested;
    public event Action<MachineComponent, int> ControlInterfaceRequested;
    public event Action SelectionCleared;

    void OnEnable()
    {
        trainingManager.SessionStarted += ClearSelection;
        trainingManager.StepChanged += OnStepChanged;
    }

    void OnDisable()
    {
        trainingManager.SessionStarted -= ClearSelection;
        trainingManager.StepChanged -= OnStepChanged;
        ClearSelection();
    }

    private void OnStepChanged(TrainingStep step) => ClearSelection();

    public void Interact(MachineComponent component)
    {
        if (component == null) return;
        ClearSelection();
        if (!trainingManager.ValidateSelection(component)) return;
        SelectedComponent = component;
        if (trainingManager.Mode == TrainingMode.Exploration || component.interactionType == ComponentInteractionType.Information)
        {
            InformationRequested?.Invoke(component);
            return;
        }
        if (component.interactionType == ComponentInteractionType.DirectAction)
            SubmitAction(component, component.directAction, selectionVersion);
        else if (component.interactionType == ComponentInteractionType.MultiPosition)
            ControlInterfaceRequested?.Invoke(component, selectionVersion);
    }

    public bool SubmitAction(MachineComponent component, string action, int version)
    {
        if (component == null || component != SelectedComponent || version != selectionVersion) return false;
        return trainingManager.SubmitAction(component, action);
    }

    public void ClearSelection()
    {
        selectionVersion++;
        SelectedComponent = null;
        SelectionCleared?.Invoke();
    }
}
