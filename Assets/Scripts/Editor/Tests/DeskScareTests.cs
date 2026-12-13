using System.Linq;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

// Çalışma odası masa olayı (13 Aralık): kurallar ve sahnedeki kurulum. Tools > Level > Build Desk Scare
public class DeskScareTests
{
    const string ScenePath = "Assets/Scenes/SampleScene.unity";
    Scene scene;
    bool openedHere;

    [OneTimeSetUp]
    public void OpenScene()
    {
        scene = SceneManager.GetSceneByPath(ScenePath);
        openedHere = !scene.isLoaded;
        if (openedHere) scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Additive);
        Physics.SyncTransforms();
    }

    [OneTimeTearDown]
    public void CloseScene()
    {
        if (openedHere) EditorSceneManager.CloseScene(scene, true);
    }

    DeskScare Scare()
    {
        var root = scene.GetRootGameObjects().SingleOrDefault(g => g.name == DeskScareBuilder.RootName);
        Assert.IsNotNull(root, "Tools > Level > Build Desk Scare");
        return root.GetComponent<DeskScare>();
    }

    [Test]
    public void Lamp_BlinksButNotTooFast()
    {
        int changes = 0, on = 0, n = 0;
        bool last = DeskMath.LampOn(0f);
        Assert.IsFalse(last, "oda karanlıkken yanmaya başlar");
        for (float t = 0f; t < DeskMath.BlinkLoop; t += 0.01f, n++)
        {
            bool now = DeskMath.LampOn(t);
            if (now != last) changes++;
            if (now) on++;
            last = now;
        }
        Assert.GreaterOrEqual(changes, 5);
        Assert.Less(changes / 2f / DeskMath.BlinkLoop, 3f, "saniyede 3 çakmadan az");
        Assert.Greater(on, n / 2, "çoğunlukla yanık");
        Assert.AreEqual(DeskMath.LampOn(0.5f), DeskMath.LampOn(0.5f + DeskMath.BlinkLoop));
    }

    [TestCase(5f, true, false)]
    [TestCase(3f, true, true)]
    [TestCase(3f, false, false)]
    [TestCase(1.8f, false, true)]
    public void Drawer_BurstsNearDesk(float distance, bool inView, bool expected)
        => Assert.AreEqual(expected, DeskMath.Bursts(distance, inView));

    [Test]
    public void Scene_IsWired()
    {
        var s = Scare();
        Assert.IsNotNull(s.lamp);
        Assert.IsNotNull(s.glare);
        Assert.IsNotNull(s.flutter);
        Assert.IsNotNull(s.burst);
        Assert.IsNotNull(s.drawerFront);
        Assert.IsTrue(s.room.Contains(s.lamp.transform.position));
        Assert.IsTrue(s.room.Contains(s.drawerFront.position));
    }

    [Test]
    public void Drawer_StartsClosedAndCarriesPage()
    {
        var d = Scare().drawer;
        Assert.IsFalse(d.startOpen);
        Assert.IsFalse(d.locked);
        var clue = d.GetComponentInChildren<ClueItem>(true);
        Assert.IsNotNull(clue, "günlük sayfası çekmecenin içinde olmalı");
        CollectionAssert.AreEquivalent(clue.GetComponents<Collider>(), d.contents);

        var body = d.GetComponent<Renderer>().bounds;
        var desk = d.transform.parent.GetComponent<Collider>().bounds;
        Assert.Less(desk.min.x - body.min.x, 0.1f, "çekmece kapalı durmalı");
        var page = clue.GetComponentInChildren<Renderer>().bounds;
        Assert.IsTrue(body.Contains(page.center), "kâğıt çekmecenin içinde");

        float travel = d.transform.parent.TransformVector(d.openOffset).magnitude;
        Assert.That(travel, Is.InRange(0.4f, body.size.x - 0.1f), "açılınca masadan kopmamalı");
        Assert.Greater(DeskMath.BurstForce, travel + 0.5f, "oyuncuya çarpmamalı");
    }
}
