using NUnit.Framework;
using UnityEngine;

public class HeldArmTests
{
    static readonly Vector3 CamPos = new Vector3(5f, 12f, -3f);

    static ArmRig.Pose Solve(HeldArm.Grip g, Quaternion cam, Vector3 hold, Vector3 euler) =>
        HeldArm.Solve(g, CamPos + cam * hold, cam * Quaternion.Euler(euler), CamPos, cam);

    static ArmRig.Pose Flash(Quaternion cam) => Solve(HeldArm.Grip.Flashlight, cam, new Vector3(0.22f, -0.2f, 0.55f), new Vector3(-2f, -4f, 0f));
    static ArmRig.Pose Lighter(Quaternion cam) => Solve(HeldArm.Grip.Lighter, cam, new Vector3(0.22f, -0.24f, 0.6f), new Vector3(-6f, 30f, -10f));

    [Test]
    public void Flashlight_LiesInTheGrip_LensAtLittleFinger()
    {
        var p = Flash(Quaternion.identity);
        Vector3 axis = Quaternion.Euler(-2f, -4f, 0f) * Vector3.forward;
        Assert.Less(Vector3.Angle(p.hand * Vector3.down, axis), 28f, "fener avuçta fazla çapraz");
        Vector3 grip = p.handPos + p.hand * new Vector3(-0.018f, 0f, -0.032f);
        Vector3 item = CamPos + new Vector3(0.22f, -0.2f, 0.55f);
        Assert.Greater((p.hand * Vector3.right).x, 0.7f, "avuç sola bakmalı");
        Assert.Less(Vector3.Cross(grip - item, axis).magnitude, 0.001f, "fener avucun ekseninde değil");
    }

    [Test]
    public void Arm_KeepsBoneLengths_AndWristIsNatural_AtEveryLookAngle()
    {
        foreach (float pitch in new[] { -80f, -30f, 0f, 45f, 80f })
            foreach (bool flash in new[] { true, false })
            {
                var cam = Quaternion.Euler(pitch, 130f, 0f);
                var p = flash ? Flash(cam) : Lighter(cam);
                string id = (flash ? "fener " : "çakmak ") + pitch;
                Vector3 wrist = p.handPos + p.hand * ArmRig.WristLocal(false);
                Assert.AreEqual(ArmRig.ForeLen, (wrist - p.elbow).magnitude, 0.001f, id + " ön kol");
                Assert.AreEqual(ArmRig.UpperLen, (p.elbow - p.shoulder).magnitude, 0.01f, id + " üst kol");
                Assert.Less(Vector3.Angle(p.fore * Vector3.forward, p.hand * Vector3.forward), 45f, id + " bilek fazla bükük");
            }
    }

    [Test]
    public void PlayerArmPrefab_HasAllParts_WithoutColliders()
    {
        var prefab = Resources.Load<GameObject>(HeldArm.ResourcePath);
        Assert.IsNotNull(prefab, "Tools > Level > Refresh Arms çalıştırılmalı");
        foreach (var n in new[] { "Upper", "Fore", "Fore/Wrist", "Fener", "Cakmak" })
            Assert.IsNotNull(prefab.transform.Find(n), n);
        foreach (var mf in prefab.GetComponentsInChildren<MeshFilter>(true)) Assert.IsNotNull(mf.sharedMesh, mf.name);
        Assert.IsEmpty(prefab.GetComponentsInChildren<Collider>(true));
    }
}
