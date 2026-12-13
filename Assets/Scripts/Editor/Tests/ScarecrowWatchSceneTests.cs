using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

// Korkuluk izliyor (12 Aralık): sahnedeki kurulum. Tools > Level > Build Scarecrow Watch
public class ScarecrowWatchSceneTests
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

    [Test]
    public void AllScarecrows_HaveFaceOnFront()
    {
        var crows = All<MeshFilter>().Where(m => m.sharedMesh != null && m.sharedMesh.name == "Scarecrow"
                                                  && m.name != ArrivalScareBuilder.ShadowName).ToList();
        Assert.GreaterOrEqual(crows.Count, 6);
        foreach (var c in crows)
        {
            string where = c.transform.parent.name + " " + c.transform.position;
            var faces = c.transform.Cast<Transform>().Where(t => t.name == "Yuz").ToList();
            Assert.AreEqual(1, faces.Count, where);
            Assert.AreEqual(0, faces[0].GetComponentsInChildren<Collider>(true).Length, where);
            Assert.GreaterOrEqual(faces[0].GetComponent<MeshRenderer>().sharedMaterials.Count(m => m != null), 4, where);
            var b = faces[0].GetComponent<MeshFilter>().sharedMesh.bounds;
            Assert.That(b.center.z, Is.InRange(2f, 2.4f), "yüz kafanın hizasında değil");
            Assert.Less(b.min.y, -0.19f, "gözler öne (-Y) bakmalı");
            Assert.Greater(b.min.y, -0.3f);
        }
    }

    GameObject Root() => scene.GetRootGameObjects().SingleOrDefault(g => g.name == "KorkulukIzliyor");

    T Part<T>() where T : Component
    {
        Assert.IsNotNull(Root(), "Tools > Level > Build Scarecrow Watch");
        return Root().GetComponentInChildren<T>(true);
    }

    [Test]
    public void BarnLamp_HasOutEffect()
    {
        var fx = Part<RoadScare>().outFx;
        Assert.IsNotNull(fx);
        Assert.IsNotNull(fx.puff);
        Assert.IsNotNull(fx.flutter);
        Assert.IsNotNull(fx.smoke);
        Assert.IsFalse(fx.ember.enabled);
        Assert.Greater(fx.hearDistance, WatchMath.LampNear);
        Assert.AreEqual(0, fx.GetComponentsInChildren<Collider>(true).Length);
    }

    static Vector3 Flat(Vector3 v) => new Vector3(v.x, 0f, v.z);

    [Test]
    public void Watch_HasFourFieldScarecrows()
    {
        var crows = Part<ScarecrowWatch>().crows;
        Assert.AreEqual(4, crows.Distinct().Count());
        Assert.AreEqual(4, crows.Length);
        foreach (var c in crows) Assert.AreEqual("Scarecrows", c.parent.name);
    }

    [Test]
    public void PocketKey_StaysOnItsScarecrow()
    {
        var pocket = All<Transform>().Single(t => t.name == "Korkuluk_Cebi");
        CollectionAssert.Contains(Part<ScarecrowWatch>().crows, pocket.parent);
        Assert.Less(Vector3.Distance(pocket.parent.position, new Vector3(190.3f, 10f, 385.9f)), 0.5f);
    }

    [Test]
    public void RoadCrow_HasNoColliderAndStandsOffPath()
    {
        var road = Part<RoadScare>();
        Assert.AreEqual(0, road.crow.GetComponentsInChildren<Collider>(true).Length);
        Vector3 a = Flat(All<KeyLock>().Single(k => k.name == "DisKapi_Veranda").transform.position), b = Flat(road.barn.door.transform.position);
        Vector3 p = Flat(road.crow.position), d = (b - a).normalized;
        float off = Vector3.Cross(d, p - a).magnitude;
        Assert.That(off, Is.InRange(25f, 45f));
        Assert.That(Vector3.Dot(p - a, d) / (b - a).magnitude, Is.InRange(0.4f, 0.75f), "yürüyüşün ortasında olmalı");
    }

    [Test]
    public void Lamp_SingleShadowless()
    {
        var lights = Part<RoadScare>().GetComponentsInChildren<Light>(true);
        Assert.AreEqual(1, lights.Length);
        Assert.AreSame(Part<RoadScare>().lamp, lights[0]);
        Assert.AreEqual(LightShadows.None, lights[0].shadows);
        Assert.LessOrEqual(lights[0].range, 30f);
    }

    // Hangi noktadan göründüğü ölçülerek seçildi (ScarecrowWatchBuilder); burada duvarın arkasında kalmadığına bakılır
    [Test]
    public void Lamp_StandsByTheBarnDoorFacingTheHouse()
    {
        var road = Part<RoadScare>();
        Vector3 lamp = road.lamp.transform.position;
        Assert.Less(Vector3.Distance(Flat(lamp), Flat(road.barn.door.transform.position)), 14f);
        Vector3 house = All<KeyLock>().Single(k => k.name == "DisKapi_Veranda").transform.position;
        Vector3 d = (Flat(lamp) - Flat(house)).normalized;
        foreach (float back in new[] { 10f, 25f })
        {
            Vector3 eye = lamp - d * back; eye.y = lamp.y - 0.5f;
            bool wall = Physics.Linecast(eye, lamp, out var hit, ~0, QueryTriggerInteraction.Ignore)
                        && !(hit.collider is TerrainCollider) && !hit.transform.IsChildOf(road.transform);
            Assert.IsFalse(wall, "lambanın önünde duvar var: " + (wall ? hit.collider.name : ""));
        }
    }
}
