using System.Collections.Generic;
using UnityEditor.Rendering;
using UnityEngine;
public enum TrainingMode
{
    Exploration, Guided, Assesment
}

public class TrainingManager : MonoBehaviour
{

    public TrainingMode mode = TrainingMode.Exploration;

    [SerializeField] List<TrainingStep> steps;

    [SerializeField] int currentStep;

    [SerializeField] bool inOrder = true;
    [SerializeField] bool trainingComplete = false;

    public List<TrainingStep> Steps { get { return steps; } }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        DisplayInstructions(steps[currentStep]);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void DisplayInstructions(TrainingStep step)
    {
        Debug.Log(step.name + ", " + step.stepDescription);
    }

    public void CompleteStep(MachineComponent component)
    {
        foreach (TrainingStep step in component.linkedSteps)
        {
            if(step == steps[currentStep])
            {
                inOrder = true;
                currentStep++;
                if(step.nextID == -1)
                {
                    trainingComplete = true;
                    Debug.Log("Scenario Complete");
                    return;
                }
                DisplayInstructions(steps[currentStep]);
                return;
            }
        }
        inOrder = false;
        Debug.Log("Incorrect Button Pressed");
    }
}
