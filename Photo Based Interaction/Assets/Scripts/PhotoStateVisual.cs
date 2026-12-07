using UnityEngine;

public class PhotoStateVisual : MonoBehaviour
{
    [SerializeField] SpriteRenderer visual;
    [SerializeField] string stateID;
    [SerializeField] Sprite inactiveSprite;
    [SerializeField] Sprite activeSprite;
    [SerializeField] bool blinkWhenInactive;
    [SerializeField] string blinkRequiredState;
    [SerializeField] float blinkPeriod = 0.8f;
    private bool blink;

    public void Refresh(TrainingManager manager)
    {
        if (visual == null) return;
        bool active = manager.HasState(stateID);
        visual.sprite = active ? activeSprite : inactiveSprite;
        bool blinkAllowed = string.IsNullOrEmpty(blinkRequiredState) || manager.HasState(blinkRequiredState);
        visual.enabled = visual.sprite != null && (active || !blinkWhenInactive || blinkAllowed);
        blink = !active && blinkWhenInactive && blinkAllowed;
    }

    void Update()
    {
        if (blink && visual != null && visual.sprite != null)
            visual.enabled = Mathf.Repeat(Time.unscaledTime, Mathf.Max(0.1f, blinkPeriod)) < Mathf.Max(0.1f, blinkPeriod) * 0.5f;
    }
}
