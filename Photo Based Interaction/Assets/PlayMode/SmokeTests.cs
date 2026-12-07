using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

public class SmokeTests
{
    [UnityTest]
    public IEnumerator PlayModeIsActive()
    {
        yield return null;

        Assert.IsTrue(Application.isPlaying);
    }
}