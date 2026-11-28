using NUnit.Framework;
using UnityEngine;

public class ClueVoiceTests
{
    AudioClip a, b;

    [SetUp]
    public void Make()
    {
        a = AudioClip.Create("LineA", 4410, 1, 44100, false);
        b = AudioClip.Create("LineB", 4410, 1, 44100, false);
    }

    [TearDown]
    public void Clean()
    {
        ClueVoice.Stop();
        Object.DestroyImmediate(a);
        Object.DestroyImmediate(b);
    }

    [Test]
    public void Play_SecondClue_StopsFirstLine_NoOverlap()
    {
        var first = ClueVoice.Play(a);
        var second = ClueVoice.Play(b);
        Assert.IsTrue(first == null, "önceki replik hâlâ duruyor");
        Assert.AreSame(b, second.clip);
        Assert.AreEqual(0f, second.spatialBlend, "iç ses 2D olmalı");
    }

    [Test]
    public void Play_ClueWithoutVoice_DoesNotCutCurrentLine()
    {
        var first = ClueVoice.Play(a);
        Assert.IsNull(ClueVoice.Play(null));
        Assert.IsTrue(first != null);
        Assert.AreSame(first, ClueVoice.Current);
    }
}
