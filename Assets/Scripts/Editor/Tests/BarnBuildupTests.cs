using System.Collections.Generic;
using NUnit.Framework;

public class BarnBuildupTests
{
    const float Dt = 0.25f;

    // n kare çalıştırır, her karenin olayını ve zamanını döner
    static List<(float t, BarnBuildup.Event e)> Run(BarnBuildup b, int n, float moved, bool door = true,
                                                    bool inBarn = true, bool inView = true)
    {
        var list = new List<(float, BarnBuildup.Event)>();
        for (int i = 1; i <= n; i++) list.Add((i * Dt, b.Tick(Dt, door, inBarn, inView, moved)));
        return list;
    }

    static List<float> Times(List<(float t, BarnBuildup.Event e)> l, BarnBuildup.Event e)
    {
        var r = new List<float>();
        foreach (var x in l) if (x.e == e) r.Add(x.t);
        return r;
    }

    [Test]
    public void NoDoor_NothingHappens()
    {
        var b = new BarnBuildup();
        var l = Run(b, 100, 0.5f, door: false);
        Assert.AreEqual(0, Times(l, BarnBuildup.Event.Steps).Count);
        Assert.AreEqual(0, Times(l, BarnBuildup.Event.Fire).Count);
        Assert.AreEqual(0, b.Clusters);
    }

    [Test]
    public void Walking_PlaysStepsWithCooldown()
    {
        var steps = Times(Run(new BarnBuildup(), 8, 0.5f), BarnBuildup.Event.Steps);
        Assert.AreEqual(new List<float> { 0.75f, 2.0f }, steps);
    }

    [Test]
    public void StandingStill_StepEvery4s()
    {
        var steps = Times(Run(new BarnBuildup(), 16, 0f), BarnBuildup.Event.Steps);
        Assert.AreEqual(new List<float> { 4.0f }, steps);
    }

    [Test]
    public void FiresOnlyAfterMinBuildupAndSilence()
    {
        var fire = Times(Run(new BarnBuildup(), 60, 0.5f), BarnBuildup.Event.Fire);
        Assert.AreEqual(1, fire.Count);
        Assert.GreaterOrEqual(fire[0], 10f);
        Assert.Less(fire[0], 10.3f);
    }

    [Test]
    public void Silence_NoStepsAfterBuildup()
    {
        var steps = Times(Run(new BarnBuildup(), 60, 0.5f), BarnBuildup.Event.Steps);
        Assert.Greater(steps.Count, 1);
        foreach (var t in steps) Assert.Less(t, BarnBuildup.MinBuildup + 1e-3f);
    }

    [Test]
    public void DeepInBarn_BuildupStillCounts()
    {
        // Oyuncu ahırın dibinde (ön bölümde değil): adımlar çalar, sayaç sıfırlanmaz
        var b = new BarnBuildup();
        var steps = Times(Run(b, 40, 0.5f, inView: false), BarnBuildup.Event.Steps);
        Assert.Greater(steps.Count, 1);
        Assert.GreaterOrEqual(b.Clusters, BarnBuildup.MinClusters);
    }

    [Test]
    public void SilenceHoldsUntilPlayerInView()
    {
        var b = new BarnBuildup();
        var away = Run(b, 120, 0.5f, inView: false);              // 30 sn ahırın dibinde
        Assert.AreEqual(0, Times(away, BarnBuildup.Event.Fire).Count);
        foreach (var t in Times(away, BarnBuildup.Event.Steps)) Assert.Less(t, BarnBuildup.MinBuildup + 1e-3f);
        Assert.AreEqual(BarnBuildup.Event.Fire, b.Tick(Dt, true, true, true, 0.5f));   // ön bölüme dönünce hemen
    }

    // Uğultu ve kalp atışı bekleyişin süresine ve sessizliğine bakar
    [Test]
    public void Exposes_ElapsedAndSilent()
    {
        var b = new BarnBuildup();
        Run(b, 4, 0.5f);
        Assert.AreEqual(1f, b.Elapsed, 1e-4f);
        Assert.IsFalse(b.IsSilent);
        Run(b, 30, 0.5f, inView: false);
        Assert.IsTrue(b.IsSilent);
        b.Tick(Dt, true, false, false, 0f);   // ahırdan çıktı
        Assert.AreEqual(0f, b.Elapsed, 1e-4f);
        Assert.IsFalse(b.IsSilent);
    }

    [Test]
    public void LeavingBarn_Resets()
    {
        var b = new BarnBuildup();
        Run(b, 3, 0.5f);
        Assert.AreEqual(1, b.Clusters);
        Assert.AreEqual(BarnBuildup.Event.None, b.Tick(Dt, true, false, false, 0.5f));
        Assert.AreEqual(0, b.Clusters);
        var steps = Times(Run(b, 3, 0.5f), BarnBuildup.Event.Steps);
        Assert.AreEqual(new List<float> { 0.75f }, steps);   // baştan
    }

    [Test]
    public void FiresOnce()
    {
        var b = new BarnBuildup();
        Run(b, 60, 0.5f);
        Assert.IsTrue(b.Fired);
        var later = Run(b, 40, 0.5f);
        Assert.AreEqual(0, Times(later, BarnBuildup.Event.Fire).Count);
        Assert.AreEqual(0, Times(later, BarnBuildup.Event.Steps).Count);
    }
}
