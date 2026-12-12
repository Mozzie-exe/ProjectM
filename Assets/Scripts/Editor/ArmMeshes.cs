using System.IO;
using UnityEditor;
using UnityEngine;

// Wayne'in kol modelleri (IC_Arms.fbx). Kolluk bilekte biter; el bilekten geriye uzanır ve bilek bükülünce
// kolluktan dışarı çıkardı. Burada ikisi bilekte kırpılır, aradaki boşluğu ön kolun ucundaki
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

    public const string Fbx = "Assets/Models/IntroCinematic/IC_Arms.fbx";
    const string TexPath = "Assets/Models/IntroCinematic/Textures/IC_Arms.png";
    const string MatDir = "Assets/Models/IntroCinematic/Materials/";
    const string PlayerArmPath = "Assets/Resources/" + HeldArm.ResourcePath + ".prefab";

    // Ceket koyu lacivert: fotoğraftaki ve cesetteki ceketle aynı görünmeli
    public static readonly Color SleeveTint = new Color(0.56f, 0.56f, 0.6f);

    static Mesh Source(string child) =>
        AssetDatabase.LoadAssetAtPath<GameObject>(Fbx).transform.Find(child).GetComponent<MeshFilter>().sharedMesh;

    public static void SetupTexture(TextureImporter ti)
    {
        if (ti.filterMode == FilterMode.Point && ti.maxTextureSize == 1024 && ti.npotScale == TextureImporterNPOTScale.None) return;
        ti.filterMode = FilterMode.Point;
        ti.maxTextureSize = 1024;
        ti.npotScale = TextureImporterNPOTScale.None;
        ti.textureCompression = TextureImporterCompression.Uncompressed;
        ti.SaveAndReimport();
    }

    // Blender'dan yeni model gelince: malzemeler, kırpılmış mesh'ler, sahnedeki sinematik kollar ve oyuncu kolu.
    // Sinematikleri baştan kurmaz; animasyonlar ve yerleşim olduğu gibi kalır.
    [MenuItem("Tools/Level/Refresh Arms")]
    public static void Refresh()
    {
        SetupTexture((TextureImporter)AssetImporter.GetAtPath(TexPath));
        var tex = AssetDatabase.LoadAssetAtPath<Texture2D>(TexPath);
        var skin = SetupMaterial("IC_Skin", tex, Color.white, 0.1f);
        var sleeve = SetupMaterial("IC_Sleeve", tex, SleeveTint, 0.05f);

        foreach (var mf in Object.FindObjectsByType<MeshFilter>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            var mr = mf.GetComponent<MeshRenderer>();
            if (!mr || (mr.sharedMaterial != skin && mr.sharedMaterial != sleeve)) continue;
            string child = ChildName(mf.transform);
            if (child == null) continue;
            var mesh = child == "Wrist" ? Source("Wrist") : Trimmed(child, Source(child));
            if (mf.sharedMesh == mesh) continue;
            Undo.RecordObject(mf, "Refresh Arms");
            mf.sharedMesh = mesh;
            UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(mf.gameObject.scene);
        }
        BuildPlayerArm(skin, sleeve);
        AssetDatabase.SaveAssets();
    }

    static Material SetupMaterial(string name, Texture2D tex, Color tint, float smooth)
    {
        var m = AssetDatabase.LoadAssetAtPath<Material>(MatDir + name + ".mat");
        m.SetColor("_BaseColor", tint);
        m.SetTexture("_BaseMap", tex);
        m.SetTextureScale("_BaseMap", Vector2.one);
        m.SetFloat("_Smoothness", smooth);
        EditorUtility.SetDirty(m);
        return m;
    }

    // Sahnedeki parçanın modeldeki adı: .../HandL/Grip/Mesh -> Hand_L_Grip, .../ForeR/Mesh -> Forearm
    public static string ChildName(Transform t)
    {
        if (t.name == "Wrist") return "Wrist";
        if (t.name != "Mesh" || !t.parent) return null;
        string p = t.parent.name;
        if (p.StartsWith("Fore")) return "Forearm";
        if (p.StartsWith("Upper")) return "UpperArm";
        var hand = t.parent.parent;
        if (!hand || !hand.name.StartsWith("Hand")) return null;
        // ceset kolunun eli yalnızca "Hand": Wayne'in sol eli
        return "Hand_" + (hand.name.EndsWith("R") ? "R" : "L") + "_" + p;
    }

    // Oynanışta feneri / çakmağı tutan sağ kol (Resources'tan HeldArm yükler)
    static void BuildPlayerArm(Material skin, Material sleeve)
    {
        var root = new GameObject("OyuncuKolu");
        Part(root.transform, "Upper", "UpperArm", sleeve);
        AddWristJoint(Part(root.transform, "Fore", "Forearm", sleeve), skin);
        Part(root.transform, "Fener", "Hand_R_Fener", skin);
        Part(root.transform, "Cakmak", "Hand_R_Cakmak", skin);
        foreach (var r in root.GetComponentsInChildren<Renderer>(true))
        {
            r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;   // fenerin ışığını kesmesin
            r.receiveShadows = false;
        }
        Directory.CreateDirectory(Path.GetDirectoryName(PlayerArmPath));
        PrefabUtility.SaveAsPrefabAsset(root, PlayerArmPath);
        Object.DestroyImmediate(root);
    }

    static Transform Part(Transform root, string name, string child, Material mat)
    {
        var go = new GameObject(name);
        go.transform.SetParent(root, false);
        var m = new GameObject("Mesh");
        m.transform.SetParent(go.transform, false);
        m.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);   // Blender -> Unity yönü
        m.AddComponent<MeshFilter>().sharedMesh = Trimmed(child, Source(child));
        m.AddComponent<MeshRenderer>().sharedMaterial = mat;
        return go.transform;
    }

    public static GameObject AddWristJoint(Transform fore, Material skin)
    {
        var go = new GameObject("Wrist");
        go.transform.SetParent(fore, false);
        go.transform.localPosition = new Vector3(0f, 0f, ArmRig.ForeLen);
        go.transform.localScale = JointSize;
        go.AddComponent<MeshFilter>().sharedMesh = Source("Wrist");
        go.AddComponent<MeshRenderer>().sharedMaterial = skin;
        return go;
    }
}
