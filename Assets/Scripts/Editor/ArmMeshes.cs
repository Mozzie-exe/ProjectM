using System.IO;
using UnityEditor;
using UnityEngine;

// Sinematik kol modelleri (IC_Arms.fbx) bilekte üst üste biniyor: kolluk bilekten ~4.6 cm ileri,
// el bilekten ~5.3 cm geri uzanıyor. Düzken birbirinin içinde saklı; bilek bükülünce kolluğun ucu avuçtan,
// elin arkası kolluktan dışarı çıkıyordu. Burada ikisi bilekte kırpılır, aradaki boşluğu ön kolun ucundaki
// küçük bir deri yuvarlağı (bilek) kapatır. Yuvarlak dönmeye karşı simetrik olduğu için ayrıca anime edilmez.
public static class ArmMeshes
{
    public const float HandBack = 0.012f;                              // el bilekten bu kadar geri uzanır (kolluğa girsin)
    static readonly Vector3 JointSize = new Vector3(0.052f, 0.070f, 0.060f);   // çap: avuç yönü ince, başparmak yönü geniş
    const string AssetPath = "Assets/Models/IntroCinematic/IC_ArmsTrimmed.asset";

    // Kemik yerelinde z'yi [minZ, maxZ] aralığına çeker. Mesh çocuğu kemikte Y'de 180° dönük: kemik z = -mesh z.
    public static Mesh ClampBoneZ(Mesh src, float minZ, float maxZ)
    {
        var m = Object.Instantiate(src);
        var v = m.vertices;
        for (int i = 0; i < v.Length; i++) v[i].z = -Mathf.Clamp(-v[i].z, minZ, maxZ);
        m.vertices = v;
        m.RecalculateBounds();
        return m;
    }

    // Kolluk bilekte biter, el bileğin hemen arkasında; diğer parçalar olduğu gibi kalır.
    public static Mesh Trim(string child, Mesh src)
    {
        if (child == "Forearm") return ClampBoneZ(src, float.NegativeInfinity, ArmRig.ForeLen);
        if (child.StartsWith("Hand_"))
            return ClampBoneZ(src, ArmRig.WristLocal(child.StartsWith("Hand_L")).z - HandBack, float.PositiveInfinity);
        return src;
    }

    // Kırpılmış mesh'i tek bir asset içinde saklar (sahne yeniden kurulunca aynı referans korunur).
    public static Mesh Trimmed(string child, Mesh src)
    {
        var built = Trim(child, src);
        if (built == src) return src;
        string name = child + "_Trim";
        built.name = name;
        foreach (var o in AssetDatabase.LoadAllAssetsAtPath(AssetPath))
            if (o is Mesh old && old.name == name)
            {
                EditorUtility.CopySerialized(built, old);
                old.name = name;
                Object.DestroyImmediate(built);
                EditorUtility.SetDirty(old);
                return old;
            }
        if (!File.Exists(AssetPath)) AssetDatabase.CreateAsset(built, AssetPath);
        else AssetDatabase.AddObjectToAsset(built, AssetPath);
        return built;
    }

    static Mesh sphere;
    public static GameObject AddWristJoint(Transform fore, Material skin)
    {
        if (!sphere)
        {
            var tmp = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            sphere = tmp.GetComponent<MeshFilter>().sharedMesh;
            Object.DestroyImmediate(tmp);
        }
        var go = new GameObject("Wrist");
        go.transform.SetParent(fore, false);
        go.transform.localPosition = new Vector3(0f, 0f, ArmRig.ForeLen);
        go.transform.localScale = JointSize;
        go.AddComponent<MeshFilter>().sharedMesh = sphere;
        go.AddComponent<MeshRenderer>().sharedMaterial = skin;
        return go;
    }
}
