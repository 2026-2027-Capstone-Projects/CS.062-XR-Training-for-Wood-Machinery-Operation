#if UNITY_EDITOR
using System.Collections;
using NUnit.Framework;
using TMPro;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;

// Issue #33: PlayMode test for the UI Engine flow, using the dummy procedure
// and MockInteractionEngine in the UIEngineTest scene.
public class UIEngineFlowTests
{
    const string ScenePath = "Assets/Scenes/UIEngineTest/UIEngineTest.unity";
    Scene scene;
    Transform canvas;

    [UnitySetUp]
    public IEnumerator LoadScene()
    {
        var op = EditorSceneManager.LoadSceneAsyncInPlayMode(ScenePath, new LoadSceneParameters(LoadSceneMode.Additive));
        while (!op.isDone) yield return null;
        scene = SceneManager.GetSceneByPath(ScenePath);
        yield return null; // let Awake run

        foreach (var root in scene.GetRootGameObjects())
            if (root.name == "UICanvas") canvas = root.transform;
        Assert.IsNotNull(canvas, "UICanvas not found in UIEngineTest scene");
    }

    [UnityTearDown]
    public IEnumerator UnloadScene()
    {
        if (scene.isLoaded) yield return SceneManager.UnloadSceneAsync(scene);
    }

    GameObject Get(string path)
    {
        Transform t = canvas.Find(path);
        Assert.IsNotNull(t, $"Missing UI object: {path}");
        return t.gameObject;
    }

    string TextOf(string path) => Get(path).GetComponent<TMP_Text>().text;

    void Click(string path) => Get(path).GetComponent<Button>().onClick.Invoke();

    [UnityTest]
    public IEnumerator MainMenu_SelectProcedure_RunSteps_AndExit()
    {
        // Starts on the main menu
        Assert.IsTrue(Get("MainMenuPanel").activeSelf, "Main menu should be visible at start");
        Assert.IsFalse(Get("TrainingPanel").activeSelf, "Training screen should be hidden at start");
        Assert.IsFalse(Get("PressPanel").activeSelf, "Machine panel should be hidden at start");

        // Select and start the dummy procedure
        Transform list = Get("MainMenuPanel/ProcedureList").transform;
        Assert.AreEqual(1, list.childCount, "Expected one procedure button");
        list.GetChild(0).GetComponent<Button>().onClick.Invoke();
        yield return null;

        Assert.IsFalse(Get("MainMenuPanel").activeSelf);
        Assert.IsTrue(Get("TrainingPanel").activeSelf);
        Assert.IsTrue(Get("PressPanel").activeSelf, "Interaction Engine should open the machine panel");
        StringAssert.Contains("Step 1/3", TextOf("TrainingPanel/InstructionText"));

        // Machine control is forwarded to the Interaction Engine, which advances the step
        Click("PressPanel/StartButton");
        yield return null;
        StringAssert.Contains("start", TextOf("TrainingPanel/FeedbackText"));
        StringAssert.Contains("Step 2/3", TextOf("TrainingPanel/InstructionText"));

        // Exit returns to the main menu and closes machine panels
        Click("TrainingPanel/ExitButton");
        yield return null;
        Assert.IsTrue(Get("MainMenuPanel").activeSelf);
        Assert.IsFalse(Get("TrainingPanel").activeSelf);
        Assert.IsFalse(Get("PressPanel").activeSelf);
    }
}
#endif
