using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

// 8 Aralık: disableDuringCinematic'te silinmiş bir HeadBob'a kopuk bağlantı kalınca IntroCinematic.Awake hata attı,
// menüyü bekleme satırına ulaşılmadı ve Timeline menünün arkasında oyunla birlikte oynamaya başladı
public class IntroCinematicSceneTests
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
    }

    [OneTimeTearDown]
    public void CloseScene()
    {
        if (openedHere) EditorSceneManager.CloseScene(scene, true);
    }

    IntroCinematic Intro()
    {
        IntroCinematic ic = null;
        foreach (var root in scene.GetRootGameObjects())
            if (!ic) ic = root.GetComponentInChildren<IntroCinematic>(true);
        Assert.IsNotNull(ic, "Sahnede IntroCinematic yok");
        return ic;
    }

    [Test]
    public void Scene_DisableList_HasNoMissingEntries()
    {
        var list = Intro().disableDuringCinematic;
        for (int i = 0; i < list.Length; i++)
            Assert.IsTrue(list[i] != null, "disableDuringCinematic[" + i + "] kopuk");
    }

    [Test]
    public void Scene_IntroWaitsForMenu()
    {
        var so = new SerializedObject(Intro());
        Assert.IsTrue(so.FindProperty("waitForMenu").boolValue);
    }

    [Test]
    public void DisableAll_SkipsMissingEntries_AndRestoreAllPutsStateBack()
    {
        var go = new GameObject("t");
        try
        {
            var a = go.AddComponent<AudioSource>();
            var b = go.AddComponent<AudioListener>();
            b.enabled = false;
            var list = new Behaviour[] { a, null, b };

            bool[] was = null;
            Assert.DoesNotThrow(() => was = IntroCinematic.DisableAll(list));
            Assert.IsFalse(a.enabled);
            Assert.IsFalse(b.enabled);

            Assert.DoesNotThrow(() => IntroCinematic.RestoreAll(list, was));
            Assert.IsTrue(a.enabled);
            Assert.IsFalse(b.enabled);
        }
        finally { Object.DestroyImmediate(go); }
    }
}
