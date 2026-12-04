using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.EnhancedTouch;
using UnityEngine.UI;
using Touch = UnityEngine.InputSystem.EnhancedTouch.Touch;
using TouchPhase = UnityEngine.InputSystem.TouchPhase;

[RequireComponent(typeof(Camera))]
public class PhotoInputModule : MonoBehaviour
{
    private enum Gesture { Idle, Tap, Pan, Pinch, Blocked }
    [SerializeField] InteractionModule interactionModule;
    [SerializeField] LayerMask raycastMask;
    [SerializeField] float maxZoom = 5f;
    [SerializeField] float zoomSensitivity = 0.0015f;
    [SerializeField] float dragThreshold = 20f;
    private Camera cam;
    private SpriteRenderer image;
    private float fitSize, aspect, previousDistance;
    private Gesture gesture;
    private int trackedID = -1;
    private Vector2 start, previous;
    private bool mousePanning;
    private readonly List<RaycastResult> uiHits = new();

    void Awake() { cam = GetComponent<Camera>(); cam.orthographic = true; }
    void OnEnable() { EnhancedTouchSupport.Enable(); }
    void OnDisable() { EnhancedTouchSupport.Disable(); gesture = Gesture.Idle; mousePanning = false; }

    public void SetImage(SpriteRenderer newImage)
    {
        image = newImage;
        fitSize = 0f;
        if (image != null && image.sprite != null) ResetView();
    }

    void Update()
    {
        if (image == null || image.sprite == null || fitSize <= 0f) return;
        if (!Mathf.Approximately(aspect, cam.aspect)) Refit(false);
        if (Touch.activeTouches.Count > 0) { mousePanning = false; HandleTouch(); }
        else { gesture = Gesture.Idle; HandleMouse(); }
    }

    private void HandleMouse()
    {
        Mouse mouse = Mouse.current;
        if (mouse == null) return;
        Vector2 pos = mouse.position.ReadValue();
        if (mouse.rightButton.wasPressedThisFrame) mousePanning = !OverUI(pos) && cam.pixelRect.Contains(pos);
        if (!mouse.rightButton.isPressed) mousePanning = false;
        if (mousePanning && !mouse.rightButton.wasPressedThisFrame) Pan(mouse.delta.ReadValue());
        float scroll = mouse.scroll.ReadValue().y;
        if (scroll != 0f && !OverUI(pos) && cam.pixelRect.Contains(pos)) Zoom(Mathf.Exp(-scroll * zoomSensitivity), pos);
        if (mouse.leftButton.wasPressedThisFrame && !mouse.rightButton.isPressed) Select(pos);
        if (Keyboard.current != null && Keyboard.current.homeKey.wasPressedThisFrame) ResetView();
    }

    private void HandleTouch()
    {
        var touches = Touch.activeTouches;
        int count = 0;
        Touch first = default, second = default;
        foreach (Touch touch in touches)
        {
            if (!touch.isInProgress) continue;
            if (count == 0) first = touch;
            else if (count == 1) second = touch;
            count++;
        }
        if (count == 0)
        {
            bool tap = gesture == Gesture.Tap && touches.Count == 1 && touches[0].phase == TouchPhase.Ended && touches[0].touchId == trackedID && Vector2.Distance(start, touches[0].screenPosition) <= dragThreshold;
            gesture = Gesture.Idle;
            if (tap) Select(touches[0].screenPosition);
            return;
        }
        if (gesture == Gesture.Blocked) return;
        foreach (Touch touch in touches)
            if (touch.phase == TouchPhase.Began && (OverUI(touch.screenPosition) || !cam.pixelRect.Contains(touch.screenPosition))) { gesture = Gesture.Blocked; return; }
        if (count > 2 || touches.Count > count) { gesture = Gesture.Blocked; return; }
        if (count == 2)
        {
            float distance = Vector2.Distance(first.screenPosition, second.screenPosition);
            if (gesture == Gesture.Pinch && first.phase != TouchPhase.Began && second.phase != TouchPhase.Began && distance > 1f && previousDistance > 1f)
            {
                float factor = previousDistance / distance;
                if (!Mathf.Approximately(factor, 1f)) Zoom(factor, (first.screenPosition + second.screenPosition) * 0.5f);
            }
            gesture = Gesture.Pinch;
            previousDistance = distance;
            return;
        }
        if (gesture == Gesture.Pinch) { gesture = Gesture.Blocked; return; }
        Vector2 pos = first.screenPosition;
        if (gesture == Gesture.Idle)
        {
            if (first.phase != TouchPhase.Began) { gesture = Gesture.Blocked; return; }
            gesture = Gesture.Tap;
            trackedID = first.touchId;
            start = previous = pos;
            return;
        }
        if (first.touchId != trackedID) { gesture = Gesture.Blocked; return; }
        if (gesture == Gesture.Tap && Vector2.Distance(start, pos) > dragThreshold) gesture = Gesture.Pan;
        if (gesture == Gesture.Pan) Pan(pos - previous);
        previous = pos;
    }

    private void Select(Vector2 pos)
    {
        if (!cam.pixelRect.Contains(pos) || OverUI(pos) || interactionModule == null) return;
        if (Physics.Raycast(cam.ScreenPointToRay(pos), out RaycastHit hit, Mathf.Infinity, raycastMask))
        {
            Debug.Log($"Raycast hit: {hit.collider.gameObject.name}");
            InteractableObject anchor = hit.collider.GetComponentInParent<InteractableObject>();
            if (anchor != null) interactionModule.Interact(anchor.machineComponent);
        }
    }

    private bool OverUI(Vector2 pos)
    {
        if (EventSystem.current == null) return false;
        var pointer = new PointerEventData(EventSystem.current) { position = pos };
        uiHits.Clear();
        EventSystem.current.RaycastAll(pointer, uiHits);
        foreach (RaycastResult hit in uiHits) if (hit.module is GraphicRaycaster) return true;
        return false;
    }

    private void Pan(Vector2 delta)
    {
        if (cam.pixelHeight <= 0) return;
        float units = 2f * cam.orthographicSize / cam.pixelHeight;
        transform.position -= new Vector3(delta.x * units, delta.y * units, 0f);
        Clamp();
    }

    private Vector3 WorldPoint(Vector2 pos) => cam.ScreenToWorldPoint(new Vector3(pos.x, pos.y, image.bounds.center.z - transform.position.z));

    private void Zoom(float factor, Vector2 pos)
    {
        Vector3 before = WorldPoint(pos);
        cam.orthographicSize = Mathf.Clamp(cam.orthographicSize * factor, fitSize / Mathf.Max(1f, maxZoom), fitSize);
        transform.position += before - WorldPoint(pos);
        Clamp();
    }

    public void ResetView() { if (image != null && image.sprite != null) Refit(true); }

    private void Refit(bool reset)
    {
        if (cam == null) cam = GetComponent<Camera>();
        if (cam.aspect <= 0f) return;
        float zoom = reset || fitSize <= 0f ? 1f : fitSize / cam.orthographicSize;
        Bounds bounds = image.bounds;
        aspect = cam.aspect;
        fitSize = Mathf.Max(bounds.extents.y, bounds.extents.x / aspect);
        cam.orthographicSize = Mathf.Clamp(fitSize / zoom, fitSize / Mathf.Max(1f, maxZoom), fitSize);
        if (reset) transform.position = new Vector3(bounds.center.x, bounds.center.y, transform.position.z);
        Clamp();
        mousePanning = false;
        gesture = isActiveAndEnabled && Touch.activeTouches.Count > 0 ? Gesture.Blocked : Gesture.Idle;
    }

    private void Clamp()
    {
        Bounds b = image.bounds;
        float h = cam.orthographicSize, w = h * cam.aspect;
        Vector3 p = transform.position;
        p.x = w >= b.extents.x ? b.center.x : Mathf.Clamp(p.x, b.min.x + w, b.max.x - w);
        p.y = h >= b.extents.y ? b.center.y : Mathf.Clamp(p.y, b.min.y + h, b.max.y - h);
        transform.position = p;
    }
}
