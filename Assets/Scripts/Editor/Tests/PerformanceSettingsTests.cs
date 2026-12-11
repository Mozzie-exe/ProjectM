using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

// Performans adımı 1 (8 Aralık, docs/performans-olcumu.md): sis + görüş mesafesi, arazi, gölge kademeleri,
// küçük eşyaların gölgesi
public class PerformanceSettingsTests
{
    const string ScenePath = "Assets/Scenes/SampleScene.unity";
    public const float SmallPropSize = 0.6f;
    Scene scene, prevActive;
    bool openedHere;

    // Sis (RenderSettings) etkin sahneden okunur; test çalıştırıcısı kendi boş sahnesini etkin yapar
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

    T Find<T>() where T : Component
    {
        T c = null;
        foreach (var root in scene.GetRootGameObjects())
            if (!c) c = root.GetComponentInChildren<T>(true);
        Assert.IsNotNull(c, typeof(T).Name + " yok");
        return c;
    }

    [Test]
    public void Fog_EndsWithin200m()
    {
        Assert.AreEqual(ScenePath, SceneManager.GetActiveScene().path, "sis ayarı etkin sahneden okunur");
        Assert.IsTrue(RenderSettings.fog);
        Assert.AreEqual(FogMode.Linear, RenderSettings.fogMode);
        Assert.That(RenderSettings.fogEndDistance, Is.InRange(120f, 200f));
        Assert.That(RenderSettings.fogStartDistance, Is.LessThan(RenderSettings.fogEndDistance));
    }

    [Test]
    public void PlayerCamera_FarClipJustBeyondFog()
    {
        var cam = Find<MouseLook>().GetComponentInChildren<Camera>(true);
        Assert.That(cam.farClipPlane, Is.GreaterThanOrEqualTo(RenderSettings.fogEndDistance), "sisten önce kesilirse nesneler birden kaybolur");
        Assert.That(cam.farClipPlane, Is.LessThanOrEqualTo(300f));
    }

    [Test]
    public void Terrains_InstancedWithShortDistances()
    {
        int n = 0;
        foreach (var root in scene.GetRootGameObjects())
            foreach (var t in root.GetComponentsInChildren<Terrain>(true))
            {
                n++;
                // Custom/TerrainRandomRotate toplu çizimi desteklemiyor: açılınca zemin dokusuz/siyah çiziliyor
                bool urpShader = t.materialTemplate && t.materialTemplate.shader.name.StartsWith("Universal Render Pipeline/Terrain");
                Assert.AreEqual(urpShader, t.drawInstanced, t.name + " toplu çizim (yalnızca URP arazi gölgelendiricisinde)");
                Assert.That(t.treeDistance, Is.LessThanOrEqualTo(300f), t.name + " ağaç mesafesi");
                Assert.That(t.detailObjectDistance, Is.LessThanOrEqualTo(80f), t.name + " çimen mesafesi");
            }
        Assert.That(n, Is.GreaterThan(0));
    }

    [Test]
    public void PcQuality_TwoShadowCascades()
    {
        var rp = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>("Assets/Settings/PC_RPAsset.asset");
        Assert.IsNotNull(rp);
        Assert.AreEqual(2, rp.shadowCascadeCount);
    }

    [Test]
    public void SmallProps_DoNotCastShadows()
    {
        var bad = new System.Text.StringBuilder();
        int count = 0;
        foreach (var root in scene.GetRootGameObjects())
            foreach (var r in root.GetComponentsInChildren<MeshRenderer>(false))
            {
                if (!r.enabled || r.shadowCastingMode == ShadowCastingMode.Off) continue;
                if (!IsSmallProp(r)) continue;
                if (++count <= 5) bad.Append(r.name + " ");
            }
        Assert.AreEqual(0, count, "gölge düşüren küçük eşyalar: " + bad);
    }

    // ---- Adım 3 (9 Aralık): P2 ışık gölgeleri, A4 kalite seviyeleri

    // Kavşaktaki lambalar çiftlikten ~100 m uzakta, sisin içinde; gölgeleri kapalı (ışık ve titreme duruyor)
    [Test]
    public void StreetLamps_CastNoShadows()
    {
        int lamps = 0, bad = 0;
        foreach (var root in scene.GetRootGameObjects())
        {
            if (root.name != "StreetLamps") continue;
            foreach (var l in root.GetComponentsInChildren<Light>(true))
            {
                lamps++;
                if (l.shadows != LightShadows.None) bad++;
            }
        }
        Assert.That(lamps, Is.GreaterThan(0));
        Assert.AreEqual(0, bad, "gölgeli sokak lambası");
    }

    static UniversalRenderPipelineAsset LevelAsset(int i) => (UniversalRenderPipelineAsset)QualitySettings.GetRenderPipelineAssetAt(i);

    static bool HasActiveSsao(UniversalRenderPipelineAsset rp)
    {
        var list = new SerializedObject(rp).FindProperty("m_RendererDataList");
        var rd = (ScriptableRendererData)list.GetArrayElementAtIndex(0).objectReferenceValue;
        foreach (var f in rd.rendererFeatures)
            if (f && f.isActive && f.GetType().Name == "ScreenSpaceAmbientOcclusion") return true;
        return false;
    }

    [Test]
    public void QualityLevels_AreLowMediumHigh()
    {
        CollectionAssert.AreEqual(new[] { "Low", "Medium", "High" }, QualitySettings.names);
        Assert.AreSame(AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>("Assets/Settings/PC_RPAsset.asset"), LevelAsset(2), "Yüksek = önceki PC");
    }

    [Test]
    public void QualityLow_IsCheapest()
    {
        var rp = LevelAsset(0);
        Assert.AreEqual(0.8f, rp.renderScale, 1e-4f);
        Assert.IsFalse(HasActiveSsao(rp));
        Assert.AreEqual(1, rp.shadowCascadeCount);
        Assert.AreEqual(1024, rp.mainLightShadowmapResolution);
        Assert.IsFalse(rp.supportsAdditionalLightShadows);
    }

    [Test]
    public void QualityMedium_NoSsaoSmallerLampShadows()
    {
        var rp = LevelAsset(1);
        Assert.AreEqual(1f, rp.renderScale, 1e-4f);
        Assert.IsFalse(HasActiveSsao(rp));
        Assert.AreEqual(2, rp.shadowCascadeCount);
        Assert.AreEqual(2048, rp.mainLightShadowmapResolution);
        Assert.IsTrue(rp.supportsAdditionalLightShadows);
        Assert.AreEqual(1024, rp.additionalLightsShadowmapResolution);
    }

    [Test]
    public void QualityHigh_KeepsSsao()
    {
        Assert.IsTrue(HasActiveSsao(LevelAsset(2)));
    }

    [Test]
    public void Standalone_DefaultsToHigh()
    {
        var qs = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/QualitySettings.asset")[0]);
        var map = qs.FindProperty("m_PerPlatformDefaultQuality");
        int found = -1;
        for (int i = 0; i < map.arraySize; i++)
        {
            var e = map.GetArrayElementAtIndex(i);
            if (e.FindPropertyRelative("first").stringValue == "Standalone") found = e.FindPropertyRelative("second").intValue;
        }
        Assert.AreEqual(2, found);
    }

    // 9 Aralık: kulübedeki fenerin 30 bin üçgenlik ağ çarpıştırıcısı CharacterController.Move'u kare başına ~6 ms uzatıyordu
    public const float SmallColliderSize = 2f;
    public const int HeavyColliderTris = 2000;

    [Test]
    public void SmallProps_HaveNoHeavyMeshColliders()
    {
        var bad = new System.Text.StringBuilder();
        int count = 0;
        foreach (var root in scene.GetRootGameObjects())
            foreach (var mc in root.GetComponentsInChildren<MeshCollider>(false))
            {
                if (!mc.enabled || mc.convex || mc.isTrigger || !mc.sharedMesh) continue;
                var s = mc.bounds.size;
                if (Mathf.Max(s.x, Mathf.Max(s.y, s.z)) >= SmallColliderSize) continue;
                if (mc.sharedMesh.triangles.Length / 3 < HeavyColliderTris) continue;
                if (++count <= 5) bad.Append(mc.name + " ");
            }
        Assert.AreEqual(0, count, "ağır ağ çarpıştırıcılı küçük eşyalar: " + bad);
    }

    // Oyuncunun elleri/eşyaları ve sinematik objeleri hariç
    public static bool IsSmallProp(Renderer r)
    {
        if (r.GetComponentInParent<PlayerMovement>(true) || r.GetComponentInParent<IntroCinematic>(true) || r.GetComponentInParent<EndCinematic>(true))
            return false;
        var s = r.bounds.size;
        return Mathf.Max(s.x, Mathf.Max(s.y, s.z)) < SmallPropSize;
    }
}
