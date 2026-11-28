using NUnit.Framework;

public class HudMessageTests
{
    [Test]
    public void Hold_WhileReadableOpen_MessageWaitsWithItsRemainingTime()
    {
        // İpucu ekranı açıkken "Not defterine eklendi" yazısı altyazıyla üst üste binmesin: süresi işlemesin
        float hideAt = 10f;
        for (int i = 0; i < 60; i++) hideAt = HudMessage.Hold(true, hideAt, 0.1f);
        Assert.AreEqual(16f, hideAt, 1e-4f);
    }

    [Test]
    public void Hold_WhenNothingBlocks_TimeRunsAsBefore()
    {
        Assert.AreEqual(10f, HudMessage.Hold(false, 10f, 0.1f), 1e-6f);
    }

    [Test]
    public void TargetAlpha_HiddenWhileBlocked_ShownAfter()
    {
        Assert.AreEqual(0f, HudMessage.TargetAlpha(true, 5f, 10f));
        Assert.AreEqual(1f, HudMessage.TargetAlpha(false, 5f, 10f));
        Assert.AreEqual(0f, HudMessage.TargetAlpha(false, 11f, 10f));
    }
}
