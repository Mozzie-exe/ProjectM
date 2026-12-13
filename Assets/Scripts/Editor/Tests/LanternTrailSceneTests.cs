using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

// Yönlendirme (12 Aralık): sahnedeki fener izi ve yazılar. Tools > Level > Build Lantern Trail
public class LanternTrailSceneTests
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

    IEnumerable<T> All<T>() where T : Component => scene.GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren<T>(true));

    LanternTrail Trail()
    {
        var t = All<LanternTrail>().ToList();
        Assert.AreEqual(1, t.Count, "sahnede bir LanternTrail olmalı");
        return t[0];
    }

    Vector3[] Spots() => Trail().lamps.Select(l => l.light.transform.position).ToArray();

    KeyLock Lock(string name) => All<KeyLock>().Single(k => k.name == name);

    [Test]
    public void Lamps_LeadFromBarnToShed()
    {
        var p = Spots();
        Assert.That(p.Length, Is.InRange(5, 7));
        Vector3 barnDoor = All<Transform>().Single(t => t.name == "Ahir_Kapi_Sag_Aralik").position;
        Assert.LessOrEqual(TrailMath.Flat(p[0], barnDoor), TrailMath.MaxGap);
        Assert.LessOrEqual(TrailMath.Flat(p.Last(), Lock("Kapi_Kulube").transform.position), 8f);
        for (int i = 1; i < p.Length; i++)
        {
            Assert.LessOrEqual(TrailMath.Flat(p[i - 1], p[i]), TrailMath.MaxGap, i + ". aralık");
            Assert.Less(TrailMath.Flat(p[i], p.Last()), TrailMath.Flat(p[i - 1], p.Last()), i + ". lamba kulübeye yaklaşmalı");
        }
    }

    [Test]
    public void Path_BetweenLampsIsWalkable()
    {
        var p = Spots();
        for (int i = 1; i < p.Length; i++)
        {
            Vector3 a = p[i - 1], b = p[i];
            a.y -= 0.6f; b.y = a.y;
            foreach (var h in Physics.CapsuleCastAll(a - Vector3.up * 0.6f, a + Vector3.up * 0.6f, 0.5f, (b - a).normalized,
                                                     (b - a).magnitude, ~0, QueryTriggerInteraction.Ignore))
                Assert.IsTrue(h.collider is TerrainCollider, i + ". aralıkta engel: " + h.collider.name);
        }
    }

    [Test]
    public void Trail_IsWiredAndHarmless()
    {
        var t = Trail();
        Assert.AreEqual(Lock("Kapi_Kulube").GetComponent<Door>(), t.shedDoor);
        Assert.AreEqual(ItemIds.KeyShed, t.requiredKey);
        Vector3 key = All<PickupItem>().Single(k => k.itemId == ItemIds.KeyShed).transform.position;
        Assert.IsTrue(t.barn.Contains(key), "anahtarın yeri ahırın içinde sayılmalı");
        Assert.IsFalse(t.barn.Contains(Spots()[0]));
        Assert.IsEmpty(t.GetComponentsInChildren<Collider>(true));
        foreach (var l in t.lamps)
        {
            Assert.AreEqual(LightShadows.None, l.light.shadows);
            Assert.IsNotNull(l.flame);
            Assert.IsNotNull(l.glare);
        }
    }

    [Test]
    public void Lamps_HaveHiddenOutEffect()
    {
        foreach (var l in Trail().lamps)
        {
            Assert.IsNotNull(l.outFx);
            Assert.IsNotNull(l.outFx.puff);
            Assert.IsNotNull(l.outFx.flutter);
            Assert.IsNotNull(l.outFx.smoke.GetComponent<ParticleSystemRenderer>().sharedMaterial);
            Assert.IsFalse(l.outFx.smoke.main.playOnAwake);
            Assert.IsFalse(l.outFx.smoke.main.loop);
            Assert.IsFalse(l.outFx.ember.enabled);
            Assert.IsFalse(l.outFx.emberGlare.gameObject.activeSelf);
        }
    }

    [Test]
    public void EveryLockedDoor_SaysWhereToLook()
    {
        var locks = All<KeyLock>().ToList();
        Assert.AreEqual(6, locks.Count);
        foreach (var k in locks)
        {
            Assert.IsNotEmpty(k.hint, k.name);
            StringAssert.StartsWith("Kilitli.", k.noKeyMessage, k.name);
            StringAssert.DoesNotContain(k.hint, k.noKeyMessage, k.name + ": ipucu iki kez yazılmasın");
        }
        Assert.AreEqual(ItemIds.CluePhoto, Lock("Kapak_Bodrum").hintClue);
        StringAssert.Contains("Korkuluk", Lock("Kapak_Bodrum").clueHint);
        StringAssert.Contains("yatak odasında", Lock("Kapi_YatakOdasi2").hint);
    }

    [Test]
    public void PocketAndMap_PointTheWay()
    {
        StringAssert.Contains("cebi kabarık", All<PickupItem>().Single(p => p.itemId == ItemIds.KeyBasement).gatedMessage);
        var map = All<ClueItem>().Single(c => c.entry.id == ItemIds.ClueMap);
        StringAssert.StartsWith("Tarladaki kuyudan", map.entry.text);
        StringAssert.StartsWith("Kuyunun doğusunda", map.entry.comment, "seslendirilen cümle değişmemeli");
    }
}
