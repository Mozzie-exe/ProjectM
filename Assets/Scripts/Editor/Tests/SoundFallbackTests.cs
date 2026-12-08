using NUnit.Framework;

// Sahnede ses atanmamış etkileşimler sessiz kalmasın: Resources'taki seslere düşer
public class SoundFallbackTests
{
    [Test]
    public void DigSpot_DefaultDigClips_NotEmpty()
    {
        var clips = DigSpot.DefaultDigClips();
        Assert.IsNotNull(clips);
        Assert.Greater(clips.Length, 0);
    }

    [Test]
    public void LadderStairs_DefaultCreaks_NotEmpty()
    {
        var clips = LadderStairs.DefaultCreaks();
        Assert.IsNotNull(clips);
        Assert.Greater(clips.Length, 0);
    }
}
