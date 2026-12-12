using System.Linq;
using UnityEditor;
using UnityEngine;

// Korkuluğa yüz takar: çuval, düğme gözler, dikişli ağız (Korkuluk_Yuz.fbx, kaynağı
// BlenderSource/Level/build_scarecrow_face.py). Korkuluğun mesh'i değişmez; yüz "Yuz" adlı alt objede, collider'sız.
public static class ScarecrowFace
{
    public const string ChildName = "Yuz";
    const string Dir = "Assets/Models/Farm/";
    const string Fbx = Dir + "Korkuluk_Yuz.fbx";

    public static Transform Build(Transform scarecrow)
    {
        var mesh = AssetDatabase.LoadAllAssetsAtPath(Fbx).OfType<Mesh>().FirstOrDefault();
        if (mesh == null) { Debug.LogWarning("Korkuluk yüzü bulunamadı: " + Fbx); return null; }

        for (int i = scarecrow.childCount - 1; i >= 0; i--)
            if (scarecrow.GetChild(i).name == ChildName) Object.DestroyImmediate(scarecrow.GetChild(i).gameObject);

        var go = new GameObject(ChildName);
        go.layer = scarecrow.gameObject.layer;
        go.transform.SetParent(scarecrow, false);
        go.AddComponent<MeshFilter>().sharedMesh = mesh;
        var r = go.AddComponent<MeshRenderer>();
        r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;   // kafa zaten gölge düşürüyor

        // Çuval, korkuluğun kendi çuval malzemesi (oyun sonundaki koyu kopya kullanıyor, yüz de ona uysun)
        var own = scarecrow.GetComponent<MeshRenderer>().sharedMaterials;
        var sack = own.FirstOrDefault(m => m != null && m.name.EndsWith("Burlap"));
        // Alt mesh sırası malzemelerin yüzde ilk kullanıldığı sıra: çuval, göz oyuğu ve ağız, düğme, iplik
        r.sharedMaterials = new[]
        {
            sack,
            Mat("Yuz_Oyuk", new Color(0.05f, 0.04f, 0.04f), 0f),
            Mat("Yuz_Koyu", new Color(0.08f, 0.07f, 0.07f), 0.6f),
            Mat("Yuz_Iplik", new Color(0.38f, 0.32f, 0.25f), 0.05f),
        };
        return go.transform;
    }

    static Material Mat(string name, Color c, float smooth)
    {
        string path = Dir + name + ".mat";
        var m = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (m != null) return m;
        m = new Material(Shader.Find("Universal Render Pipeline/Lit"));
        m.SetColor("_BaseColor", c);
        m.SetFloat("_Smoothness", smooth);
        AssetDatabase.CreateAsset(m, path);
        return m;
    }
}
