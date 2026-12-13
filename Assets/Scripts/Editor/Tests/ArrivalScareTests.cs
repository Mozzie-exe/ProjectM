using System.Linq;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

// İlk 5 dakika (13 Aralık): kurallar ve sahnedeki kurulum. Tools > Level > Build Arrival
public class ArrivalScareTests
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

    ArrivalScare Scare()
    {
        var root = scene.GetRootGameObjects().SingleOrDefault(g => g.name == ArrivalScareBuilder.RootName);
        Assert.IsNotNull(root, "Tools > Level > Build Arrival");
        return root.GetComponent<ArrivalScare>();
    }

    [TestCase(100f, 5f, true, false)]    // uzak
    [TestCase(50f, 5f, true, true)]
    [TestCase(50f, 40f, true, false)]    // başka yere bakıyor
    [TestCase(50f, 5f, false, false)]    // önü kapalı
    [TestCase(20f, 5f, true, false)]     // çok yakın, siluet anlaşılır
    public void Window_LightsOnlyWhenSeenFromAfar(float distance, float angle, bool sees, bool expected)
        => Assert.AreEqual(expected, ArrivalMath.WindowStarts(distance, angle, sees));

    [Test]
    public void Window_LightsThenGoesOut()
    {
        Assert.AreEqual(1f, ArrivalMath.WindowGain(3f));
        Assert.Less(ArrivalMath.WindowGain(5.7f), 0.5f, "sönmeden önce titrer");
        Assert.AreEqual(0f, ArrivalMath.WindowGain(ArrivalMath.WindowTime));
    }

    [Test]
    public void Door_ShakeDiesBeforeNextKnock()
    {
        Assert.Greater(ArrivalMath.Shake(0f), 0.5f);
        Assert.AreEqual(0f, ArrivalMath.Shake(ArrivalMath.KnockGap - 0.01f));
        Assert.AreEqual(0f, ArrivalMath.Shake(-1f));
    }

    [Test]
    public void Scene_IsWired()
    {
        var s = Scare();
        foreach (var o in new Object[] { s.windowLight, s.figure, s.window, s.windowHit, s.mailbox, s.door, s.doorLeaf, s.knock })
            Assert.IsNotNull(o);
        Assert.AreEqual(3, s.lidSounds.Count(c => c != null));
        Assert.IsFalse(s.figure.activeSelf);
        Assert.IsFalse(s.windowLight.enabled);
        Assert.AreEqual(0, s.figure.GetComponentsInChildren<Collider>(true).Length);
        float shadow = s.figure.transform.position.x - s.window.position.x;
        Assert.That(shadow, Is.InRange(0.03f, 0.5f), "gölge camın önünde, tahtaların arkasında");
        Assert.Less(s.windowLight.transform.position.x, s.window.position.x - 1f, "ışık odada");
        Assert.Less(Vector3.Distance(s.mailbox.position, ClueMail().transform.position), 2f);
    }

    ClueItem ClueMail() => scene.GetRootGameObjects().SelectMany(g => g.GetComponentsInChildren<ClueItem>(true))
                                .Single(c => c.entry.id == ItemIds.ClueMail);

    [Test]
    public void FrontDoor_StaysLockedAndReports()
    {
        var s = Scare();
        var d = s.doorLeaf.GetComponentInParent<Door>();
        Assert.AreEqual("DisKapi_On", d.name);
        Assert.IsTrue(d.locked);
        Assert.IsNotNull(d.lockedSound);
        var k = d.GetComponent<KnockDoor>();
        Assert.AreSame(s, k.scare);
        Assert.IsNull(d.GetComponent<KeyLock>(), "ön kapı anahtarla açılmaz");
    }
}
