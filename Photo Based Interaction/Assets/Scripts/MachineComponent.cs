using System;
using UnityEngine;

public enum ComponentInteractionType
{
    Information,
    DirectAction,
    MultiPosition
}

[CreateAssetMenu(fileName = "MachineComponent", menuName = "Training/Machine Component")]
public class MachineComponent : ScriptableObject
{
    public string componentID;
    public string displayName;
    [TextArea] public string description;

    public ComponentInteractionType interactionType;
    public string directAction = "press";
    public string[] availableActions = Array.Empty<string>();

    public bool SupportsAction(string action)
    {
        if (string.IsNullOrWhiteSpace(action)) return false;

        switch (interactionType)
        {
            case ComponentInteractionType.DirectAction:
                return string.Equals(directAction, action, StringComparison.Ordinal);
            case ComponentInteractionType.MultiPosition:
                return availableActions != null && Array.IndexOf(availableActions, action) >= 0;
            default:
                return false;
        }
    }
}
