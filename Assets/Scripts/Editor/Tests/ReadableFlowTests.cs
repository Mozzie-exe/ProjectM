using NUnit.Framework;

public class ReadableFlowTests
{
    [Test]
    public void Open_ThenIdleAfterDuration()
    {
        var f = new ReadableFlow();
        f.Open(2);
        f.Tick(0.84f);
        Assert.AreEqual(ReadableFlow.State.Opening, f.Current);
        Assert.IsFalse(f.CaptionVisible);
        f.Tick(0.02f);
        Assert.AreEqual(ReadableFlow.State.Idle, f.Current);
        Assert.IsTrue(f.CaptionVisible);
    }

    [Test]
    public void CloseDuringOpening_StartsClosingOnce()
    {
        var f = new ReadableFlow();
        f.Open(1);
        f.Tick(0.1f);
        Assert.IsTrue(f.PressClose());
        Assert.AreEqual(ReadableFlow.State.Closing, f.Current);
        Assert.IsFalse(f.PressClose());
        f.Tick(0.26f);
        Assert.AreEqual(ReadableFlow.State.Hidden, f.Current);
    }

    [Test]
    public void Flip_OnlyFromIdle_TogglesBack()
    {
        var f = new ReadableFlow();
        f.Open(0);
        Assert.IsFalse(f.PressFlip());
        f.Tick(0.4f);
        Assert.IsTrue(f.PressFlip());
        Assert.IsFalse(f.PressFlip());
        f.Tick(0.46f);
        Assert.AreEqual(ReadableFlow.State.Idle, f.Current);
        Assert.IsTrue(f.ShowingBack);
    }

    [Test]
    public void CloseDuringFlip_Closes()
    {
        var f = new ReadableFlow();
        f.Open(0);
        f.Tick(0.4f);
        f.PressFlip();
        f.Tick(0.1f);
        Assert.IsTrue(f.PressClose());
        Assert.AreEqual(ReadableFlow.State.Closing, f.Current);
    }

    [Test]
    public void ReopenWhileOpen_RestartsOpening()
    {
        var f = new ReadableFlow();
        f.Open(1);
        f.Tick(1f);
        f.PressFlip();
        f.Tick(1f);
        f.Open(2);
        Assert.AreEqual(ReadableFlow.State.Opening, f.Current);
        Assert.AreEqual(0f, f.Clock, 1e-5f);
        Assert.IsFalse(f.ShowingBack);
    }

    [Test]
    public void HiddenIgnoresInput()
    {
        var f = new ReadableFlow();
        Assert.AreEqual(ReadableFlow.State.Hidden, f.Current);
        Assert.IsFalse(f.PressClose());
        Assert.IsFalse(f.PressFlip());
    }
}
