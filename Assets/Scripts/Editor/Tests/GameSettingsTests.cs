using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public class GameSettingsTests
{
    static readonly string[] FloatKeys = { "Settings.Sensitivity", "Settings.Volume", "Settings.MusicVolume", "Settings.SfxVolume", "Settings.Brightness",
                                           "Settings.Fov", "Settings.HeadBob" };
    static readonly string[] IntKeys = { "Settings.InvertY", "Settings.Fullscreen", "Settings.Subtitles", "Settings.FrameLimit", "Settings.Quality" };
    readonly Dictionary<string, float> savedF = new Dictionary<string, float>();
    readonly Dictionary<string, int> savedI = new Dictionary<string, int>();

    [SetUp]
    public void Save()
    {
        savedF.Clear(); savedI.Clear();
        foreach (var k in FloatKeys) if (PlayerPrefs.HasKey(k)) savedF[k] = PlayerPrefs.GetFloat(k);
        foreach (var k in IntKeys) if (PlayerPrefs.HasKey(k)) savedI[k] = PlayerPrefs.GetInt(k);
        foreach (var k in FloatKeys) PlayerPrefs.DeleteKey(k);
        foreach (var k in IntKeys) PlayerPrefs.DeleteKey(k);
    }

    [TearDown]
    public void Restore()
    {
        foreach (var k in FloatKeys) { if (savedF.TryGetValue(k, out var v)) PlayerPrefs.SetFloat(k, v); else PlayerPrefs.DeleteKey(k); }
        foreach (var k in IntKeys) { if (savedI.TryGetValue(k, out var v)) PlayerPrefs.SetInt(k, v); else PlayerPrefs.DeleteKey(k); }
        GameSettings.ApplyAll();
    }

    [Test]
    public void Defaults_WhenKeysMissing()
    {
        Assert.IsFalse(GameSettings.InvertY);
        Assert.AreEqual(1f, GameSettings.MusicVolume);
        Assert.AreEqual(1f, GameSettings.SfxVolume);
        Assert.AreEqual(0f, GameSettings.Brightness);
        Assert.IsTrue(GameSettings.Fullscreen);
        Assert.IsTrue(GameSettings.Subtitles);
    }

    [Test]
    public void OutOfRangePrefs_AreClampedOnRead()
    {
        PlayerPrefs.SetFloat("Settings.Brightness", 7f);
        PlayerPrefs.SetFloat("Settings.MusicVolume", -1f);
        Assert.AreEqual(1f, GameSettings.Brightness);
        Assert.AreEqual(0f, GameSettings.MusicVolume);
    }

    [Test]
    public void Setters_Clamp()
    {
        GameSettings.SfxVolume = 2f;
        GameSettings.Brightness = -3f;
        Assert.AreEqual(1f, GameSettings.SfxVolume);
        Assert.AreEqual(-1f, GameSettings.Brightness);
    }

    [Test]
    public void PitchDelta_InvertFlipsSign()
    {
        Assert.AreEqual(2f, MouseLook.PitchDelta(1f, 2f, false));
        Assert.AreEqual(-2f, MouseLook.PitchDelta(1f, 2f, true));
    }

    [Test]
    public void ApplyAll_SetsInvertOnExistingMouseLook()
    {
        var go = new GameObject("LookTest");
        try
        {
            var look = go.AddComponent<MouseLook>();
            GameSettings.InvertY = true;
            Assert.IsTrue(look.invertY);
            GameSettings.InvertY = false;
            Assert.IsFalse(look.invertY);
        }
        finally { Object.DestroyImmediate(go); }
    }

    [Test]
    public void Brightness_ZeroHasNoWeight()
    {
        Assert.AreEqual(0f, GameSettings.BrightnessWeight(0f));
        Assert.AreEqual(1f, GameSettings.BrightnessWeight(0.2f));
        Assert.AreEqual(0.4f, GameSettings.BrightnessGamma(1f), 0.0001f);
        Assert.AreEqual(-0.4f, GameSettings.BrightnessGamma(-1f), 0.0001f);
    }

    // ---- 9 Aralık: görüş açısı, kafa sallanması, kare sınırı, bakış sınırı

    [Test]
    public void CameraAndFrameDefaults_WhenKeysMissing()
    {
        Assert.AreEqual(70f, GameSettings.Fov);
        Assert.AreEqual(1f, GameSettings.HeadBob);
        Assert.AreEqual(0, GameSettings.FrameLimit, "varsayılan: dikey eşitleme");
    }

    [Test]
    public void CameraSettings_Clamp()
    {
        GameSettings.Fov = 200f;
        Assert.AreEqual(GameSettings.MaxFov, GameSettings.Fov);
        GameSettings.Fov = 10f;
        Assert.AreEqual(GameSettings.MinFov, GameSettings.Fov);
        GameSettings.HeadBob = 3f;
        Assert.AreEqual(1f, GameSettings.HeadBob);
        PlayerPrefs.SetInt("Settings.FrameLimit", 99);
        Assert.AreEqual(GameSettings.FrameLimitOptions.Length - 1, GameSettings.FrameLimit);
        PlayerPrefs.SetInt("Settings.FrameLimit", -4);
        Assert.AreEqual(0, GameSettings.FrameLimit);
    }

    [Test]
    public void Fov_AppliesToPlayerCamera()
    {
        var go = new GameObject("LookTest");
        try
        {
            go.AddComponent<MouseLook>();
            var cam = new GameObject("Cam").AddComponent<Camera>();
            cam.transform.SetParent(go.transform, false);
            GameSettings.Fov = 85f;
            Assert.AreEqual(85f, cam.fieldOfView);
        }
        finally { Object.DestroyImmediate(go); }
    }

    [Test]
    public void HeadBob_AppliesIntensity()
    {
        var go = new GameObject("BobTest");
        try
        {
            var bob = go.AddComponent<HeadBob>();
            GameSettings.HeadBob = 0.25f;
            Assert.AreEqual(0.25f, bob.intensity);
            GameSettings.HeadBob = 0f;
            Assert.AreEqual(0f, bob.intensity);
        }
        finally { Object.DestroyImmediate(go); }
    }

    [Test]
    public void FrameLimit_MapsToVSyncAndTarget()
    {
        int vs, fps;
        GameSettings.FrameLimitFor(0, out vs, out fps);
        Assert.AreEqual(1, vs); Assert.AreEqual(-1, fps);
        GameSettings.FrameLimitFor(2, out vs, out fps);
        Assert.AreEqual(0, vs); Assert.AreEqual(60, fps);
        GameSettings.FrameLimitFor(GameSettings.FrameLimitOptions.Length - 1, out vs, out fps);
        Assert.AreEqual(0, vs); Assert.AreEqual(-1, fps, "sınırsız");
    }

    [Test]
    public void Quality_DefaultsToHighAndClamps()
    {
        Assert.AreEqual(2, GameSettings.Quality, "varsayılan Yüksek");
        PlayerPrefs.SetInt("Settings.Quality", 9);
        Assert.AreEqual(QualitySettings.names.Length - 1, GameSettings.Quality);
        PlayerPrefs.SetInt("Settings.Quality", -1);
        Assert.AreEqual(0, GameSettings.Quality);
    }

    [Test]
    public void Pitch_ClampedTo85()
    {
        var go = new GameObject("LookTest");
        try
        {
            var look = go.AddComponent<MouseLook>();
            look.Pitch = 120f;
            Assert.AreEqual(85f, look.Pitch);
            look.Pitch = -120f;
            Assert.AreEqual(-85f, look.Pitch);
            Assert.AreEqual(85f, MouseLook.MaxPitch);
        }
        finally { Object.DestroyImmediate(go); }
    }

    [Test]
    public void BrightnessStep_MapsToMinusFiveToFive()
    {
        Assert.AreEqual(-5, GameSettings.BrightnessStep(-1f));
        Assert.AreEqual(0, GameSettings.BrightnessStep(0f));
        Assert.AreEqual(5, GameSettings.BrightnessStep(1f));
        Assert.AreEqual(Mathf.RoundToInt(2.5f), GameSettings.BrightnessStep(0.5f));
    }
}
