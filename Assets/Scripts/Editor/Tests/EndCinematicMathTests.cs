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
    public void CornerLift_Profile()
    {
        Assert.AreEqual(0f, EndCinematicMath.CornerLift(9.9f, 10f, 11f), 1e-4f);
        Assert.AreEqual(1f, EndCinematicMath.CornerLift(11f, 10f, 11f), 1e-4f);
        Assert.AreEqual(1f, EndCinematicMath.CornerLift(20f, 10f, 11f), 1e-4f);
        float mid = EndCinematicMath.CornerLift(10.5f, 10f, 11f);
        Assert.Greater(mid, 0f);
        Assert.Less(mid, 1f);
        float prev = -1f;
        for (float t = 9f; t < 12f; t += 0.01f)
        {
            float v = EndCinematicMath.CornerLift(t, 10f, 11f);
            Assert.GreaterOrEqual(v, prev);
            prev = v;
        }
    }

    [Test]
    public void Lunge_AcceleratesAndArrivesAtBlack()
    {
        Assert.AreEqual(0f, EndCinematicMath.LungeProgress(29f, 30f, 30.35f), 1e-4f);
        Assert.AreEqual(0f, EndCinematicMath.LungeProgress(30f, 30f, 30.35f), 1e-4f);
        Assert.AreEqual(1f, EndCinematicMath.LungeProgress(30.35f, 30f, 30.35f), 1e-4f);
        Assert.AreEqual(1f, EndCinematicMath.LungeProgress(40f, 30f, 30.35f), 1e-4f);
        // Hızlanarak gelir: yarı zamanda yolun yarısından azını almış olur
        Assert.Less(EndCinematicMath.LungeProgress(30.175f, 30f, 30.35f), 0.5f);
    }

    [Test]
    public void Flashlight_OnOutsideFlicker()
    {
        const float start = 30f;
        for (float t = start - 5f; t < start; t += 0.01f)
            Assert.IsTrue(EndCinematicMath.FlashlightOn(t, start), "önce sönük: " + t);
        for (float t = start + EndCinematicMath.FlickerDuration + 0.001f; t < start + 10f; t += 0.01f)
            Assert.IsTrue(EndCinematicMath.FlashlightOn(t, start), "sonra sönük: " + t);
    }

    [Test]
    public void Flashlight_FlickersTwice()
    {
        const float start = 30f;
        int offs = 0;
        bool prev = true;
        for (float t = start - 0.05f; t < start + EndCinematicMath.FlickerDuration + 0.05f; t += 0.005f)
        {
            bool on = EndCinematicMath.FlashlightOn(t, start);
            if (prev && !on) offs++;
            prev = on;
        }
        Assert.AreEqual(2, offs);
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
    public void Schedule_PullAndWristAroundJacketLine()
    {
        var s = EndCinematicMath.Schedule(L);
        float w3 = s.lineStarts[5];
        Assert.AreEqual(w3 - 1.6f, s.pull, 1e-4f, "köşe W3'ten 1.6 sn önce kalkar");
        Assert.AreEqual(s.pull + 1.0f, s.pullEnd, 1e-4f);
        Assert.AreEqual(w3 + 0.5f, s.wrist, 1e-4f, "bileğe bakış W3'ün içinde");
        Assert.AreEqual(s.lineStarts[6], s.back, 1e-4f, "R4'te cesede döner");
    }

    [Test]
    public void Schedule_AttackBeats()
    {
        var s = EndCinematicMath.Schedule(L);
        Assert.AreEqual(s.creak + 0.7f, s.turnStart, 1e-4f);
        Assert.AreEqual(0.4f, s.turnEnd - s.turnStart, 1e-4f, "dönüş");
        Assert.AreEqual(1.2f, s.pauseEnd - s.turnEnd, 1e-4f, "duraksama");
        Assert.AreEqual(0.3f, s.lungeStart - s.pauseEnd, 1e-4f, "fener titremesi");
        Assert.AreEqual(0.35f, s.black - s.lungeStart, 1e-4f, "atılma; temas = siyah");
    }

    [Test]
    public void Schedule_EndingBeatsInOrder()
    {
        var shortLines = new float[10];
        for (int i = 0; i < 10; i++) shortLines[i] = 0.6f;
        foreach (var lengths in new[] { L, shortLines })
        {
            var s = EndCinematicMath.Schedule(lengths);
            var seq = new[] { s.pull, s.pullEnd, s.lineStarts[5], s.wrist, s.back, s.hush, s.lineStarts[7], s.creak,
                              s.turnStart, s.turnEnd, s.pauseEnd, s.lungeStart, s.black, s.lineStarts[8] };
            for (int i = 1; i < seq.Length; i++)
                Assert.Less(seq[i - 1], seq[i], "sıra bozuk: " + i);
            Assert.Greater(s.pull, EndCinematicMath.StartBlendDuration);
        }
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
        var s = EndCinematicMath.Schedule(L);
        var k = EndCinematicMath.PoseKnots;
        Assert.AreEqual(0.6f, EndCinematicMath.BeatTime(0.6f, s), 1e-4f);
        var real = new[] { 0f, 1.2f, s.pull, s.pullEnd, s.wrist, s.back, s.creak };
        Assert.AreEqual(real.Length, k.Length);
        for (int i = 0; i < k.Length; i++)
            Assert.AreEqual(k[i], EndCinematicMath.BeatTime(real[i], s), 1e-4f, "düğüm " + i);
        // Gıcırtıdan sonra kayma sabit (saldırı anları gerçek süreleriyle)
        Assert.AreEqual(k[6] + 2.95f, EndCinematicMath.BeatTime(s.creak + 2.95f, s), 1e-4f);
        float prev = -1f;
        for (float t = 0; t < s.end; t += 0.1f)
        {
            float b = EndCinematicMath.BeatTime(t, s);
            Assert.GreaterOrEqual(b, prev);
            prev = b;
        }
    }

    [Test]
    public void BeatTime_PullKeepsRealDuration()
    {
        // Köşe çekme pozda 1 sn, gerçekte 1 sn: el örtüyle aynı hızda gider
        var s = EndCinematicMath.Schedule(L);
        Assert.AreEqual(EndCinematicMath.PullDuration,
            EndCinematicMath.BeatTime(s.pullEnd, s) - EndCinematicMath.BeatTime(s.pull, s), 1e-4f);
    }

    [Test]
    public void BeatTime_InverseRoundTrips()
    {
        var s = EndCinematicMath.Schedule(L);
        foreach (var t in new[] { 0.5f, 5f, s.pull + 0.3f, s.wrist + 1f, s.creak + 1f, s.black + 2f })
            Assert.AreEqual(t, EndCinematicMath.BeatTimeInverse(EndCinematicMath.BeatTime(t, s), s), 1e-3f);
    }

    [Test]
    public void ImpactSound_LeavesHeadroom()
    {
        // Darbe, vurgu kuyruğu ve çınlamayla toplanınca kırpılmasın
        var clip = UnityEditor.AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Resources/Korku/Ani/Korku_Darbe.wav");
        var data = new float[clip.samples * clip.channels];
        clip.GetData(data, 0);
        float peak = 0f;
        foreach (var s in data) peak = Mathf.Max(peak, Mathf.Abs(s));

        var tl = UnityEditor.AssetDatabase.LoadAssetAtPath<UnityEngine.Timeline.TimelineAsset>("Assets/Cinematics/EndCinematic.playable");
        float vol = -1f;
        foreach (var track in tl.GetOutputTracks())
            if (track.name == "Darbe")
                foreach (var c in track.GetClips())
                    vol = new UnityEditor.SerializedObject(c.asset).FindProperty("m_ClipProperties.volume").floatValue;

        Assert.Greater(vol, 0f, "Darbe klibi yok");
        Assert.LessOrEqual(peak * vol, 0.6f);
    }

    [Test]
    public void EndingSounds_ArePreloaded()
    {
        // Timeline sesi tam zamanında çalabilsin (yüklenmemiş klip çarpma anını kaçırabilir)
        var paths = new System.Collections.Generic.List<string> { "Assets/Sfx/Ending/Cabinet_Creak.mp3", "Assets/Sfx/Ending/Breath_Hold.mp3",
            "Assets/Resources/Korku/Ani/Korku_Vurgu_Cok_Bas.wav", "Assets/Resources/Korku/Ani/Korku_Darbe.wav",
            "Assets/Sfx/Ending/Ear_Ring.mp3","Assets/Sfx/Ending/Phone_Ring.wav", "Assets/Sfx/Ending/Line_Hiss.wav" };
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
