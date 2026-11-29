using NUnit.Framework;
using UnityEngine;

public class PaperFoldMathTests
{
    [Test]
    public void OpenDuration_ByFolds()
    {
        Assert.AreEqual(0.35f, PaperFoldMath.OpenDuration(0), 1e-4f);
        Assert.AreEqual(0.85f, PaperFoldMath.OpenDuration(2), 1e-4f);
    }

    [Test]
    public void Hinges_OpenInOrder()
    {
        Assert.AreEqual(180f, PaperFoldMath.HingeAngle(0.2f, 0, 2), 1e-3f);
        Assert.AreEqual(0f, PaperFoldMath.HingeAngle(0.45f, 0, 2), 1e-3f);
        Assert.AreEqual(180f, PaperFoldMath.HingeAngle(0.45f, 1, 2), 1e-3f);
        Assert.AreEqual(0f, PaperFoldMath.HingeAngle(0.70f, 1, 2), 1e-3f);
        float mid = PaperFoldMath.HingeAngle(0.325f, 0, 2);
        Assert.Greater(mid, 0f);
        Assert.Less(mid, 180f);
    }

    [Test]
    public void Flip_GoesAndReturns()
    {
        Assert.AreEqual(0f, PaperFoldMath.FlipAngle(0f, true), 1e-3f);
        Assert.AreEqual(180f, PaperFoldMath.FlipAngle(0.45f, true), 1e-3f);
        Assert.AreEqual(180f, PaperFoldMath.FlipAngle(0f, false), 1e-3f);
        Assert.AreEqual(0f, PaperFoldMath.FlipAngle(0.45f, false), 1e-3f);
    }

    [Test]
    public void FlipBend_ZeroAtEnds_ZeroWhenStiff()
    {
        Assert.AreEqual(0f, PaperFoldMath.FlipBend(0f, false), 1e-4f);
        Assert.AreEqual(0f, PaperFoldMath.FlipBend(0.45f, false), 1e-4f);
        Assert.AreEqual(PaperFoldMath.FlipBendMax, PaperFoldMath.FlipBend(0.225f, false), 1e-4f);
        Assert.AreEqual(0f, PaperFoldMath.FlipBend(0.225f, true), 1e-4f);
    }

    [Test]
    public void Deform_FlatWhenOpen()
    {
        var p = PaperFoldMath.Deform(new Vector2(1f, 1f), new float[] { 0f, 0f }, 2f, 3f, 0f);
        Assert.AreEqual(1f, p.x, 1e-4f);
        Assert.AreEqual(1.5f, p.y, 1e-4f);
        Assert.AreEqual(0f, p.z, 1e-4f);
    }

    [Test]
    public void Deform_OneFoldClosed_TopHalfLiesOnBottom()
    {
        // 1 kat: sabit şerit 0 (alt yarı). Kapalıyken üst kenar (v=1) alt kenarın (v=0) üstüne, kameraya doğru gelir.
        var top = PaperFoldMath.Deform(new Vector2(0.5f, 1f), new float[] { 180f }, 2f, 2f, 0f);
        Assert.AreEqual(-1f, top.y, 1e-3f);
        Assert.Less(top.z, 0f);
    }

    [Test]
    public void Deform_TwoFoldsClosed_StackStaysWithinMiddlePanel()
    {
        float h = 3f;
        var hs = new float[] { 180f, 180f };
        foreach (float v in new[] { 0f, 0.2f, 0.5f, 0.8f, 1f })
        {
            var p = PaperFoldMath.Deform(new Vector2(0.5f, v), hs, 2f, h, 0f);
            Assert.GreaterOrEqual(p.y, -0.5f - 1e-3f);
            Assert.LessOrEqual(p.y, 0.5f + 1e-3f);
        }
    }
}
