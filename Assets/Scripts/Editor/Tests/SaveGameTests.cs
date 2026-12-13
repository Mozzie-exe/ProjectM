using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

// Kayıt dosyası ve kayda giren sahne objeleri. Gerçek kayda dokunmaz (PathOverride).
public class SaveGameTests
{
    const string ScenePath = "Assets/Scenes/SampleScene.unity";
    Scene scene;
    bool openedHere;
    string path;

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

    [SetUp]
    public void Setup()
    {
        path = Path.Combine(Application.temporaryCachePath, "kayit_test.json");
        SaveGame.PathOverride = path;
        SaveGame.Delete();
    }

    [TearDown]
    public void Teardown()
    {
        SaveGame.Disabled = false;
        SaveGame.Delete();
        SaveGame.PathOverride = null;
    }

    [Test]
    public void WriteThenRead_KeepsEverything()
    {
        var d = new SaveGame.Data { position = new Vector3(1f, 2f, 3f), yaw = 90f, pitch = -5f, battery = 0.4f, flashlightOn = false };
        d.itemIds.Add("key_back"); d.itemNames.Add("Arka kapı anahtarı");
        d.clues.Add("clue_map");
        d.keys.Add("Ev/Kapi:Door"); d.states.Add("0;95");
        Assert.IsTrue(SaveGame.Write(d));
        Assert.IsTrue(SaveGame.Write(d), "var olan kaydın üstüne yazma");
        var r = SaveGame.Read();
        Assert.AreEqual(d.position, r.position);
        Assert.AreEqual(0.4f, r.battery, 1e-5f);
        Assert.IsFalse(r.flashlightOn);
        Assert.AreEqual("Arka kapı anahtarı", r.itemNames[0]);
        Assert.AreEqual("clue_map", r.clues[0]);
        Assert.AreEqual("0;95", r.states[0]);
    }

    [Test]
    public void MissingFile_IsNoSave() => Assert.IsNull(SaveGame.Read());

    [Test]
    public void BrokenFile_IsNoSave()
    {
        File.WriteAllText(path, "{yarım");
        UnityEngine.TestTools.LogAssert.Expect(LogType.Warning, new System.Text.RegularExpressions.Regex("Kayıt okunamadı"));
        Assert.IsNull(SaveGame.Read());
    }

    [Test]
    public void OldVersion_IsNoSave() => Assert.IsNull(SaveGame.Parse("{\"version\":0}"));

    [Test]
    public void Disabled_WritesNothing()
    {
        SaveGame.Disabled = true;
        Assert.IsFalse(SaveGame.Write(new SaveGame.Data()));
        Assert.IsFalse(File.Exists(path));
    }

    // Aynı anahtar iki objeye giderse kayıt yanlış objeye yüklenir
    [Test]
    public void SceneObjects_HaveUniqueKeys()
    {
        var keys = SaveGame.Objects(scene).Select(o => o.key).ToList();
        Assert.Greater(keys.Count, 80);
        Assert.AreEqual(keys.Count, keys.Distinct().Count());
    }

    // İlerlemeyi taşıyan her tür kayda giriyor
    [Test]
    public void SceneObjects_CoverProgress()
    {
        var types = SaveGame.Objects(scene).Select(o => o.obj.GetType()).ToHashSet();
        foreach (var t in new[] { typeof(Door), typeof(Drawer), typeof(SlidingDoor), typeof(PickupItem), typeof(DigSpot), typeof(PushableShelf),
                                  typeof(BreakableGlass), typeof(Fireplace), typeof(BarnScare), typeof(RoadScare), typeof(LanternTrail),
                                  typeof(DeskScare), typeof(ArrivalScare), typeof(EndCinematic), typeof(BatteryPickup) })
            Assert.IsTrue(types.Contains(t), t.Name);
    }

    [Test]
    public void FadeCurve_IsMonotonicAndReachesEnds()
    {
        Assert.AreEqual(0f, ScreenFade.Curve(0f, 1f, 0f), 1e-5f);
        Assert.AreEqual(1f, ScreenFade.Curve(0f, 1f, 1f), 1e-5f);
        Assert.AreEqual(0.3f, ScreenFade.Curve(0.3f, 1f, 0f), 1e-5f);   // yarıda kalan geçiş bulunduğu yerden sürer
        for (float k = 0f; k < 1f; k += 0.1f) Assert.Less(ScreenFade.Curve(0f, 1f, k), ScreenFade.Curve(0f, 1f, k + 0.1f));
    }
}
