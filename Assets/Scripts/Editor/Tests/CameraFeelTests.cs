using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

// Kameranın hissi (11 Aralık, K1/K4): koşarken görüş açısı genişler, ani olaylarda kısa sarsıntı.
// K3 (yana yürürken yatma) denendi ve kaldırıldı.
public class CameraFeelTests
{
    const float Eps = 1e-4f;

    // ---- K1: koşarken görüş açısı
    [Test]
    public void TargetFov_Walking_IsBase()
    {
        Assert.AreEqual(70f, CameraFeelMath.TargetFov(70f, false, 1f), Eps);
    }

    [Test]
    public void TargetFov_Sprinting_AddsKick()
    {
        // Gerilim oyunu: hız hissi versin ama güç hissi vermesin (5° denendi, fazla bulundu)
        Assert.AreEqual(2.5f, CameraFeelMath.SprintFovKick, Eps);
        Assert.AreEqual(72.5f, CameraFeelMath.TargetFov(70f, true, 1f), Eps);
    }

    [Test]
    public void TargetFov_ScaledByHeadBobSetting()
    {
        Assert.AreEqual(70f, CameraFeelMath.TargetFov(70f, true, 0f), Eps);
        Assert.AreEqual(71.25f, CameraFeelMath.TargetFov(70f, true, 0.5f), Eps);
    }

    // ---- K3 kaldırıldı (11 Aralık): kullanıcı oynayınca yana yatmayı beğenmedi; geri gelmesin
    [Test]
    public void StrafeTilt_Removed()
    {
        Assert.IsNull(typeof(CameraFeelMath).GetMethod("TargetRoll"), "Yana yatma kaldırıldı");
        Assert.IsNull(typeof(CameraFeelMath).GetField("MaxStrafeTilt"), "Yana yatma kaldırıldı");
    }

    // ---- K4: sarsıntı
    [Test]
    public void ShakeEnvelope_FadesToZero()
    {
        Assert.AreEqual(1f, CameraFeelMath.ShakeEnvelope(0f, 0.5f), Eps);
        Assert.AreEqual(0.25f, CameraFeelMath.ShakeEnvelope(0.25f, 0.5f), Eps);
        Assert.AreEqual(0f, CameraFeelMath.ShakeEnvelope(0.5f, 0.5f), Eps);
        Assert.AreEqual(0f, CameraFeelMath.ShakeEnvelope(2f, 0.5f), Eps);
        Assert.AreEqual(0f, CameraFeelMath.ShakeEnvelope(0f, 0f), Eps);
    }

    [Test]
    public void ShakeAngles_StayWithinAmplitude()
    {
        for (float t = 0f; t < 3f; t += 0.037f)
        {
            Vector3 a = CameraFeelMath.ShakeAngles(t, 2f);
            Assert.LessOrEqual(Mathf.Abs(a.x), 2f + Eps);
            Assert.LessOrEqual(Mathf.Abs(a.y), 2f + Eps);
            Assert.LessOrEqual(Mathf.Abs(a.z), 2f + Eps);
        }
        Assert.AreEqual(Vector3.zero, CameraFeelMath.ShakeAngles(1.3f, 0f));
    }

    [Test]
    public void ShakeState_WeakShakeDoesNotCutStrongOne()
    {
        var s = new CameraFeelMath.ShakeState();
        Assert.AreEqual(0f, s.Amplitude(0f), Eps);
        s.Add(2f, 1f, 0f);
        s.Add(0.5f, 0.2f, 0.1f);
        Assert.AreEqual(2f * CameraFeelMath.ShakeEnvelope(0.1f, 1f), s.Amplitude(0.1f), Eps);
        s.Add(3f, 0.5f, 0.2f);          // daha güçlüsü gelince o geçer
        Assert.AreEqual(3f, s.Amplitude(0.2f), Eps);
        Assert.AreEqual(0f, s.Amplitude(0.8f), Eps);
    }

    // Ahırda yalnızca korkuluk belirirken sarsılır; balya düşüşleri sarsmaz (sarsıntı az olunca etkili)
    [Test]
    public void BarnShake_OnlyStinger()
    {
        Assert.Greater(CameraFeelMath.StingerShake, 0f);
        Assert.LessOrEqual(CameraFeelMath.StingerShake, 3f);   // mide bulandırmasın
        string src = System.IO.File.ReadAllText("Assets/Scripts/Cinematic/BarnScare.cs");
        int calls = System.Text.RegularExpressions.Regex.Matches(src, @"CameraFeel\.Shake\(").Count;
        Assert.AreEqual(1, calls, "BarnScare'de tek sarsıntı olmalı (korkuluk vurgusu)");
        StringAssert.Contains("CameraFeel.Shake(CameraFeelMath.StingerShake", src);
    }

    // ---- Sahne ve prefab: oyuncu kamerasında bileşen var
    const string ScenePath = "Assets/Scenes/SampleScene.unity";
    const string PrefabPath = "Assets/Prefabs/Player.prefab";

    static void AssertHasFeel(GameObject root, string where)
    {
        var look = root.GetComponentInChildren<MouseLook>(true);
        Assert.IsNotNull(look, where + ": MouseLook yok");
        var cam = look.GetComponentInChildren<Camera>(true);
        Assert.IsNotNull(cam, where + ": oyuncu kamerası yok");
        Assert.IsNotNull(cam.GetComponent<CameraFeel>(), where + ": oyuncu kamerasında CameraFeel yok");
    }

    [Test]
    public void Scene_PlayerCameraHasCameraFeel()
    {
        var scene = SceneManager.GetSceneByPath(ScenePath);
        bool openedHere = !scene.isLoaded;
        if (openedHere) scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Additive);
        try
        {
            GameObject player = null;
            foreach (var r in scene.GetRootGameObjects())
                if (!player && r.GetComponentInChildren<MouseLook>(true)) player = r;
            Assert.IsNotNull(player, "Sahnede oyuncu yok");
            AssertHasFeel(player, "Sahne");
        }
        finally { if (openedHere) EditorSceneManager.CloseScene(scene, true); }
    }

    [Test]
    public void Prefab_PlayerCameraHasCameraFeel()
    {
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath);
        Assert.IsNotNull(prefab, "Player prefab yok");
        AssertHasFeel(prefab, "Prefab");
    }
}
