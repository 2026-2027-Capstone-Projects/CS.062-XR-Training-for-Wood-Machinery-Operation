using UnityEngine;

// A machine specific control panel (for example the press controls).
// Hook each Button's OnClick to SendAction and type an action id like "start" or "stop".
public class MachinePanel : MonoBehaviour
{
    public string panelId;
    UIEngine engine;

    public void Init(UIEngine uiEngine)
    {
        engine = uiEngine;
        gameObject.SetActive(false);
    }

    public void SendAction(string actionId)
    {
        if (engine != null) engine.ForwardMachineAction(panelId, actionId);
    }
}
