using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
public class InteractableObject : MonoBehaviour
{
    public MachineComponent machineComponent;
    [SerializeField] GameObject highlight;

    public void SetHighlighted(bool visible)
    {
        if (highlight != null) highlight.SetActive(visible);
    }
}
