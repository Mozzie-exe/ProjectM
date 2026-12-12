using NUnit.Framework;
using UnityEngine;

// Fener izinin kuralları (TrailMath): ne zaman başlar, hangi lamba yanar
public class TrailMathTests
{
    static readonly Vector3[] L =
    {
        new Vector3(60, 0, 0), new Vector3(120, 0, 0), new Vector3(180, 0, 0), new Vector3(240, 0, 0), new Vector3(300, 0, 0)
    };

    [Test] public void Starts_NotWithoutKey() => Assert.IsFalse(TrailMath.Starts(false, false, false));
    [Test] public void Starts_NotInsideBarn() => Assert.IsFalse(TrailMath.Starts(true, true, false));
    [Test] public void Starts_NotWhenShedOpen() => Assert.IsFalse(TrailMath.Starts(true, false, true));
    [Test] public void Starts_WithKeyOutside() => Assert.IsTrue(TrailMath.Starts(true, false, false));

    [Test] public void Next_FarFromLamp_Stays() => Assert.AreEqual(0, TrailMath.Next(L, new Vector3(40, 0, 0), 0));
    [Test] public void Next_NearLamp_MovesOn() => Assert.AreEqual(1, TrailMath.Next(L, new Vector3(49, 0, 0), 0));
    [Test] public void Next_PassedAtDistance_MovesOn() => Assert.AreEqual(1, TrailMath.Next(L, new Vector3(70, 5, 40), 0));
    [Test] public void Next_SkipsPassedLamps() => Assert.AreEqual(3, TrailMath.Next(L, new Vector3(200, 0, 0), 0));
    [Test] public void Next_GoingBack_DoesNotRelight() => Assert.AreEqual(3, TrailMath.Next(L, new Vector3(0, 0, 0), 3));
    [Test] public void Next_LastLampStays() => Assert.AreEqual(4, TrailMath.Next(L, new Vector3(300, 0, 0), 4));

    [Test]
    public void Ember_CoolsToNothing()
    {
        Assert.AreEqual(1f, TrailMath.EmberGain(0f));
        Assert.Less(TrailMath.EmberGain(0.9f), 0.5f);
        Assert.Greater(TrailMath.EmberGain(0.9f), 0f);
        Assert.AreEqual(0f, TrailMath.EmberGain(TrailMath.EmberTime));
        Assert.AreEqual(0f, TrailMath.EmberGain(100f));
    }
}
