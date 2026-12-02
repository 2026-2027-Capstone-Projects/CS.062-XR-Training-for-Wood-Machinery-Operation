using System;
using UnityEngine;

public class PhotoManager : MonoBehaviour
{
    [SerializeField] TrainingManager trainingManager;
    [SerializeField] InteractionModule interactionModule;
    [SerializeField] PhotoInputModule photoInputModule;
    [SerializeField] PhotoCatalog[] catalogs;
    [SerializeField] GameObject LeftNav, RightNav, UpNav, DownNav;
    [SerializeField] bool alwaysHighlightGuided;
    [SerializeField] bool autoNavigateAssessment;

    private PhotoCatalog catalog;
    private PhotoEntry currentPhoto;
    private PhotoView currentView;
    private InteractableObject[] anchors = Array.Empty<InteractableObject>();
    private PhotoStateVisual[] visuals = Array.Empty<PhotoStateVisual>();
    private bool hintHighlight;

    void OnEnable()
    {
        trainingManager.SessionStarted += OnSessionStarted;
        trainingManager.StepChanged += OnStepChanged;
        trainingManager.StateChanged += RefreshVisuals;
        trainingManager.HintRequested += OnHintRequested;
        if (trainingManager.Session != null) { OnSessionStarted(); OnStepChanged(trainingManager.CurrentStep); }
    }

    void OnDisable()
    {
        trainingManager.SessionStarted -= OnSessionStarted;
        trainingManager.StepChanged -= OnStepChanged;
        trainingManager.StateChanged -= RefreshVisuals;
        trainingManager.HintRequested -= OnHintRequested;
        Unload();
    }

    private void OnSessionStarted()
    {
        Unload();
        hintHighlight = false;
        catalog = catalogs == null ? null : Array.Find(catalogs, item => item != null && item.machine == trainingManager.Machine);
        if (catalog == null) { Debug.LogError("No photo catalog for selected machine."); return; }
        string initialID = catalog.initialPhotoID;
        TrainingStep step = trainingManager.CurrentStep;
        if (step != null && (trainingManager.Mode == TrainingMode.Guided || autoNavigateAssessment))
        {
            string mappedID = catalog.FindStepPhoto(trainingManager.Procedure, step.stepID);
            if (!string.IsNullOrEmpty(mappedID)) initialID = mappedID;
        }
        LoadPhoto(initialID);
    }

    private void OnStepChanged(TrainingStep step)
    {
        hintHighlight = false;
        if (step != null && catalog != null && (trainingManager.Mode == TrainingMode.Guided || autoNavigateAssessment))
        {
            string id = catalog.FindStepPhoto(trainingManager.Procedure, step.stepID);
            if (!string.IsNullOrEmpty(id)) LoadPhoto(id);
        }
        RefreshHighlights();
    }

    private void OnHintRequested(TrainingStep step, int index)
    {
        hintHighlight = true;
        RefreshHighlights();
    }

    public void LoadPhoto(string id)
    {
        PhotoEntry next = catalog != null ? catalog.Find(id) : null;
        if (next == null || next.prefab == null || next.prefab.image == null || next.prefab.image.sprite == null) return;
        if (currentView != null && currentPhoto == next) { RefreshVisuals(); RefreshHighlights(); return; }
        interactionModule.ClearSelection();
        Unload();
        currentView = Instantiate(next.prefab, transform);
        currentPhoto = next;
        anchors = currentView.GetComponentsInChildren<InteractableObject>(true);
        visuals = currentView.GetComponentsInChildren<PhotoStateVisual>(true);
        photoInputModule.SetImage(currentView.image);
        Physics.SyncTransforms();
        RefreshVisuals();
        RefreshHighlights();
        RefreshNavigation();
    }

    private void Unload()
    {
        photoInputModule.SetImage(null);
        if (currentView != null) { currentView.gameObject.SetActive(false); Destroy(currentView.gameObject); }
        currentView = null;
        currentPhoto = null;
        anchors = Array.Empty<InteractableObject>();
        visuals = Array.Empty<PhotoStateVisual>();
        RefreshNavigation();
    }

    private void RefreshVisuals()
    {
        foreach (PhotoStateVisual visual in visuals) visual.Refresh(trainingManager);
    }

    private void RefreshHighlights()
    {
        foreach (InteractableObject anchor in anchors)
        {
            bool visible = trainingManager.IsRunning && anchor.machineComponent != null &&
                (trainingManager.Mode == TrainingMode.Exploration ||
                (trainingManager.Mode == TrainingMode.Guided && (alwaysHighlightGuided || hintHighlight) &&
                trainingManager.CurrentStep != null && anchor.machineComponent == trainingManager.CurrentStep.expectedComponent));
            anchor.SetHighlighted(visible);
        }
    }

    private void RefreshNavigation()
    {
        SetNav(LeftNav, currentPhoto?.left);
        SetNav(RightNav, currentPhoto?.right);
        SetNav(UpNav, currentPhoto?.up);
        SetNav(DownNav, currentPhoto?.down);
    }

    private void SetNav(GameObject button, string id)
    {
        if (button != null) button.SetActive(catalog != null && catalog.Find(id) != null);
    }

    public void LeftNavCallback() => LoadPhoto(currentPhoto?.left);
    public void RightNavCallback() => LoadPhoto(currentPhoto?.right);
    public void UpNavCallback() => LoadPhoto(currentPhoto?.up);
    public void DownNavCallback() => LoadPhoto(currentPhoto?.down);
}
