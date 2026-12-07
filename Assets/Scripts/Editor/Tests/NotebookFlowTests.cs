using NUnit.Framework;

public class NotebookFlowTests
{
    [Test]
    public void Open_FromHidden_ReachesOpenAfterOpenTime()
    {
        var f = new NotebookFlow();
        Assert.IsTrue(f.Open());
        f.Tick(0.49f);
        Assert.AreEqual(NotebookFlow.State.Opening, f.Current);
        f.Tick(0.02f);
        Assert.AreEqual(NotebookFlow.State.Open, f.Current);
    }

    [Test]
    public void OpenSound_CuesOnceWhenPassingSoundAt()
    {
        var f = new NotebookFlow();
        f.Open();
        Assert.AreEqual(NotebookFlow.Cue.None, f.Tick(0.1f));
        Assert.AreEqual(NotebookFlow.Cue.OpenSound, f.Tick(0.1f));
        Assert.AreEqual(NotebookFlow.Cue.None, f.Tick(0.1f));
    }

    [Test]
    public void Close_FromOpen_HidesAfterCloseTime()
    {
        var f = new NotebookFlow();
        f.Open();
        f.Tick(1f);
        Assert.IsTrue(f.Close());
        Assert.AreEqual(NotebookFlow.Cue.None, f.Tick(0.29f));
        Assert.AreEqual(NotebookFlow.Cue.Hidden, f.Tick(0.02f));
        Assert.AreEqual(NotebookFlow.State.Hidden, f.Current);
    }

    [Test]
    public void Close_MidOpening_ReversesFromCurrentPoint()
    {
        var f = new NotebookFlow();
        f.Open();
        f.Tick(0.2f);
        f.Close();
        Assert.AreEqual(0.2f, f.T, 1e-4f);
        Assert.AreEqual(NotebookFlow.Cue.None, f.Tick(0.11f));
        Assert.AreEqual(NotebookFlow.Cue.Hidden, f.Tick(0.02f));
    }

    [Test]
    public void Open_MidClosing_ResumesWithoutSecondOpenSound()
    {
        var f = new NotebookFlow();
        f.Open();
        f.Tick(1f);
        f.Close();
        f.Tick(0.06f);
        Assert.AreEqual(0.4f, f.T, 1e-3f);
        Assert.IsTrue(f.Open());
        Assert.AreEqual(NotebookFlow.Cue.None, f.Tick(0.2f));
        Assert.AreEqual(NotebookFlow.State.Open, f.Current);
    }

    [Test]
    public void Open_WhenOpeningOrOpen_IsNoOp()
    {
        var f = new NotebookFlow();
        f.Open();
        Assert.IsFalse(f.Open());
        f.Tick(1f);
        Assert.IsFalse(f.Open());
    }

    [Test]
    public void Close_WhenHiddenOrClosing_IsNoOp()
    {
        var f = new NotebookFlow();
        Assert.IsFalse(f.Close());
        f.Open();
        f.Tick(1f);
        f.Close();
        Assert.IsFalse(f.Close());
    }

    [Test]
    public void Curves_HitScheduleEndpoints()
    {
        Assert.AreEqual(0f, NotebookOpenMath.DimAlpha(0f), 1e-4f);
        Assert.AreEqual(1f, NotebookOpenMath.DimAlpha(0.2f), 1e-4f);
        Assert.AreEqual(120f, NotebookOpenMath.BookRise(0f), 1e-3f);
        Assert.AreEqual(0f, NotebookOpenMath.BookRise(0.2f), 1e-3f);
        Assert.AreEqual(0f, NotebookOpenMath.CoverAngle(0.15f), 1e-3f);
        Assert.AreEqual(90f, NotebookOpenMath.CoverAngle(0.3f), 1e-3f);
        Assert.AreEqual(180f, NotebookOpenMath.CoverAngle(0.45f), 1e-3f);
        Assert.AreEqual(0f, NotebookOpenMath.ContentAlpha(0.4f), 1e-4f);
        Assert.AreEqual(0.5f, NotebookOpenMath.ContentAlpha(0.45f), 1e-4f);
        Assert.AreEqual(1f, NotebookOpenMath.ContentAlpha(0.5f), 1e-4f);
        // sınırların dışında kenetli
        Assert.AreEqual(180f, NotebookOpenMath.CoverAngle(5f), 1e-3f);
        Assert.AreEqual(0f, NotebookOpenMath.DimAlpha(-1f), 1e-4f);
    }
}
