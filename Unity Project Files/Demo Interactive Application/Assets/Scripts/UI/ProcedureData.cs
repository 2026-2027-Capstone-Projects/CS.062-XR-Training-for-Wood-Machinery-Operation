using UnityEngine;

// Dummy procedure data for development (issue #33 allows dummy procedures).
// Create one via: Assets > Create > Training > Procedure
[CreateAssetMenu(menuName = "Training/Procedure")]
public class ProcedureData : ScriptableObject
{
    public string procedureId;
    public string displayName;
    [TextArea] public string[] steps;
}
