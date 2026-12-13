using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

// İlk 5 dakika (13 Aralık): pencerede yanan ışık ve siluet, posta kutusunun kapağı, ön kapıya içeriden vurulması.
// Konumlar sahnedeki objelerden alınır. Tekrar çalıştırmak güvenli: eski "EveVaris" silinip yeniden kurulur.
public static class ArrivalScareBuilder
{
    public const string RootName = "EveVaris";
    public const string ShadowName = "Siluet";   // penceredeki gölge: korkuluk modeli ama yüzü yok
    const string Sfx = "Assets/Sfx/Arrival/", BlackPath = "Assets/Models/Farm/Siluet.mat";

    [MenuItem("Tools/Level/Build Arrival")]
    public static void Build()
    {
        if (EditorApplication.isPlaying) { Debug.LogWarning("Önce Play'i durdur."); return; }
        var glass = GameObject.Find("Cam_E_On1");            // evin ön yüzünde, tahtaları en seyrek pencere
        var mail = GameObject.Find("Mailbox_PostaKutusu");
        var crow = GameObject.Find("FarmSet/Scarecrows/Scarecrow");
        var front = Object.FindObjectsByType<Door>(FindObjectsSortMode.None).FirstOrDefault(d => d.name == "DisKapi_On");
        if (!glass || !mail || !crow || !front)
        {
            Debug.LogWarning("Eve varış: pencere, posta kutusu, korkuluk ya da ön kapı sahnede yok.");
            return;
        }

        var old = GameObject.Find(RootName);
        if (old) Object.DestroyImmediate(old);
        var root = new GameObject(RootName);
        var s = root.AddComponent<ArrivalScare>();

        Bounds g = glass.GetComponent<Renderer>().bounds;    // ev batıda (-x), yol doğuda (+x)
        float floor = front.transform.position.y;
        s.window = Point(root, "Pencere", g.center);
        s.windowHit = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Resources/Korku/Ani/Korku_Vurgu_Bas_02.wav");

        var light = new GameObject("PencereIsigi").AddComponent<Light>();
        light.transform.SetParent(root.transform, false);
        light.transform.position = g.center + new Vector3(-3.4f, 0.4f, 0f);
        light.type = LightType.Point;
        light.color = new Color(1f, 0.62f, 0.3f);
        light.intensity = 45f;
        light.range = 11f;
        light.shadows = LightShadows.None;
        light.enabled = false;
        s.windowLight = light;

        // Siluet: tarladaki korkuluğun gölgesi. Işık cama vurunca cam opak görünüp odayı örtüyor; bu yüzden gölge
        // yassı olarak camın hemen önünde, tahtaların arkasında durur
        var f = Object.Instantiate(crow, root.transform);
        f.name = ShadowName;
        f.transform.SetPositionAndRotation(new Vector3(g.max.x + 0.07f, floor + 0.5f, g.center.z), Quaternion.Euler(270f, 90f, 0f));
        f.transform.localScale = Vector3.Scale(crow.transform.lossyScale, new Vector3(0.8f, 0.02f, 0.8f));
        var face = f.transform.Find("Yuz");
        if (face) Object.DestroyImmediate(face.gameObject);
        foreach (var c in f.GetComponentsInChildren<Collider>(true)) Object.DestroyImmediate(c);
        var body = f.GetComponent<MeshRenderer>();
        body.sharedMaterials = Enumerable.Repeat(Black(), body.sharedMaterials.Length).ToArray();
        foreach (var r in f.GetComponentsInChildren<MeshRenderer>(true)) r.shadowCastingMode = ShadowCastingMode.Off;
        f.SetActive(false);
        s.figure = f;

        Bounds m = GasLampBuilder.BoundsOf(mail.transform);
        s.mailbox = Point(root, "PostaKutusu", new Vector3(m.center.x, m.max.y - 0.2f, m.center.z));
        s.lidSounds = new[] { "Posta_Kapak_01", "Posta_Kapak_02", "Posta_Kapak_03" }
            .Select(n => AssetDatabase.LoadAssetAtPath<AudioClip>(Sfx + n + ".wav")).ToArray();

        var leaf = front.hinge.GetChild(0);
        s.door = Point(root, "OnKapi", leaf.GetComponentInChildren<Renderer>().bounds.center);
        s.doorLeaf = leaf;
        s.knock = AssetDatabase.LoadAssetAtPath<AudioClip>(Sfx + "Kapi_Vurma.wav");

        if (!front.TryGetComponent(out KnockDoor kd)) kd = front.gameObject.AddComponent<KnockDoor>();
        kd.scare = s;
        if (front.lockedSound == null) front.lockedSound = Resources.Load<AudioClip>("Locks/Kilitli_Kapi");
        foreach (var o in new Object[] { kd, front })
        {
            EditorUtility.SetDirty(o);
            if (PrefabUtility.IsPartOfPrefabInstance(o)) PrefabUtility.RecordPrefabInstancePropertyModifications(o);
        }

        EditorSceneManager.MarkSceneDirty(root.scene);
        Debug.Log("Eve varış kuruldu.");
    }

    static Transform Point(GameObject root, string name, Vector3 pos)
    {
        var t = new GameObject(name).transform;
        t.SetParent(root.transform, false);
        t.position = pos;
        return t;
    }

    static Material Black()
    {
        var m = AssetDatabase.LoadAssetAtPath<Material>(BlackPath);
        if (m != null) return m;
        m = new Material(Shader.Find("Universal Render Pipeline/Unlit"));
        m.SetColor("_BaseColor", new Color(0.01f, 0.008f, 0.006f, 1f));
        AssetDatabase.CreateAsset(m, BlackPath);
        return m;
    }
}
