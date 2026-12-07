using System;
using UnityEngine;

[CreateAssetMenu(fileName = "PhotoCatalog", menuName = "Training/Photo Catalog")]
public class PhotoCatalog : ScriptableObject
{
    public MachineDefinition machine;
    public string initialPhotoID;
    public PhotoEntry[] photos;
    public StepPhoto[] stepPhotos;

    public PhotoEntry Find(string id)
    {
        if (string.IsNullOrEmpty(id) || photos == null) return null;
        return Array.Find(photos, entry => entry != null && entry.photoID == id);
    }

    public string FindStepPhoto(TrainingProcedure procedure, string stepID)
    {
        if (stepPhotos == null) return null;
        StepPhoto entry = Array.Find(stepPhotos, item => item != null && item.procedure == procedure && item.stepID == stepID);
        return entry?.photoID;
    }
}

[Serializable]
public class PhotoEntry
{
    public string photoID;
    public PhotoView prefab;
    public string left;
    public string right;
    public string up;
    public string down;
}

[Serializable]
public class StepPhoto
{
    public TrainingProcedure procedure;
    public string stepID;
    public string photoID;
}
