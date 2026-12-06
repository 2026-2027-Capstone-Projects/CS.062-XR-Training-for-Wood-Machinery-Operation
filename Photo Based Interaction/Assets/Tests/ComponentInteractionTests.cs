
using System.Reflection;
using NUnit.Framework;
using UnityEngine;

public class ComponentInteractionTests
{
    private GameObject testObject;

    private TrainingManager trainingManager;
    private InteractionModule interactionModule;

    private MachineDefinition machine;
    private MachineComponent powerButton;
    private MachineComponent verificationButton;
    private MachineComponent incorrectButton;
    private TrainingProcedure procedure;

    [SetUp]
    public void Setup()
    {
        testObject = new GameObject("Training Test");
        testObject.SetActive(false);

        trainingManager =
            testObject.AddComponent<TrainingManager>();

        interactionModule =
            testObject.AddComponent<InteractionModule>();

        SetPrivateField(
            interactionModule,
            "trainingManager",
            trainingManager
        );

        SetPrivateField(
            trainingManager,
            "startOnPlay",
            false
        );

        powerButton = CreateComponent("power-button");
        verificationButton = CreateComponent("verify-button");
        incorrectButton = CreateComponent("incorrect-button");

        procedure =
            ScriptableObject.CreateInstance<TrainingProcedure>();

        procedure.procedureID = "test-startup";
        procedure.displayName = "Test Startup Procedure";

        procedure.initialStates = new[]
        {
            "power-off"
        };

        procedure.steps.Add(new TrainingStep
        {
            stepID = "activate-power",
            stepDescription = "Press the power button.",
            expectedComponent = powerButton,
            expectedAction = "press",

            requiredStates = new[] { "power-off" },
            setStates = new[] { "power-on" },
            clearStates = new[] { "power-off" }
        });

        procedure.steps.Add(new TrainingStep
        {
            stepID = "verify-power",
            stepDescription = "Verify machine power.",
            expectedComponent = verificationButton,
            expectedAction = "press",

            requiredStates = new[] { "power-on" },
            setStates = new[] { "power-verified" },

            verificationStep = true
        });

        machine =
            ScriptableObject.CreateInstance<MachineDefinition>();

        machine.machineID = "test-machine";
        machine.displayName = "Test Machine";
        machine.procedures = new[] { procedure };

        testObject.SetActive(true);

        Assert.That(
            trainingManager.BeginTraining(
                machine,
                procedure,
                TrainingMode.Guided
            ),
            Is.True,
            "Failed to initialize the test procedure."
        );
    }

    [Test]
    public void CorrectInteraction_AdvancesTraining()
    {
        Assert.That(
            trainingManager.CurrentStep.stepID,
            Is.EqualTo("activate-power")
        );

        interactionModule.Interact(powerButton);

        Assert.That(
            trainingManager.IsStepCompleted("activate-power"),
            Is.True,
            "The correct interaction did not complete the step."
        );

        Assert.That(
            trainingManager.CurrentStep?.stepID,
            Is.EqualTo("verify-power"),
            "Training did not advance to the next step."
        );

        Assert.That(
            trainingManager.HasState("power-on"),
            Is.True,
            "The expected machine state was not set."
        );

        Assert.That(
            trainingManager.HasState("power-off"),
            Is.False,
            "The previous machine state was not cleared."
        );
    }

    [Test]
    public void IncorrectInteraction_DoesNotAdvanceTraining()
    {
        TrainingFeedback? feedback = null;

        trainingManager.FeedbackReceived +=
            (result, message) => feedback = result;

        interactionModule.Interact(incorrectButton);

        Assert.That(
            trainingManager.CurrentStep?.stepID,
            Is.EqualTo("activate-power")
        );

        Assert.That(
            trainingManager.IsStepCompleted("activate-power"),
            Is.False
        );

        Assert.That(
            trainingManager.Session.steps[0].errors,
            Is.EqualTo(1),
            "The incorrect interaction was not recorded."
        );

        Assert.That(
            feedback,
            Is.EqualTo(TrainingFeedback.IncorrectComponent)
        );

        Assert.That(
            trainingManager.HasState("power-off"),
            Is.True
        );

        Assert.That(
            trainingManager.HasState("power-on"),
            Is.False
        );
    }

    [Test]
    public void OutOfSequenceInteraction_IsRejected()
    {
        TrainingFeedback? feedback = null;

        trainingManager.FeedbackReceived +=
            (result, message) => feedback = result;

        interactionModule.Interact(verificationButton);

        Assert.That(
            trainingManager.CurrentStep?.stepID,
            Is.EqualTo("activate-power")
        );

        Assert.That(
            trainingManager.Session.steps[0].errors,
            Is.EqualTo(1)
        );

        Assert.That(
            feedback,
            Is.EqualTo(TrainingFeedback.OutOfSequence),
            "The interaction was not recognized as out of sequence."
        );
    }

    private MachineComponent CreateComponent(string id)
    {
        MachineComponent component =
            ScriptableObject.CreateInstance<MachineComponent>();

        component.componentID = id;
        component.displayName = id;

        component.interactionType =
            ComponentInteractionType.DirectAction;

        component.directAction = "press";

        return component;
    }

    private void SetPrivateField(
        object target,
        string fieldName,
        object value)
    {
        FieldInfo field = target.GetType().GetField(
            fieldName,
            BindingFlags.Instance | BindingFlags.NonPublic
        );

        Assert.That(
            field,
            Is.Not.Null,
            $"Could not find field: {fieldName}"
        );

        field.SetValue(target, value);
    }

    [TearDown]
    public void Cleanup()
    {
        Object.DestroyImmediate(testObject);
        Object.DestroyImmediate(machine);
        Object.DestroyImmediate(procedure);
        Object.DestroyImmediate(powerButton);
        Object.DestroyImmediate(verificationButton);
        Object.DestroyImmediate(incorrectButton);
    }
}
