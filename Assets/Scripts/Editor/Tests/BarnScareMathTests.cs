using NUnit.Framework;
using UnityEngine;

public class BarnScareMathTests
{
    [Test]
    public void BaleThuds_DoNotClipWhenStacked()
    {
        // Üç balya 0.12 sn arayla düşme seslerini (Resources/Barn) çalar; en yüksek tepeler üst üste binse de 1'i geçmesin
        var clips = Resources.LoadAll<AudioClip>("Barn");
        Assert.IsNotEmpty(clips, "Resources/Barn boş");
        float peak = 0f;
        foreach (var clip in clips)
        {
            var data = new float[clip.samples * clip.channels];
            clip.GetData(data, 0);
            foreach (var s in data) peak = Mathf.Max(peak, Mathf.Abs(s));
        }

        float sum = 0f;
        for (int i = 0; i < 3; i++) sum += BarnScareMath.BaleThudVolume(i) * peak;
        Assert.LessOrEqual(sum, 1f);
        // Sıra korunur: ilk balya en yüksek
        Assert.Greater(BarnScareMath.BaleThudVolume(0), BarnScareMath.BaleThudVolume(2));
    }

    [Test]
    public void Whisper_AfterHeartbeatBeforeRelease()
    {
        Assert.Greater(BarnScareMath.T_Whisper, BarnScareMath.T_Heart);
        Assert.Less(BarnScareMath.T_Whisper, BarnScareMath.T_Release);
    }

    [Test]
    public void Barn_HasNoGaspField()
    {
        // Şaşırma nefesi kalktı; yerine Wayne'in fısıltısı
        Assert.IsNull(typeof(BarnScare).GetField("gasp"));
        Assert.IsNotNull(typeof(BarnScare).GetField("whisper"));
    }

    [Test]
    public void LookWeight_ZeroBeforePull()
    {
        Assert.AreEqual(0f, BarnScareMath.LookWeight(0.2f), 1e-4f);
    }

    [Test]
    public void LookWeight_FullAfterPullUntilRelease()
    {
        Assert.AreEqual(1f, BarnScareMath.LookWeight(0.9f), 1e-4f);
        Assert.AreEqual(1f, BarnScareMath.LookWeight(2.0f), 1e-4f);
        float mid = BarnScareMath.LookWeight(0.6f);
        Assert.Greater(mid, 0f);
        Assert.Less(mid, 1f);
    }

    [Test]
    public void LookWeight_ZeroAfterRelease()
    {
        Assert.AreEqual(1f, BarnScareMath.LookWeight(3.3f), 1e-4f);   // korkuluk için bakış uzadı (8 Aralık: 4.2'ye)
        Assert.AreEqual(0f, BarnScareMath.LookWeight(4.3f), 1e-4f);
    }

    // Korkuluk ekranda en az 2 sn kalmalı (eskiden 1.3 sn, oyuncu ne gördüğünü anlamadan bitiyordu)
    [Test]
    public void Release_ScarecrowHeldAtLeast2s()
    {
        Assert.GreaterOrEqual(BarnScareMath.T_Release - (BarnScareMath.T_CrowShift + BarnScareMath.CrowShiftDuration), 2f);
    }

    // Vurgu sesi korkuluk belirirken: balyalar düşmeye başladıktan sonra, kamera korkuluğa kaymadan önce
    [Test]
    public void Stinger_WithScarecrowReveal()
    {
        Assert.GreaterOrEqual(BarnScareMath.T_Stinger, BarnScareMath.T_Bales);
        Assert.LessOrEqual(BarnScareMath.T_Stinger, BarnScareMath.T_CrowShift);
    }

    // Bekleyiş uğultusu: ahırda kaldıkça yükselir, sessizlik başlayınca kesilir
    [Test]
    public void DroneGain_RisesThroughBuildup_CutsAtSilence()
    {
        Assert.AreEqual(0f, BarnScareMath.DroneGain(0f, false), 1e-4f);
        Assert.AreEqual(BarnScareMath.DroneMax, BarnScareMath.DroneGain(BarnBuildup.MinBuildup, false), 1e-4f);
        float mid = BarnScareMath.DroneGain(BarnBuildup.MinBuildup * 0.5f, false);
        Assert.Greater(mid, 0f);
        Assert.Less(mid, BarnScareMath.DroneMax);
        Assert.AreEqual(0f, BarnScareMath.DroneGain(BarnBuildup.MinBuildup, true), 1e-4f);
    }

    // Kalp atışı: sessizlikte kısık başlar, balyalar düşünce tam, bırakıldıktan sonra söner
    [Test]
    public void HeartGain_QuietInSilence_FullAtScare_FadesAfterRelease()
    {
        Assert.AreEqual(0f, BarnScareMath.HeartGain(false, -1f), 1e-4f);
        Assert.AreEqual(BarnScareMath.HeartQuiet, BarnScareMath.HeartGain(true, -1f), 1e-4f);
        Assert.AreEqual(BarnScareMath.HeartQuiet, BarnScareMath.HeartGain(true, 0.5f), 1e-4f);
        Assert.AreEqual(1f, BarnScareMath.HeartGain(true, BarnScareMath.T_Bales + 0.1f), 1e-4f);
        float end = BarnScareMath.T_Release + BarnScareMath.HeartHold;
        Assert.AreEqual(1f, BarnScareMath.HeartGain(true, end), 1e-4f);
        Assert.AreEqual(0.5f, BarnScareMath.HeartGain(true, end + BarnScareMath.HeartFade * 0.5f), 1e-4f);
        Assert.AreEqual(0f, BarnScareMath.HeartGain(true, end + BarnScareMath.HeartFade), 1e-4f);
    }

    // Bir adım öbeği, sıradaki öbek gelmeden biter (öbekler üst üste binmesin)
    [Test]
    public void LoftStepCluster_FitsBeforeNextCluster()
    {
        Assert.Less((BarnScareMath.LoftStepCount - 1) * BarnScareMath.LoftStepGap, BarnBuildup.StepCooldown);
    }

    [Test]
    public void CrowWeight_Ramp()
    {
        Assert.AreEqual(0f, BarnScareMath.CrowWeight(1.3f), 1e-4f);
        Assert.AreEqual(1f, BarnScareMath.CrowWeight(1.9f), 1e-4f);
        Assert.AreEqual(1f, BarnScareMath.CrowWeight(2.5f), 1e-4f);
        Assert.AreEqual(1f, BarnScareMath.CrowWeight(3.3f), 1e-4f);
        Assert.AreEqual(0f, BarnScareMath.CrowWeight(4.3f), 1e-4f);
        float mid = BarnScareMath.CrowWeight(1.65f);
        Assert.Greater(mid, 0f);
        Assert.Less(mid, 1f);
    }

    [Test]
    public void ShouldVanish_LookingAway_True_LookingAt_False_LeftBarn_True()
    {
        Assert.IsFalse(BarnScareMath.ShouldVanish(5f, 40f, false, true));
        Assert.IsTrue(BarnScareMath.ShouldVanish(60f, 40f, false, true));
        Assert.IsTrue(BarnScareMath.ShouldVanish(5f, 40f, true, true));
        Assert.IsTrue(BarnScareMath.ShouldVanish(5f, 40f, false, false));
    }

    [Test]
    public void AfterCreakDue_InOrder()
    {
        Assert.IsFalse(BarnScareMath.AfterCreakDue(7.9f, 0));
        Assert.IsTrue(BarnScareMath.AfterCreakDue(8f, 0));
        Assert.IsFalse(BarnScareMath.AfterCreakDue(8f, 1));
        Assert.IsTrue(BarnScareMath.AfterCreakDue(17f, 1));
        Assert.IsFalse(BarnScareMath.AfterCreakDue(30f, 3));
    }

    [Test]
    public void StepsPoint_ProjectsAndClamps()
    {
        var a = new Vector3(0f, 15f, 0f);
        var b = new Vector3(-10f, 15f, 0f);
        var inward = new Vector3(-1f, 0f, 0f);
        var p = BarnScareMath.StepsPoint(new Vector3(-2f, 10f, 5f), a, b, inward, 3f);
        Assert.AreEqual(-5f, p.x, 1e-4f); Assert.AreEqual(15f, p.y, 1e-4f); Assert.AreEqual(0f, p.z, 1e-4f);
        var q = BarnScareMath.StepsPoint(new Vector3(-9f, 10f, 0f), a, b, inward, 3f);
        Assert.AreEqual(-10f, q.x, 1e-4f); Assert.AreEqual(15f, q.y, 1e-4f);
    }

    [Test]
    public void SlideOffset_Clamped()
    {
        Assert.AreEqual(0f, BarnScareMath.SlideOffset(-1f, 1.2f, 2.5f), 1e-4f);
        Assert.AreEqual(0f, BarnScareMath.SlideOffset(0f, 1.2f, 2.5f), 1e-4f);
        Assert.AreEqual(2.5f, BarnScareMath.SlideOffset(1.2f, 1.2f, 2.5f), 1e-4f);
        Assert.AreEqual(2.5f, BarnScareMath.SlideOffset(5f, 1.2f, 2.5f), 1e-4f);
    }

    [Test]
    public void TipAngle_ZeroToNinety()
    {
        Assert.AreEqual(0f, BarnScareMath.TipAngle(0f), 1e-4f);
        Assert.AreEqual(90f, BarnScareMath.TipAngle(0.35f), 1e-4f);
        Assert.AreEqual(90f, BarnScareMath.TipAngle(1f), 1e-4f);
    }

    [Test]
    public void FallDrop_ClampsAtHeight()
    {
        Assert.AreEqual(0f, BarnScareMath.FallDrop(0.1f, 4.8f), 1e-4f);
        Assert.AreEqual(1.226f, BarnScareMath.FallDrop(0.675f, 4.8f), 1e-3f);
        Assert.AreEqual(4.8f, BarnScareMath.FallDrop(10f, 4.8f), 1e-4f);
    }

    [Test]
    public void CanTrigger_OnlyOpenAndNotFired()
    {
        Assert.IsTrue(BarnScareMath.CanTrigger(true, false));
        Assert.IsFalse(BarnScareMath.CanTrigger(false, false));
        Assert.IsFalse(BarnScareMath.CanTrigger(true, true));
    }

    [Test]
    public void MouseLookPitch_Clamps()
    {
        var go = new GameObject("MouseLookTest");
        try
        {
            var look = go.AddComponent<MouseLook>();
            look.Pitch = 120f;
            Assert.AreEqual(MouseLook.MaxPitch, look.Pitch, 1e-4f);
            look.Pitch = -30f;
            Assert.AreEqual(-30f, look.Pitch, 1e-4f);
        }
        finally { Object.DestroyImmediate(go); }
    }
}
