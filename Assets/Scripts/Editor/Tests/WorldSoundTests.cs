using NUnit.Framework;
using UnityEngine;

public class WorldSoundTests
{
    GameObject go;
    AudioSource src;
    WorldSound sound;

    [SetUp]
    public void Create()
    {
        go = new GameObject("WorldSoundTest");
        src = go.AddComponent<AudioSource>();
        src.rolloffMode = AudioRolloffMode.Logarithmic;
        src.minDistance = 5f;
        src.maxDistance = 60f;
        src.volume = 0.8f;
        sound = go.AddComponent<WorldSound>();
        sound.Setup();
    }

    [TearDown]
    public void Clean() => Object.DestroyImmediate(go);

    [Test]
    public void Setup_SilentAtMaxDistance()
    {
        Assert.AreEqual(AudioRolloffMode.Custom, src.rolloffMode);
        Assert.AreEqual(60f, src.maxDistance, 1e-4f);
        Assert.AreEqual(0f, src.GetCustomCurve(AudioSourceCurveType.CustomRolloff).Evaluate(1f), 1e-3f);
    }

    [Test]
    public void Apply_BehindWall_QuieterAndMuffled()
    {
        sound.Apply(1f);
        Assert.AreEqual(0.8f * 0.45f, src.volume, 1e-4f);
        Assert.AreEqual(1100f, go.GetComponent<AudioLowPassFilter>().cutoffFrequency, 1f);
    }

    [Test]
    public void Apply_BackInTheOpen_RestoresOriginalLevel()
    {
        sound.Apply(1f);
        sound.Apply(0f);
        Assert.AreEqual(0.8f, src.volume, 1e-4f);
        Assert.AreEqual(22000f, go.GetComponent<AudioLowPassFilter>().cutoffFrequency, 1f);
    }

    [Test]
    public void Occluded_GainAndCutoffFallWithOcclusion()
    {
        Assert.AreEqual(1f, GameAudio.OccludedGain(0f), 1e-4f);
        Assert.Less(GameAudio.OccludedGain(0.7f), GameAudio.OccludedGain(0.3f));
        Assert.Less(GameAudio.OccludedCutoff(0.7f), GameAudio.OccludedCutoff(0.3f));
    }
}
