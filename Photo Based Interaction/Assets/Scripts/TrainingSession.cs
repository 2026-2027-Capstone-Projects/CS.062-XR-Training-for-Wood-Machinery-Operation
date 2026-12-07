using System;
using System.Collections.Generic;

public enum TrainingMode { Exploration, Guided, Assessment }
public enum TrainingFeedback { Success, IncorrectComponent, IncorrectAction, OutOfSequence, MissingPrerequisite, IncompleteVerification }

[Serializable]
public class TrainingStepResult
{
    public string stepID;
    public bool completed;
    public int attempts;
    public int errors;
    public int hints;
    public float elapsedSeconds;
}

[Serializable]
public class TrainingEvent
{
    public string stepID;
    public string expectedComponentID;
    public string expectedAction;
    public string componentID;
    public string action;
    public string eventType;
    public string result;
    public float elapsedSeconds;
}

[Serializable]
public class TrainingSession
{
    public string sessionID;
    public string machineID;
    public string procedureID;
    public string mode;
    public string startedUtc;
    public string endedUtc;
    public bool completed;
    public float elapsedSeconds;
    public List<TrainingStepResult> steps = new();
    public List<TrainingEvent> events = new();
}
