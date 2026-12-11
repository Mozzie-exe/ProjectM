using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Timeline;

// Kurulmuş oyun sonu sinematiği (EndCinematic.playable + açık sahne): telefon konuşması
public class EndCinematicBuildTests
{
    static readonly string[] LineNames =
    {
        "End_R1_IsItDone", "End_W1_Body", "End_R2_ABody", "End_W2_CallYou", "End_R3_Whose",
        "End_W3_Jacket", "End_R4_GetOut", "End_R5_Wayne", "End_R6_AnswerMe", "End_R7_Wayne",
    };
    static readonly string[] LinesTR =
    {
        "Wayne. Bitti mi?",
        "Richard... burada bir ceset var. Bodrumda. Üstü örtülü.",
        "Ceset mi?",
        "Ne yapayım? Beni ara demiştin. Karakolu değil.",
        "...Kimin cesedi, Wayne?",
        "Bilmiyorum. Ceketi... benimkinin aynısı.",
        "Beni dinle. Çık oradan. Hemen.",
        "Wayne?",
        "Wayne? ...Wayne! Cevap ver.",
        "...Wayne.",
    };

    const string ScenePath = "Assets/Scenes/SampleScene.unity";
    Scene scene;
    bool openedHere;

    // Test runner boş sahnede çalışır: oyun sahnesini (açık değilse) ek olarak açıp sonda kapatır
    [OneTimeSetUp]
    public void OpenScene()
    {
        scene = SceneManager.GetSceneByPath(ScenePath);
        openedHere = !scene.isLoaded;
        if (openedHere) scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Additive);
    }

    [OneTimeTearDown]
    public void CloseScene()
    {
        if (openedHere) EditorSceneManager.CloseScene(scene, true);
    }

    static TimelineAsset Timeline() =>
        AssetDatabase.LoadAssetAtPath<TimelineAsset>("Assets/Cinematics/EndCinematic.playable");

    static List<TimelineClip> DialogueClips()
    {
        var track = Timeline().GetOutputTracks().FirstOrDefault(t => t.name == "Diyalog");
        Assert.IsNotNull(track, "Diyalog parçası yok");
        return track.GetClips().OrderBy(c => c.start).ToList();
    }

    EndCinematic Ending()
    {
        EndCinematic ec = null;
        foreach (var root in scene.GetRootGameObjects())
            if (!ec) ec = root.GetComponentInChildren<EndCinematic>(true);
        Assert.IsNotNull(ec, "Sahnede EndCinematic yok");
        return ec;
    }

    [Test]
    public void Timeline_HasAllTenLinesInOrder()
    {
        var clips = DialogueClips();
        Assert.AreEqual(10, clips.Count);
        for (int i = 0; i < 10; i++)
        {
            Assert.AreEqual(LineNames[i], ((AudioPlayableAsset)clips[i].asset).clip.name);
            if (i > 0) Assert.GreaterOrEqual(clips[i].start, clips[i - 1].end, "çakışma: " + LineNames[i]);
        }
    }

    [Test]
    public void Timeline_NoPhoneBuzzTrack()
    {
        Assert.IsFalse(Timeline().GetOutputTracks().Any(t => t.name == "Telefon"));
    }

    [Test]
    public void Timeline_EndsAfterLastLine()
    {
        Assert.GreaterOrEqual(Timeline().duration, DialogueClips()[9].end + 1.4);
    }

    [Test]
    public void Scene_HushAfterGetOutLine()
    {
        var c = DialogueClips();
        var ec = Ending();
        Assert.GreaterOrEqual(ec.hushAt, (float)c[6].end - 1e-3f, "R4 bitmeden susuyor");
        Assert.Greater(ec.creakAt, (float)c[7].end, "gıcırtı R5'ten önce");
        Assert.Less(ec.blackAt, (float)c[8].start, "R6 siyahtan önce");
    }

    [Test]
    public void Scene_SubtitlesCoverEveryLine()
    {
        var c = DialogueClips();
        var ec = Ending();
        Assert.IsNotNull(ec.subtitles);
        Assert.AreEqual(10, ec.subtitles.Length);
        for (int i = 0; i < 10; i++)
        {
            Assert.AreEqual((float)c[i].start, ec.subtitles[i].start, 1e-3f, LineNames[i]);
            Assert.AreEqual(LinesTR[i], ec.subtitles[i].text);
        }
    }

    // ---- Yeni son: ceket, saat, korkuluk
    static TrackAsset Track(string name) => Timeline().GetOutputTracks().FirstOrDefault(t => t.name == name);

    [Test]
    public void Timeline_NoCabinetFall_HasAttackSounds()
    {
        var ec = Ending();
        Assert.IsNull(Track("Dolap_Devrilme"), "dolap devrilme sesi kalmış");
        foreach (var n in new[] { "Vurgu", "Nefes", "Darbe" })
        {
            Assert.IsNotNull(Track(n), n + " parçası yok");
            Assert.AreEqual(1, Track(n).GetClips().Count(), n);
        }
        Assert.AreEqual(ec.blackAt, (float)Track("Darbe").GetClips().First().start, 1e-3f, "darbe siyahla aynı anda");
        Assert.AreEqual(ec.showScarecrowAt + 0.7f + 0.4f, (float)Track("Vurgu").GetClips().First().start, 1e-3f, "vurgu dönüş bitince");
    }

    [Test]
    public void Scene_CabinetDoesNotMove()
    {
        Assert.IsNull(typeof(EndCinematic).GetField("cabinet"), "EndCinematic dolabı hâlâ oynatıyor");
    }

    [Test]
    public void Scene_ScarecrowHiddenAtStart()
    {
        var ec = Ending();
        Assert.IsNotNull(ec.scarecrow, "korkuluk bağlı değil");
        Assert.IsFalse(ec.scarecrow.gameObject.activeSelf, "korkuluk başta görünüyor");
        Assert.AreEqual(ec.blackAt, ec.lungeAt + 0.35f, 1e-3f);
        Assert.AreEqual(ec.lungeAt, ec.flickerAt + 0.3f, 1e-3f);
        Assert.Greater(ec.showScarecrowAt, ec.hushAt);
    }

    // Fener yakından vurunca yüz bembeyaz patlamasın: sondaki korkuluk kendi koyu, mat kopyalarını kullanır
    // (ahırdaki korkuluğun ortak malzemeleri değişmez)
    [Test]
    public void Scene_ScarecrowMaterialsDimmedCopies()
    {
        var r = Ending().scarecrow.GetComponent<MeshRenderer>();
        Assert.IsNotEmpty(r.sharedMaterials);
        foreach (var m in r.sharedMaterials)
        {
            StringAssert.StartsWith("Assets/Cinematics/EndScarecrow_", AssetDatabase.GetAssetPath(m), m.name + " ortak malzeme");
            var c = m.GetColor("_BaseColor");
            Assert.LessOrEqual(Mathf.Max(c.r, c.g, c.b), 0.5f, m.name + " fazla açık");
            Assert.LessOrEqual(m.GetFloat("_Smoothness"), 0.2f, m.name + " fazla parlak");
        }
    }

    [Test]
    public void Scene_WatchOnBothWrists()
    {
        var root = Ending().transform;
        Assert.IsNotNull(root.Find("Rig/ForeL/Saat"), "Wayne'in bileğinde saat yok");
        Assert.IsNotNull(root.Find("CesetKolu/Olcek/Fore/Saat"), "cesedin bileğinde saat yok");
    }

    [Test]
    public void Scene_SheetCornerCoversCorpseWrist()
    {
        var root = Ending().transform;
        var corner = root.Find("OrtuKosesi");
        Assert.IsNotNull(corner, "örtü köşesi yok");
        var r = corner.GetComponentInChildren<Renderer>();
        Assert.IsNotNull(r, "örtü köşesinde renderer yok");
        Assert.AreEqual("Linen_Dirty", r.sharedMaterial.name);
        var watch = root.Find("CesetKolu/Olcek/Fore/Saat").position;
        var b = r.bounds;
        Assert.IsTrue(watch.x > b.min.x && watch.x < b.max.x && watch.z > b.min.z && watch.z < b.max.z, "köşe saati örtmüyor");
        Assert.Greater(b.max.y, watch.y, "köşe saatin altında");
    }

    [Test]
    public void Scene_FlashLightsBound()
    {
        var ec = Ending();
        Assert.IsNotNull(ec.flashLights);
        Assert.AreEqual(2, ec.flashLights.Length);
        foreach (var l in ec.flashLights) Assert.IsNotNull(l);
    }

    [Test]
    public void EndCinematic_SubtitleDrawnAboveBlack()
    {
        var ec = Ending();
        Assert.IsNotNull(ec.subtitleText, "altyazı yok");
        Assert.IsNotNull(ec.black, "siyah yok");
        Assert.AreSame(ec.black.transform.parent, ec.subtitleText.transform.parent);
        Assert.Greater(ec.subtitleText.transform.GetSiblingIndex(), ec.black.transform.GetSiblingIndex());
    }
}
