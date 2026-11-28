using NUnit.Framework;
using UnityEditor;
using UnityEngine;

public class ArmMeshesTests
{
    const string Fbx = "Assets/Models/IntroCinematic/IC_Arms.fbx";

    static Mesh Src(string child) =>
        AssetDatabase.LoadAssetAtPath<GameObject>(Fbx).transform.Find(child).GetComponent<MeshFilter>().sharedMesh;

    // Mesh çocuğu kemikte Y'de 180° dönük: kemik z = -mesh z
    static float MinBoneZ(Mesh m) { float r = float.MaxValue; foreach (var v in m.vertices) r = Mathf.Min(r, -v.z); return r; }
    static float MaxBoneZ(Mesh m) { float r = float.MinValue; foreach (var v in m.vertices) r = Mathf.Max(r, -v.z); return r; }

    [Test]
    public void ClampBoneZ_PullsOutsideVerticesOntoLimits_KeepsCrossSection()
    {
        var m = new Mesh
        {
            vertices = new[] { new Vector3(0.1f, 0.2f, 0.5f), new Vector3(0.3f, -0.1f, 0.1f), new Vector3(-0.2f, 0f, -0.2f), new Vector3(0f, 0.4f, -0.4f) },
            triangles = new[] { 0, 1, 2, 0, 2, 3 }
        };
        var c = ArmMeshes.ClampBoneZ(m, -0.3f, 0.3f);
        var v = c.vertices;
        float[] want = { -0.3f, -0.1f, 0.2f, 0.3f };   // kemik z
        for (int i = 0; i < 4; i++)
        {
            Assert.AreEqual(want[i], -v[i].z, 1e-5f, "z " + i);
            Assert.AreEqual(m.vertices[i].x, v[i].x, 1e-6f);
            Assert.AreEqual(m.vertices[i].y, v[i].y, 1e-6f);
        }
        Assert.AreEqual(6, c.triangles.Length);
        Object.DestroyImmediate(m); Object.DestroyImmediate(c);
    }

    [Test]
    public void Trim_ForearmEndsAtWrist_HandStubStaysShort()
    {
        var fore = ArmMeshes.Trim("Forearm", Src("Forearm"));
        Assert.Greater(MaxBoneZ(Src("Forearm")), ArmRig.ForeLen + 0.02f, "kaynak kolluk zaten bilekte bitiyor");
        Assert.LessOrEqual(MaxBoneZ(fore), ArmRig.ForeLen + 1e-4f, "kolluk bilekten taşıyor");

        foreach (var side in new[] { "L", "R" })
        {
            var hand = ArmMeshes.Trim("Hand_" + side + "_Grip", Src("Hand_" + side + "_Grip"));
            float wristZ = ArmRig.WristLocal(side == "L").z;
            Assert.GreaterOrEqual(MinBoneZ(hand), wristZ - ArmMeshes.HandBack - 1e-4f, "el bilekten geriye fazla uzanıyor: " + side);
            Object.DestroyImmediate(hand);
        }
        Assert.AreSame(Src("UpperArm"), ArmMeshes.Trim("UpperArm", Src("UpperArm")), "üst kol değişmemeli");
        Object.DestroyImmediate(fore);
    }

    [Test]
    public void AddWristJoint_SitsAtForearmTip_WithSkinAndNoCollider()
    {
        var fore = new GameObject("ForeL");
        var skin = new Material(Shader.Find("Universal Render Pipeline/Lit"));
        try
        {
            var j = ArmMeshes.AddWristJoint(fore.transform, skin);
            Assert.AreSame(fore.transform, j.transform.parent);
            Assert.AreEqual(0f, (j.transform.localPosition - new Vector3(0f, 0f, ArmRig.ForeLen)).magnitude, 1e-5f);
            Assert.IsNull(j.GetComponent<Collider>());
            Assert.AreSame(skin, j.GetComponent<MeshRenderer>().sharedMaterial);
            Assert.IsNotNull(j.GetComponent<MeshFilter>().sharedMesh);
        }
        finally { Object.DestroyImmediate(fore); Object.DestroyImmediate(skin); }
    }
}
