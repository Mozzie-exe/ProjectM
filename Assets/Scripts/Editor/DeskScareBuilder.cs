using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

// Çalışma odası masa olayı (13 Aralık): yanıp sönen gaz lambası ve fırlayan çekmece. Sahnede elle açık bırakılmış çekmece
// kapatılır; açılınca elle bırakıldığı yere gelir ve günlük sayfasını taşır. Tekrar çalıştırmak güvenli.
public static class DeskScareBuilder
{
    public const string RootName = "MasaOlayi", DrawerName = "WoodenTable_03_drawer02.004", ClueName = "Clue_DiaryPage";
    const string BurstPath = "Assets/Sfx/Drawer/Cekmece_Firlama.wav";

    [MenuItem("Tools/Level/Build Desk Scare")]
    public static void Build()
    {
        if (EditorApplication.isPlaying) { Debug.LogWarning("Önce Play'i durdur."); return; }
        var drawer = Object.FindObjectsByType<Drawer>(FindObjectsSortMode.None).FirstOrDefault(d => d.name == DrawerName);
        var clue = Object.FindObjectsByType<ClueItem>(FindObjectsInactive.Include, FindObjectsSortMode.None)
                         .FirstOrDefault(c => c.name == ClueName);
        var oilLamp = GameObject.Find("FarmSet/MainHouse_V2/Study_OilLamp");
        if (!drawer || !clue || !oilLamp)
        {
            Debug.LogWarning("Masa olayı: çekmece, günlük sayfası ya da gaz lambası sahnede yok.");
            return;
        }

        var old = GameObject.Find(RootName);
        if (old) Object.DestroyImmediate(old);
        var root = new GameObject(RootName);
        var scare = root.AddComponent<DeskScare>();

        // Önce kâğıdı çekmeceye bağla, sonra kapat: kâğıt çekmecedeki yerini korur
        var t = drawer.transform;
        if (clue.transform.parent != t) clue.transform.SetParent(t, true);
        Vector3 closed = PrefabUtility.GetCorrespondingObjectFromSource(t).localPosition;
        Vector3 pulled = t.localPosition - closed;
        if (pulled.magnitude > 0.02f)
        {
            drawer.openOffset = pulled;
            t.localPosition = closed;
        }
        drawer.contents = clue.GetComponents<Collider>();
        foreach (var o in new Object[] { drawer, t, clue.transform })
            if (PrefabUtility.IsPartOfPrefabInstance(o)) PrefabUtility.RecordPrefabInstancePropertyModifications(o);

        // Çekmecenin ön yüzü (model önü yerel -Y)
        var b = drawer.GetComponent<Renderer>().bounds;
        Vector3 front = -t.up;
        var mark = new GameObject("CekmeceOnu").transform;
        mark.SetParent(root.transform, false);
        mark.position = b.center + front * Mathf.Abs(Vector3.Dot(b.extents, front));
        scare.drawer = drawer;
        scare.drawerFront = mark;
        scare.burst = AssetDatabase.LoadAssetAtPath<AudioClip>(BurstPath);
        scare.flutter = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Sfx/Lamp/Lamba_Titreme.wav");

        // Odanın içi: duvarlar ve kapı eşiği (ölçüldü)
        scare.room.SetMinMax(new Vector3(-105.3f, 10.5f, 141.1f), new Vector3(-85.8f, 17.9f, 155.4f));

        // Işık, opak fanusun odaya bakan yanında; HouseLights sinematikten sonra kapalı kaldığı için ayrı
        var lb = GasLampBuilder.BoundsOf(oilLamp.transform);
        Vector3 globe = new Vector3(lb.center.x, lb.min.y + 0.55f, lb.center.z);
        var lg = new GameObject("MasaLambasi");
        lg.transform.SetParent(root.transform, false);
        lg.transform.position = globe + front * 0.4f + Vector3.up * 0.25f;
        var light = lg.AddComponent<Light>();
        light.type = LightType.Point;
        light.color = new Color(1f, 0.66f, 0.34f);
        light.intensity = 11f;
        light.range = 14f;
        light.shadows = LightShadows.None;
        scare.lamp = light;

        var q = GameObject.CreatePrimitive(PrimitiveType.Quad);
        q.name = "Parlama";
        Object.DestroyImmediate(q.GetComponent<Collider>());
        q.transform.SetParent(root.transform, false);
        q.transform.position = globe;
        var qr = q.GetComponent<MeshRenderer>();
        qr.sharedMaterial = AssetDatabase.LoadAssetAtPath<Material>("Assets/Models/IntroCinematic/Materials/IC_Glare.mat");
        qr.shadowCastingMode = ShadowCastingMode.Off;
        qr.receiveShadows = false;
        var g = q.AddComponent<HeadlightGlare>();
        g.omni = true;
        g.size = 0.9f;
        g.distanceGrow = 0.08f;
        g.maxSize = 2.4f;
        g.farDim = 60f;
        g.color = new Color(1f, 0.66f, 0.34f, 1f) * 0.8f;
        scare.glare = g;

        EditorSceneManager.MarkSceneDirty(root.scene);
        Debug.Log("Masa olayı kuruldu.");
    }
}
