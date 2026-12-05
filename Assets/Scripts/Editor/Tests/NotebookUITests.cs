using NUnit.Framework;

public class NotebookUITests
{
    [Test]
    public void CanToggle_ClosedAndLockedByOther_ReturnsFalse()
    {
        // Oyun sonu sinematiği / kapı bakışı kilitliyken not defteri açılmasın
        Assert.IsFalse(NotebookUI.CanToggle(false, true));
    }

    [Test]
    public void CanToggle_ClosedAndUnlocked_ReturnsTrue()
    {
        Assert.IsTrue(NotebookUI.CanToggle(false, false));
    }

    [Test]
    public void CanToggle_OpenWhileLocked_ReturnsTrue()
    {
        // Açıkken kilit not defterinin kendisi; kapatılabilmeli
        Assert.IsTrue(NotebookUI.CanToggle(true, true));
    }

    [Test]
    public void Step_MovesSelectionAndStopsAtEnds()
    {
        Assert.AreEqual(3, NotebookUI.Step(2, 5, 1));
        Assert.AreEqual(1, NotebookUI.Step(2, 5, -1));
        Assert.AreEqual(0, NotebookUI.Step(0, 5, -1));
        Assert.AreEqual(4, NotebookUI.Step(4, 5, 1));
        Assert.AreEqual(0, NotebookUI.Step(0, 0, 1));   // boş defter
    }

    [Test]
    public void TotalClues_NeverBelowFound()
    {
        Assert.AreEqual(7, NotebookUI.TotalClues(7, 3));
        Assert.AreEqual(6, NotebookUI.TotalClues(5, 6));   // sahne dışından gelen ipucu da sayılır
    }
}
