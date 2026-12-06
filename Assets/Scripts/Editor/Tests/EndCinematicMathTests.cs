using NUnit.Framework;
using UnityEngine;

public class EndCinematicMathTests
{
    [Test]
    public void DoorLook_Profile()
    {
        Assert.AreEqual(0f, EndCinematicMath.DoorLookWeight(0f), 1e-4f);
        Assert.AreEqual(1f, EndCinematicMath.DoorLookWeight(1.1f), 1e-4f);
        Assert.AreEqual(1f, EndCinematicMath.DoorLookWeight(1.7f), 1e-4f);
        Assert.AreEqual(0f, EndCinematicMath.DoorLookWeight(3f), 1e-4f);
    }

    [Test]
    public void StartBlend_ReachesOneAt1_2s()
    {
        Assert.AreEqual(0f, EndCinematicMath.StartBlend(0f), 1e-4f);
        Assert.AreEqual(1f, EndCinematicMath.StartBlend(1.2f), 1e-4f);
        Assert.AreEqual(1f, EndCinematicMath.StartBlend(5f), 1e-4f);
    }

    [Test]
    public void Cabinet_StillBeforeCreak()
    {
        Assert.AreEqual(0f, EndCinematicMath.CabinetAngle(15.4f, 15.5f, 16.6f), 1e-4f);
    }

    [Test]
    public void Cabinet_LeansSlowlyDuringCreak()
    {
        // Gıcırtıdan devrilmeye kadar 5°'ye eğilir (arkadan gelen ışıkta gölgesi öne kayar)
        Assert.AreEqual(EndCinematicMath.CabinetPreLean, EndCinematicMath.CabinetAngle(16.6f, 15.5f, 16.6f), 1e-4f);
        float mid = EndCinematicMath.CabinetAngle(16.05f, 15.5f, 16.6f);
        Assert.Greater(mid, 0f);
        Assert.Less(mid, EndCinematicMath.CabinetPreLean);
    }

    [Test]
    public void Cabinet_FallAcceleratesAndEndsAt35()
    {
        float lean = EndCinematicMath.CabinetPreLean;
        Assert.AreEqual(35f, EndCinematicMath.CabinetAngle(17.4f, 15.5f, 16.6f), 1e-4f);
        float a2 = EndCinematicMath.CabinetAngle(16.8f, 15.5f, 16.6f) - lean;
        float a4 = EndCinematicMath.CabinetAngle(17.0f, 15.5f, 16.6f) - lean;
        Assert.Less(a2, a4 / 2f);
    }

    [Test]
    public void Hush_LeavesCinematicAndMaster()
    {
        CollectionAssert.DoesNotContain(EndCinematicMath.HushChannels, AudioChannel.Cinematic);
        CollectionAssert.DoesNotContain(EndCinematicMath.HushChannels, AudioChannel.Master);
        CollectionAssert.Contains(EndCinematicMath.HushChannels, AudioChannel.Music);
    }

    [Test]
    public void Hush_DoesNotMuteParentOfCinematicGroup()
    {
        // Mixer'da Cinematic, SFX'in altında: SFX kısılırsa dolap/çınlama/telefon sesleri de susar
        var mixer = GameAudio.Settings.mixer;
        foreach (var ch in EndCinematicMath.HushChannels)
            Assert.AreEqual(0, mixer.FindMatchingGroups(ch + "/Cinematic").Length, ch + " Cinematic'in ebeveyni; susturulamaz");
    }

    // Telefon konuşması: replik süreleri (R1, W1, R2, W2, R3, W3, R4, R5, R6, R7)
    static readonly float[] L = { 1.2f, 4.0f, 0.9f, 3.4f, 1.6f, 3.5f, 2.4f, 0.8f, 2.6f, 1.0f };

    [Test]
    public void Schedule_LinesAreSequentialWithoutOverlap()
    {
        var s = EndCinematicMath.Schedule(L);
        Assert.AreEqual(EndCinematicMath.FirstLineAt, s.lineStarts[0], 1e-4f);
        for (int i = 1; i <= 6; i++)
            Assert.AreEqual(s.lineStarts[i - 1] + L[i - 1] + EndCinematicMath.LineGap, s.lineStarts[i], 1e-4f);
    }

    [Test]
    public void Schedule_HushAfterGetOut_ThenSilence_ThenWayne()
    {
        var s = EndCinematicMath.Schedule(L);
        Assert.AreEqual(s.lineStarts[6] + L[6] + 0.2f, s.hush, 1e-4f);
        Assert.AreEqual(s.hush + 2.0f, s.lineStarts[7], 1e-4f);
        Assert.AreEqual(s.lineStarts[7] + L[7] + 0.3f, s.creak, 1e-4f);
    }

    [Test]
    public void Schedule_ReachDuringJacketLine()
    {
        var s = EndCinematicMath.Schedule(L);
        Assert.AreEqual(s.lineStarts[5] + 0.6f, s.reach, 1e-4f);
    }

    [Test]
    public void Schedule_FallKeepsOldOffsetsFromCreak()
    {
        var s = EndCinematicMath.Schedule(L);
        Assert.AreEqual(s.creak + 0.7f, s.turnStart, 1e-4f);
        Assert.AreEqual(s.creak + 1.1f, s.turnEnd, 1e-4f);
        Assert.AreEqual(s.creak + 1.1f, s.fall, 1e-4f);
        Assert.AreEqual(s.creak + 1.9f, s.black, 1e-4f);
    }

    [Test]
    public void Schedule_RichardCallsAfterBlack_ThenCredits()
    {
        var s = EndCinematicMath.Schedule(L);
        Assert.AreEqual(s.black + 1.6f, s.lineStarts[8], 1e-4f);
        Assert.AreEqual(s.lineStarts[8] + L[8] + 1.2f, s.lineStarts[9], 1e-4f);
        Assert.AreEqual(s.lineStarts[9] + L[9] + 1.5f, s.end, 1e-4f);
    }

    [Test]
    public void BeatTime_MapsKnotsAndIsMonotonic()
    {
        Assert.AreEqual(0.6f, EndCinematicMath.BeatTime(0.6f, 21f, 27f), 1e-4f);
        Assert.AreEqual(13f, EndCinematicMath.BeatTime(21f, 21f, 27f), 1e-4f);
        Assert.AreEqual(15f, EndCinematicMath.BeatTime(27f, 21f, 27f), 1e-4f);
        Assert.AreEqual(16.9f, EndCinematicMath.BeatTime(28.9f, 21f, 27f), 1e-4f);
        float prev = -1f;
        for (float t = 0; t < 35f; t += 0.1f)
        {
            float b = EndCinematicMath.BeatTime(t, 21f, 27f);
            Assert.GreaterOrEqual(b, prev);
            prev = b;
        }
    }

    [Test]
    public void BeatTime_InverseRoundTrips()
    {
        foreach (var t in new[] { 0.5f, 5f, 19f, 24f, 30f })
            Assert.AreEqual(t, EndCinematicMath.BeatTimeInverse(EndCinematicMath.BeatTime(t, 21f, 27f), 21f, 27f), 1e-3f);
    }

    [Test]
    public void FallSound_LeavesHeadroom()
    {
        // Cabinet_Fall dosyası tepe 1.0'a dayanıyor; gıcırtı kuyruğu ve çınlamayla toplanınca kırpılmasın
        var clip = UnityEditor.AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Sfx/Ending/Cabinet_Fall.mp3");
        var data = new float[clip.samples * clip.channels];
        clip.GetData(data, 0);
        float peak = 0f;
        foreach (var s in data) peak = Mathf.Max(peak, Mathf.Abs(s));

        var tl = UnityEditor.AssetDatabase.LoadAssetAtPath<UnityEngine.Timeline.TimelineAsset>("Assets/Cinematics/EndCinematic.playable");
        float vol = -1f;
        foreach (var track in tl.GetOutputTracks())
            if (track.name == "Dolap_Devrilme")
                foreach (var c in track.GetClips())
                    vol = new UnityEditor.SerializedObject(c.asset).FindProperty("m_ClipProperties.volume").floatValue;

        Assert.Greater(vol, 0f, "Dolap_Devrilme klibi yok");
        Assert.LessOrEqual(peak * vol, 0.6f);
    }

    [Test]
    public void EndingSounds_ArePreloaded()
    {
        // Timeline sesi tam zamanında çalabilsin (yüklenmemiş klip çarpma anını kaçırabilir)
        var paths = new System.Collections.Generic.List<string> { "Assets/Sfx/Ending/Cabinet_Creak.mp3", "Assets/Sfx/Ending/Cabinet_Fall.mp3",
            "Assets/Sfx/Ending/Ear_Ring.mp3", "Assets/Sfx/Ending/Phone_Ring.wav", "Assets/Sfx/Ending/Line_Hiss.wav" };
        foreach (var n in new[] { "End_R1_IsItDone", "End_W1_Body", "End_R2_ABody", "End_W2_CallYou", "End_R3_Whose",
                                  "End_W3_Jacket", "End_R4_GetOut", "End_R5_Wayne", "End_R6_AnswerMe", "End_R7_Wayne" })
            paths.Add("Assets/Sfx/Ending/Dialogue/" + n + ".wav");
        foreach (var p in paths)
        {
            var imp = (UnityEditor.AudioImporter)UnityEditor.AssetImporter.GetAtPath(p);
            Assert.IsNotNull(imp, p);
            Assert.IsTrue(imp.defaultSampleSettings.preloadAudioData, p + " preload kapalı");
        }
    }
}
