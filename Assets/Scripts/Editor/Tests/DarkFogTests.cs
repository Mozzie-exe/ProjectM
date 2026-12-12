using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

// Koyu sis (11 Aralık, docs/superpowers/specs/2026-12-11-koyu-sis-design.md): açık gri sis uzak binaları parlatıyor,
// fener işe yaramıyordu. Sis koyu ve yakından başlar; uzak lambalar görünsün diye erken kapanmaz; ay kısık ama
// siluetler kalır.
public class DarkFogTests
{
    const string ScenePath = "Assets/Scenes/SampleScene.unity";
    Scene scene, prevActive;
    bool openedHere;

    // Sis (RenderSettings) etkin sahneden okunur
    [OneTimeSetUp]
    public void OpenScene()
    {
        scene = SceneManager.GetSceneByPath(ScenePath);
        openedHere = !scene.isLoaded;
        if (openedHere) scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Additive);
        prevActive = SceneManager.GetActiveScene();
        SceneManager.SetActiveScene(scene);
    }

    [OneTimeTearDown]
    public void CloseScene()
    {
        if (prevActive.IsValid() && prevActive.isLoaded) SceneManager.SetActiveScene(prevActive);
        if (openedHere) EditorSceneManager.CloseScene(scene, true);
    }

    [Test]
    public void Fog_IsDarkNightBlue()
    {
        Color c = RenderSettings.fogColor;
        Assert.LessOrEqual(Mathf.Max(c.r, Mathf.Max(c.g, c.b)), 0.1f, "açık sis uzak binaları parlatır");
        Assert.GreaterOrEqual(c.b, c.r, "gece mavisi");
    }

    [Test]
    public void Fog_StartsNear()
    {
        Assert.LessOrEqual(RenderSettings.fogStartDistance, 20f);
    }

    [Test]
    public void Fog_EndKeepsLightsVisible()
    {
        // Yakın kapanırsa uzaktaki pencereler ve lambalar da kaybolur, oyuncu yön bulamaz
        Assert.GreaterOrEqual(RenderSettings.fogEndDistance, 140f);
    }

    [Test]
    public void Moon_DimmedButSilhouettesStay()
    {
        Light moon = null;
        int count = 0;
        foreach (var root in scene.GetRootGameObjects())
            foreach (var l in root.GetComponentsInChildren<Light>(true))
                if (l.type == LightType.Directional) { moon = l; count++; }
        Assert.AreEqual(1, count, "tek yönlü ışık (ay) bekleniyor");
        Assert.That(moon.intensity, Is.InRange(0.8f, 1.5f));
    }
}
