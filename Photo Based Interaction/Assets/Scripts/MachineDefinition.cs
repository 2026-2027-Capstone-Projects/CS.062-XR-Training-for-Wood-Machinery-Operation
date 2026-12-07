using UnityEngine;

[CreateAssetMenu(fileName = "MachineDefinition", menuName = "Training/Machine Definition")]
public class MachineDefinition : ScriptableObject
{
    public string machineID;
    public string displayName;
    [TextArea] public string description;
    public TrainingProcedure[] procedures;
}
