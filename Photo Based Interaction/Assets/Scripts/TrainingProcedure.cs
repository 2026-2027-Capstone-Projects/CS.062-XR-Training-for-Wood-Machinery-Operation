using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "TrainingProcedure", menuName = "Training/Procedure")]
public class TrainingProcedure : ScriptableObject
{
    public string procedureID;
    public string displayName;
    public string[] initialStates = Array.Empty<string>();
    public List<TrainingStep> steps = new();
}

[Serializable]
public class TrainingStep
{
    public string stepID;
    [TextArea] public string stepDescription;
    public MachineComponent expectedComponent;
    public string expectedAction;
    public string[] requiredStates = Array.Empty<string>();
    public string[] setStates = Array.Empty<string>();
    public string[] clearStates = Array.Empty<string>();
    public bool verificationStep;
    [TextArea] public string[] hints = Array.Empty<string>();
}
