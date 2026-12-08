using NUnit.Framework;

// Derlemede performans ölçümü (PerfBench) için kare süresi özetleri
public class PerfStatsTests
{
    [Test]
    public void Summarize_AverageFpsFromMeanFrameTime()
    {
        var s = PerfStats.Summarize(new[] { 10f, 10f, 20f, 20f });
        Assert.AreEqual(15f, s.avgMs, 1e-4f);
        Assert.AreEqual(1000f / 15f, s.avgFps, 1e-3f);
        Assert.AreEqual(20f, s.maxMs, 1e-4f);
    }

    [Test]
    public void Summarize_OnePercentLow_IsMeanOfSlowestOnePercent()
    {
        // 200 kare: 198 tanesi 10 ms, en yavaş 2 tanesi (%1) 30 ve 50 ms
        var ms = new float[200];
        for (int i = 0; i < ms.Length; i++) ms[i] = 10f;
        ms[17] = 30f; ms[150] = 50f;
        var s = PerfStats.Summarize(ms);
        Assert.AreEqual(1000f / 40f, s.low1Fps, 1e-3f);
    }

    [Test]
    public void Summarize_FewFrames_UsesAtLeastTheSlowestFrame()
    {
        var s = PerfStats.Summarize(new[] { 10f, 40f, 10f });
        Assert.AreEqual(1000f / 40f, s.low1Fps, 1e-3f);
    }

    [Test]
    public void Summarize_SpikesCountFramesOver50ms()
    {
        var s = PerfStats.Summarize(new[] { 10f, 51f, 49f, 80f });
        Assert.AreEqual(2, s.spikes);
    }

    [Test]
    public void Summarize_Empty_IsZero()
    {
        var s = PerfStats.Summarize(new float[0]);
        Assert.AreEqual(0f, s.avgFps);
        Assert.AreEqual(0, s.frames);
    }
}
