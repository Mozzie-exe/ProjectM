using NUnit.Framework;
using UnityEngine;

// Korkuluk izliyor (12 Aralık, docs/superpowers/specs/2026-12-12-korkuluk-izliyor-design.md): kurallar.
public class WatchMathTests
{
    const float Half = 45f, Arms = WatchMath.ArmHalfWidth;

    [Test]
    public void Unseen_InViewIsFalse()
    {
        Assert.IsFalse(WatchMath.Unseen(0f, Half, 20f, Arms));
        Assert.IsFalse(WatchMath.Unseen(50f, Half, 20f, Arms), "kenarda pay olmalı");
        Assert.IsTrue(WatchMath.Unseen(70f, Half, 20f, Arms));
    }

    [Test]
    public void Unseen_CloseNeedsWiderMargin()
    {
        Assert.IsFalse(WatchMath.Unseen(70f, Half, 3f, Arms), "yakında kolların ucu hâlâ görünür");
        Assert.IsTrue(WatchMath.Unseen(90f, Half, 3f, Arms));
    }

    [Test]
    public void ShouldTurn_NeverWhileSeenOrTooClose()
    {
        Assert.IsFalse(WatchMath.ShouldTurn(false, 10f, true, true, false));
        Assert.IsFalse(WatchMath.ShouldTurn(true, 2f, true, true, false));
    }

    [Test]
    public void ShouldTurn_BeforePhotoOnceAndOnlyNoticed()
    {
        Assert.IsFalse(WatchMath.ShouldTurn(true, 10f, false, false, false));
        Assert.IsTrue(WatchMath.ShouldTurn(true, 10f, false, true, false));
        Assert.IsFalse(WatchMath.ShouldTurn(true, 10f, false, true, true));
    }

    [Test]
    public void ShouldTurn_PhotoSkipsFirstStage()
    {
        Assert.IsTrue(WatchMath.ShouldTurn(true, 10f, true, false, false));
        Assert.IsTrue(WatchMath.ShouldTurn(true, 10f, true, false, true));
    }

    [Test]
    public void FacingYaw_PointsFrontAtPlayer()
    {
        var from = new Vector3(5f, 1f, -3f);
        foreach (var d in new[] { Vector3.forward, Vector3.back, Vector3.left, new Vector3(1f, 0f, 1f) })
        {
            float yaw = WatchMath.FacingYaw(from, from + d * 7f + Vector3.up * 2f);
            Assert.Less(Vector3.Angle(Quaternion.Euler(270f, yaw, 0f) * Vector3.down, d), 1f, d.ToString());
        }
    }

    [Test]
    public void LampTrigger_NeedsLook()
    {
        Assert.IsTrue(WatchMath.LampTrigger(30f, true));
        Assert.IsFalse(WatchMath.LampTrigger(30f, false));
        Assert.IsFalse(WatchMath.LampTrigger(40f, true));
    }

    [Test]
    public void LampTrigger_FallbackWhenNotLooking()
    {
        Assert.IsTrue(WatchMath.LampTrigger(14f, false));
    }

    [Test]
    public void LampGain_FlickersTwiceThenStaysOff()
    {
        Assert.AreEqual(1f, WatchMath.LampGain(0f), 1e-4f);
        int dips = 0;
        bool low = false;
        for (float t = 0f; t < WatchMath.LampOutAt - 0.05f; t += 0.005f)
        {
            float g = WatchMath.LampGain(t);
            if (!low && g < 0.4f) { low = true; dips++; }
            else if (low && g > 0.6f) low = false;
        }
        Assert.AreEqual(2, dips);
        Assert.IsFalse(low, "ikinci titremeden sonra yeniden parlamalı");
        Assert.AreEqual(0f, WatchMath.LampGain(WatchMath.LampOutAt));
        Assert.AreEqual(0f, WatchMath.LampGain(100f));
    }

    const float Dt = 0.05f;
    static bool Run(RustleGate g, float seconds, bool allowed, bool moving)
    {
        bool on = false;
        for (int i = 0, n = Mathf.RoundToInt(seconds / Dt); i < n; i++) on = g.Tick(Dt, allowed, moving);
        return on;
    }

    [Test]
    public void Rustle_StartsAfterWalking()
    {
        var g = new RustleGate();
        Assert.IsFalse(Run(g, 5f, true, false), "dururken başlamaz");
        Assert.IsFalse(Run(g, RustleGate.WalkBefore - 0.3f, true, true));
        Assert.IsTrue(Run(g, 0.6f, true, true));
    }

    [Test]
    public void Rustle_StopsAfterPlayerStops()
    {
        var g = new RustleGate();
        Run(g, RustleGate.WalkBefore + 1f, true, true);
        Assert.IsTrue(Run(g, 0.5f, true, false), "oyuncudan biraz sonra durmalı");
        Assert.IsFalse(Run(g, 0.2f, true, false));
    }

    [Test]
    public void Rustle_GapAndMax()
    {
        var g = new RustleGate();
        bool was = false;
        float silent = 0f;
        for (float t = 0f; t < 300f; t += Dt)
        {
            bool on = g.Tick(Dt, true, true);
            if (on && !was && g.Bouts > 1) Assert.GreaterOrEqual(silent, RustleGate.MinGap - 0.1f);
            silent = on ? 0f : silent + Dt;
            was = on;
        }
        Assert.AreEqual(RustleGate.MaxBouts, g.Bouts);
        Assert.IsFalse(was);
    }

    [Test]
    public void Rustle_StopsWhenConditionsEnd()
    {
        var g = new RustleGate();
        Assert.IsTrue(Run(g, RustleGate.WalkBefore + 1f, true, true));
        Assert.IsFalse(g.Tick(Dt, false, true));
    }

    [Test]
    public void Rustle_BoutEndsAfter8s()
    {
        var g = new RustleGate();
        Assert.IsTrue(Run(g, RustleGate.WalkBefore + 7.5f, true, true));
        Assert.IsFalse(Run(g, 1f, true, true));
    }
}
