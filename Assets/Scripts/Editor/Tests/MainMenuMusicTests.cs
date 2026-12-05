using NUnit.Framework;

public class MainMenuMusicTests
{
    [Test]
    public void MusicGain_StartsSilent()
    {
        Assert.AreEqual(0f, MainMenu.MusicGain(0f, 3f, 0f), 1e-4f);
    }

    [Test]
    public void MusicGain_ReachesFullAfterFadeIn()
    {
        Assert.AreEqual(1f, MainMenu.MusicGain(3f, 3f, 0f), 1e-4f);
        Assert.AreEqual(1f, MainMenu.MusicGain(60f, 3f, 0f), 1e-4f);
    }

    [Test]
    public void MusicGain_RisesDuringFadeIn()
    {
        float a = MainMenu.MusicGain(1f, 3f, 0f);
        float b = MainMenu.MusicGain(2f, 3f, 0f);
        Assert.That(a, Is.GreaterThan(0f));
        Assert.That(b, Is.GreaterThan(a));
        Assert.That(b, Is.LessThan(1f));
    }

    [Test]
    public void MusicGain_FadesOutWhenLeaving()
    {
        Assert.AreEqual(0.5f, MainMenu.MusicGain(60f, 3f, 0.5f), 1e-4f);
        Assert.AreEqual(0f, MainMenu.MusicGain(60f, 3f, 1f), 1e-4f);
    }

    [Test]
    public void MusicRestartDue_WaitsThroughSilence()
    {
        Assert.IsFalse(MainMenu.MusicRestartDue(0f, 8f));
        Assert.IsFalse(MainMenu.MusicRestartDue(7.9f, 8f));
    }

    [Test]
    public void MusicRestartDue_RestartsAfterSilence()
    {
        Assert.IsTrue(MainMenu.MusicRestartDue(8f, 8f));
        Assert.IsTrue(MainMenu.MusicRestartDue(30f, 8f));
    }

    [Test]
    public void MusicRestartDue_ZeroGapRestartsAtOnce()
    {
        Assert.IsTrue(MainMenu.MusicRestartDue(0f, 0f));
    }

    [Test]
    public void IdleStaticLevel_FullWhileMenuOpens()
    {
        Assert.AreEqual(1f, MainMenu.IdleStaticLevel(0f, 1.6f), 1e-4f);
        Assert.AreEqual(1f, MainMenu.IdleStaticLevel(1.5f, 1.6f), 1e-4f);
    }

    [Test]
    public void IdleStaticLevel_SilentAfterHold()
    {
        Assert.AreEqual(0f, MainMenu.IdleStaticLevel(1.6f, 1.6f), 1e-4f);
        Assert.AreEqual(0f, MainMenu.IdleStaticLevel(60f, 1.6f), 1e-4f);
    }

    [Test]
    public void MusicGain_ZeroFadeInIsFullImmediately()
    {
        Assert.AreEqual(1f, MainMenu.MusicGain(0f, 0f, 0f), 1e-4f);
    }
}
