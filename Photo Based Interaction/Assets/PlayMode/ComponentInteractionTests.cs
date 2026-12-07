using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public class ComponentInteractionTests
{
    private GameObject trainingObject;
    private TrainingManager trainingManager;

    private MachineDefinition machine;
    private TrainingProcedure procedure;

    private MachineComponent psu;
    private MachineComponent powerButton;

    [SetUp]
    public void Setup()
    {
        trainingObject = new GameObject("TestTrainingEngine");
        trainingManager = trainingObject.AddComponent<TrainingManager>();

        psu = ScriptableObject.CreateInstance<MachineComponent>();
        psu.componentID = "psu";
        psu.displayName = "Power Supply";
        psu.interactionType = ComponentInteractionType.DirectAction;
        psu.directAction = "on";

        powerButton = ScriptableObject.CreateInstance<MachineComponent>();
        powerButton.componentID = "power-button";
        powerButton.displayName = "Power Button";
        powerButton.interactionType = ComponentInteractionType.DirectAction;
        powerButton.directAction = "press";

        procedure = ScriptableObject.CreateInstance<TrainingProcedure>();
        procedure.procedureID = "pc-startup";
        procedure.displayName = "PC Startup";

        procedure.steps = new List<TrainingStep>
        {
            new TrainingStep
            {
                stepID = "enable-psu",
                stepDescription = "Enable the power supply.",
                expectedComponent = psu,
                expectedAction = "on",
                setStates = new[] { "psu-enabled" }
            },
            new TrainingStep
            {
                stepID = "press-power",
                stepDescription = "Press the power button.",
                expectedComponent = powerButton,
                expectedAction = "press",
                requiredStates = new[] { "psu-enabled" },
                setStates = new[] { "pc-running" }
            }
        };

        machine = ScriptableObject.CreateInstance<MachineDefinition>();
        machine.machineID = "test-pc";
        machine.displayName = "Test PC";
        machine.procedures = new[] { procedure };

        Assert.IsTrue(trainingManager.BeginTraining(
            machine,
            procedure,
            TrainingMode.Assessment
        ));
    }

    [Test]
    public void CorrectInteraction_AdvancesTraining()
    {
        bool result = trainingManager.SubmitAction(psu, "on");

        Assert.IsTrue(result);
        Assert.IsTrue(trainingManager.HasState("psu-enabled"));
        Assert.IsTrue(trainingManager.IsStepCompleted("enable-psu"));

        Assert.AreEqual(
            "press-power",
            trainingManager.CurrentStep.stepID
        );
    }

    [Test]
    public void IncorrectInteraction_DoesNotAdvanceTraining()
    {
        bool result = trainingManager.SubmitAction(psu, "off");

        Assert.IsFalse(result);
        Assert.IsFalse(trainingManager.HasState("psu-enabled"));
        Assert.IsFalse(trainingManager.IsStepCompleted("enable-psu"));

        Assert.AreEqual(
            "enable-psu",
            trainingManager.CurrentStep.stepID
        );

        Assert.AreEqual(
            1,
            trainingManager.Session.steps[0].errors
        );
    }

    [Test]
    public void OutOfSequenceInteraction_IsRejected()
    {
        TrainingFeedback feedback = default;

        trainingManager.FeedbackReceived +=
            (type, message) => feedback = type;

        bool result = trainingManager.SubmitAction(
            powerButton,
            "press"
        );

        Assert.IsFalse(result);
        Assert.IsFalse(trainingManager.HasState("pc-running"));

        Assert.AreEqual(
            TrainingFeedback.OutOfSequence,
            feedback
        );

        Assert.AreEqual(
            "enable-psu",
            trainingManager.CurrentStep.stepID
        );
    }

    [TearDown]
    public void Cleanup()
    {
        Object.DestroyImmediate(trainingObject);
        Object.DestroyImmediate(machine);
        Object.DestroyImmediate(procedure);
        Object.DestroyImmediate(psu);
        Object.DestroyImmediate(powerButton);
    }
}