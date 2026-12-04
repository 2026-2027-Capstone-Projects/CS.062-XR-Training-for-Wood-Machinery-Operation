using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

// Issue #33 helper: builds a separate test scene for the UI Engine,
// so we never touch teammates' scenes. Menu: Tools > UI Engine > Build Test Scene
public static class UIEngineTestSceneBuilder
{
    const string Folder = "Assets/Scenes/UIEngineTest";

    [MenuItem("Tools/UI Engine/Build Test Scene")]
    public static void Build()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

        if (!AssetDatabase.IsValidFolder("Assets/Scenes")) AssetDatabase.CreateFolder("Assets", "Scenes");
        if (!AssetDatabase.IsValidFolder(Folder)) AssetDatabase.CreateFolder("Assets/Scenes", "UIEngineTest");

        // Dummy procedure
        string procedurePath = Folder + "/DummyPressStartup.asset";
        var procedure = AssetDatabase.LoadAssetAtPath<ProcedureData>(procedurePath);
        if (procedure == null)
        {
            procedure = ScriptableObject.CreateInstance<ProcedureData>();
            procedure.procedureId = "press_startup";
            procedure.displayName = "Press Startup (Dummy)";
            procedure.steps = new[]
            {
                "Check that the work area is clear.",
                "Press START to turn on the press.",
                "Press STOP when the cycle is finished."
            };
            AssetDatabase.CreateAsset(procedure, procedurePath);
        }

        // Event system (new Input System)
        var eventSystem = new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
        eventSystem.GetComponent<InputSystemUIInputModule>().AssignDefaultActions();

        // Canvas
        var canvasGo = new GameObject("UICanvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        canvasGo.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = canvasGo.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1080, 1920);
        scaler.matchWidthOrHeight = 0.5f;
        Transform canvas = canvasGo.transform;

        // Main menu
        var mainMenu = Panel("MainMenuPanel", canvas, Vector2.zero, Vector2.one, new Color(0.12f, 0.12f, 0.14f, 1f));
        Label("MenuTitle", mainMenu, "Wood Machinery Training", 72, new Vector2(0.05f, 0.8f), new Vector2(0.95f, 0.95f));
        Label("MenuHint", mainMenu, "Select a procedure", 44, new Vector2(0.05f, 0.72f), new Vector2(0.95f, 0.8f));
        var list = Rect("ProcedureList", mainMenu, new Vector2(0.15f, 0.3f), new Vector2(0.85f, 0.7f));
        var layout = list.gameObject.AddComponent<VerticalLayoutGroup>();
        layout.spacing = 24;
        layout.childAlignment = TextAnchor.UpperCenter;
        layout.childControlWidth = true;
        layout.childControlHeight = true;
        layout.childForceExpandWidth = true;
        layout.childForceExpandHeight = false;

        // Procedure button prefab
        var template = MakeButton("ProcedureButton", null, "Procedure", Vector2.zero, Vector2.one);
        template.gameObject.AddComponent<LayoutElement>().preferredHeight = 140;
        var buttonPrefab = PrefabUtility.SaveAsPrefabAsset(template.gameObject, Folder + "/ProcedureButton.prefab").GetComponent<Button>();
        Object.DestroyImmediate(template.gameObject);

        // Training screen
        var training = Panel("TrainingPanel", canvas, Vector2.zero, Vector2.one, new Color(0f, 0f, 0f, 0.35f));
        var titleText = Label("TrainingTitle", training, "", 60, new Vector2(0.05f, 0.88f), new Vector2(0.95f, 0.97f));
        var instructionText = Label("InstructionText", training, "", 48, new Vector2(0.05f, 0.66f), new Vector2(0.95f, 0.87f));
        var feedbackText = Label("FeedbackText", training, "", 44, new Vector2(0.05f, 0.56f), new Vector2(0.95f, 0.65f));
        var exitButton = MakeButton("ExitButton", training, "Exit", new Vector2(0.05f, 0.03f), new Vector2(0.4f, 0.1f));

        // Machine specific panel (press)
        var pressRect = Panel("PressPanel", canvas, new Vector2(0.1f, 0.15f), new Vector2(0.9f, 0.45f), new Color(0.2f, 0.25f, 0.35f, 0.95f));
        Label("PressLabel", pressRect, "Press Controls", 48, new Vector2(0.05f, 0.7f), new Vector2(0.95f, 0.95f));
        var machinePanel = pressRect.gameObject.AddComponent<MachinePanel>();
        machinePanel.panelId = "press";
        var startButton = MakeButton("StartButton", pressRect, "START", new Vector2(0.08f, 0.15f), new Vector2(0.46f, 0.6f));
        var stopButton = MakeButton("StopButton", pressRect, "STOP", new Vector2(0.54f, 0.15f), new Vector2(0.92f, 0.6f));
        UnityEventTools.AddStringPersistentListener(startButton.onClick, machinePanel.SendAction, "start");
        UnityEventTools.AddStringPersistentListener(stopButton.onClick, machinePanel.SendAction, "stop");

        // Engines
        var uiEngine = new GameObject("UIEngine").AddComponent<UIEngine>();
        var mock = new GameObject("MockInteractionEngine").AddComponent<MockInteractionEngine>();

        var ui = new SerializedObject(uiEngine);
        ui.FindProperty("mainMenuPanel").objectReferenceValue = mainMenu.gameObject;
        ui.FindProperty("trainingPanel").objectReferenceValue = training.gameObject;
        ui.FindProperty("procedureListParent").objectReferenceValue = list;
        ui.FindProperty("procedureButtonPrefab").objectReferenceValue = buttonPrefab;
        var procedures = ui.FindProperty("procedures");
        procedures.arraySize = 1;
        procedures.GetArrayElementAtIndex(0).objectReferenceValue = procedure;
        ui.FindProperty("titleText").objectReferenceValue = titleText;
        ui.FindProperty("instructionText").objectReferenceValue = instructionText;
        ui.FindProperty("feedbackText").objectReferenceValue = feedbackText;
        ui.FindProperty("exitButton").objectReferenceValue = exitButton;
        var panels = ui.FindProperty("machinePanels");
        panels.arraySize = 1;
        panels.GetArrayElementAtIndex(0).objectReferenceValue = machinePanel;
        ui.FindProperty("actionHandlerSource").objectReferenceValue = mock;
        ui.ApplyModifiedPropertiesWithoutUndo();

        var mockSo = new SerializedObject(mock);
        mockSo.FindProperty("ui").objectReferenceValue = uiEngine;
        mockSo.ApplyModifiedPropertiesWithoutUndo();

        EditorSceneManager.SaveScene(scene, Folder + "/UIEngineTest.unity");
        AssetDatabase.SaveAssets();
        Debug.Log("UI Engine test scene built at " + Folder + "/UIEngineTest.unity. Press Play to test.");
    }

    static RectTransform Rect(string name, Transform parent, Vector2 min, Vector2 max)
    {
        var go = new GameObject(name, typeof(RectTransform));
        var rect = go.GetComponent<RectTransform>();
        if (parent != null) rect.SetParent(parent, false);
        rect.anchorMin = min;
        rect.anchorMax = max;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
        return rect;
    }

    static RectTransform Panel(string name, Transform parent, Vector2 min, Vector2 max, Color color)
    {
        var rect = Rect(name, parent, min, max);
        rect.gameObject.AddComponent<Image>().color = color;
        return rect;
    }

    static TextMeshProUGUI Label(string name, Transform parent, string text, float size, Vector2 min, Vector2 max)
    {
        var rect = Rect(name, parent, min, max);
        var label = rect.gameObject.AddComponent<TextMeshProUGUI>();
        label.text = text;
        label.fontSize = size;
        label.alignment = TextAlignmentOptions.Center;
        label.color = Color.white;
        label.textWrappingMode = TextWrappingModes.Normal;
        return label;
    }

    static Button MakeButton(string name, Transform parent, string text, Vector2 min, Vector2 max)
    {
        var rect = Rect(name, parent, min, max);
        rect.gameObject.AddComponent<Image>().color = Color.white;
        var button = rect.gameObject.AddComponent<Button>();
        var label = Label("Label", rect, text, 48, Vector2.zero, Vector2.one);
        label.color = new Color(0.1f, 0.1f, 0.1f);
        return button;
    }
}
