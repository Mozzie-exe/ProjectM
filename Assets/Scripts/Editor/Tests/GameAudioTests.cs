using NUnit.Framework;
using UnityEngine;

public class GameAudioTests
{
    [Test]
    public void LinearToDb_FullLevel_IsZeroDb()
    {
        Assert.AreEqual(0f, GameAudioSettings.LinearToDb(1f), 0.0001f);
    }

    [Test]
    public void LinearToDb_Zero_IsMinus80NotInfinity()
    {
        Assert.AreEqual(-80f, GameAudioSettings.LinearToDb(0f));
    }

    [Test]
    public void LinearToDb_Half_IsAboutMinus6Db()
    {
        Assert.AreEqual(-6.02f, GameAudioSettings.LinearToDb(0.5f), 0.01f);
    }

    [Test]
    public void SetVolume_AboveOne_IsClampedToOne()
    {
        var s = ScriptableObject.CreateInstance<GameAudioSettings>();
        s.SetVolume(AudioChannel.SFX, 2f);
        Assert.AreEqual(1f, s.GetVolume(AudioChannel.SFX));
        Object.DestroyImmediate(s);
    }

    [Test]
    public void BuiltMixer_EveryChannelHasGroupAndExposedParam()
    {
        var s = GameAudio.Settings;
        Assert.IsNotNull(s, "Resources/GameAudioSettings.asset yok");
        Assert.IsNotNull(s.mixer);
        foreach (AudioChannel ch in System.Enum.GetValues(typeof(AudioChannel)))
        {
            Assert.IsNotNull(s.GetGroup(ch), ch + " grubu yok");
            Assert.IsTrue(s.mixer.GetFloat(ch + "Vol", out _), ch + "Vol expose edilmemiş");
        }
        Assert.AreEqual(6, s.mixer.FindMatchingGroups("").Length);
        Assert.AreEqual(1, s.mixer.FindMatchingGroups("Master/SFX/Cinematic").Length, "Cinematic, SFX'in altında değil");
    }

    [Test]
    public void SetVolume_WithoutMixer_DoesNotThrow()
    {
        var s = ScriptableObject.CreateInstance<GameAudioSettings>();
        Assert.DoesNotThrow(() => s.SetVolume(AudioChannel.Music, 0.3f));
        Assert.AreEqual(0.3f, s.GetVolume(AudioChannel.Music), 0.0001f);
        Object.DestroyImmediate(s);
    }

    [Test]
    public void EffectiveDb_MultipliesLevelAndGain()
    {
        Assert.AreEqual(GameAudioSettings.LinearToDb(0.15f), GameAudioSettings.EffectiveDb(0.3f, 0.5f, false), 0.0001f);
    }

    [Test]
    public void Muted_WinsOverUserGain()
    {
        Assert.AreEqual(-80f, GameAudioSettings.EffectiveDb(1f, 1f, true));
        var s = ScriptableObject.CreateInstance<GameAudioSettings>();
        s.SetMuted(AudioChannel.SFX, true);
        Assert.DoesNotThrow(() => s.SetUserGain(AudioChannel.SFX, 1f));
        Assert.IsTrue(s.IsMuted(AudioChannel.SFX));
        s.SetMuted(AudioChannel.SFX, false);
        Assert.IsFalse(s.IsMuted(AudioChannel.SFX));
        Object.DestroyImmediate(s);
    }

    // Kalın perdeyle (0.8) çalan tek seferlik ses daha uzun sürer; kaynak erken silinip kuyruğu kesilmemeli
    [Test]
    public void OneShotLifetime_StretchesWithLowerPitch()
    {
        Assert.AreEqual(2.1f, GameAudio.OneShotLifetime(2f, 1f), 0.001f);
        Assert.AreEqual(2.6f, GameAudio.OneShotLifetime(2f, 0.8f), 0.001f);
        Assert.AreEqual(1.1f, GameAudio.OneShotLifetime(2f, 2f), 0.001f);
    }

    // Oyun sonu sinematiği Music/Ambience/UI/Cinematic'i susturur; ana menüye dönünce hepsi açılmalı (menü tık sesi),
    // oyuncunun Ayarlar'daki ses seviyesi korunmalı
    [Test]
    public void UnmuteAll_ClearsEndingMutesKeepsUserGain()
    {
        var s = ScriptableObject.CreateInstance<GameAudioSettings>();
        s.SetUserGain(AudioChannel.Music, 0.4f);
        foreach (var ch in EndCinematicMath.HushChannels) s.SetMuted(ch, true);
        s.SetMuted(AudioChannel.Cinematic, true);
        s.UnmuteAll();
        foreach (AudioChannel ch in System.Enum.GetValues(typeof(AudioChannel))) Assert.IsFalse(s.IsMuted(ch), ch.ToString());
        Assert.AreEqual(0.4f, s.GetUserGain(AudioChannel.Music), 0.0001f);
        Object.DestroyImmediate(s);
    }

    [Test]
    public void UserGain_DoesNotChangeAssetLevel()
    {
        var s = ScriptableObject.CreateInstance<GameAudioSettings>();
        s.SetVolume(AudioChannel.SFX, 0.3f);
        s.SetUserGain(AudioChannel.SFX, 0.5f);
        Assert.AreEqual(0.3f, s.GetVolume(AudioChannel.SFX), 0.0001f);
        Assert.AreEqual(0.5f, s.GetUserGain(AudioChannel.SFX), 0.0001f);
        Object.DestroyImmediate(s);
    }

    [Test]
    public void UserGain_DefaultIsOne()
    {
        var s = ScriptableObject.CreateInstance<GameAudioSettings>();
        Assert.AreEqual(1f, s.GetUserGain(AudioChannel.Music));
        Object.DestroyImmediate(s);
    }

    [Test]
    public void Rolloff_FullUpToMin_SilentAtMax_Monotonic()
    {
        var c = GameAudio.Rolloff(2f, 30f);
        Assert.AreEqual(1f, c.Evaluate(1f / 30f), 0.01f);
        Assert.AreEqual(0f, c.Evaluate(1f), 0.001f);
        Assert.AreEqual(0.5f, c.Evaluate(4f / 30f), 0.05f, "iki katı mesafede yarı ses (-6 dB)");
        float prev = 2f;
        for (float x = 0f; x <= 1f; x += 0.01f) { float g = c.Evaluate(x); Assert.LessOrEqual(g, prev + 0.01f); prev = g; }
    }

    [Test]
    public void IndoorZone_RotatedBox_ContainsAndFadesAtEdge()
    {
        var go = new GameObject("z");
        go.transform.SetPositionAndRotation(new Vector3(10, 0, 0), Quaternion.Euler(0, 90, 0));
        var z = go.AddComponent<IndoorZone>();
        z.size = new Vector3(10, 4, 2);   // 90 derece: dünyada z boyunca 10, x boyunca 2
        z.edgeFade = 2f;
        Assert.IsTrue(z.Contains(new Vector3(10, 0, 4.5f)));
        Assert.IsFalse(z.Contains(new Vector3(12, 0, 0)));
        Assert.AreEqual(1f, z.Weight(new Vector3(10.9f, 0, 0)), 0.001f);
        Assert.AreEqual(0.5f, z.Weight(new Vector3(12f, 0, 0)), 0.001f);
        Assert.AreEqual(0f, z.Weight(new Vector3(14f, 0, 0)), 0.001f);
        Object.DestroyImmediate(go);
    }

    // Ahır: içerideyken dışarıdaki uğultu/ortam sesi ambienceGain'e iner, kenarda yumuşak geçer, dışarıda dokunulmaz
    [Test]
    public void IndoorZone_AmbienceGain_InsideReducedOutsideUntouched()
    {
        var go = new GameObject("z");
        var z = go.AddComponent<IndoorZone>();
        z.size = new Vector3(10, 4, 10);
        z.edgeFade = 2f;
        z.ambienceGain = 0.2f;
        Assert.AreEqual(0.2f, z.AmbienceGainFor(Vector3.zero), 0.001f);
        Assert.AreEqual(0.6f, z.AmbienceGainFor(new Vector3(6f, 0, 0)), 0.001f);
        Assert.AreEqual(1f, z.AmbienceGainFor(new Vector3(9f, 0, 0)), 0.001f);
        Object.DestroyImmediate(go);
    }

    [Test]
    public void IndoorZone_AmbienceGain_DefaultLeavesAmbienceAlone()
    {
        var go = new GameObject("z");
        var z = go.AddComponent<IndoorZone>();
        z.size = new Vector3(10, 4, 10);
        Assert.AreEqual(1f, z.AmbienceGainFor(Vector3.zero), 0.001f);
        Object.DestroyImmediate(go);
    }
}
