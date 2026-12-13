using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// Korkuluk izliyor (12 Aralık): tarladaki korkulukların dönüşü, ahırın önündeki lamba, yoldaki korkuluk ve tarladaki
// hışırtı. Konumlar sahnedeki objelerden hesaplanır. Tekrar çalıştırmak güvenli: eski "KorkulukIzliyor" silinir.
public static class ScarecrowWatchBuilder
{
    public const float BarnLampHear = 90f;   // lamba 35 m'den sönebilir, oradan da duyulsun
    public const string RootName = "KorkulukIzliyor";

    // Yolda orman var; yerler, aday noktalara parlak bir işaret koyup yürüyüş çizgisinden çizilen karelerle ölçülerek
    // seçildi (yapraklar dahil). Ağaçlar değişirse yeniden ölçülmeli.
    // Lamba: ahır kapısından dışarı ve eve doğru yana; yolun 40–120 m'sindeki noktaların %40'ından görünüyor.
    const float LampOut = 1.5f, LampAside = 8f;
    // Yol korkuluğu: ev kapısı–ahır kapısı çizgisinin oranı ve çizgiden sağa uzaklığı; yürürken çoğunlukla açıkta.
    const float CrowAlong = 0.57f, CrowOff = 26f;

    [MenuItem("Tools/Level/Build Scarecrow Watch")]
    public static void Build()
    {
        if (EditorApplication.isPlaying) { Debug.LogWarning("Önce Play'i durdur."); return; }
        var field = GameObject.Find("FarmSet/Scarecrows");
        var doorR = GameObject.Find("FarmSet/Barn_Model/BarnDoors/Ahir_Kapi_Sag_Aralik");
        var doorL = GameObject.Find("FarmSet/Barn_Model/BarnDoors/Ahir_Kapi_Sol");
        var barn = Object.FindAnyObjectByType<BarnScare>(FindObjectsInactive.Include);
        var fence = GameObject.Find("FarmSet/Props/Field");
        var houseDoor = GameObject.Find("DisKapi_Veranda");
        if (houseDoor == null) houseDoor = Object.FindObjectsByType<KeyLock>(FindObjectsSortMode.None)
                                                 .Where(k => k.name == "DisKapi_Veranda").Select(k => k.gameObject).FirstOrDefault();
        if (!field || !doorR || !doorL || !barn || !fence || !houseDoor)
        {
            Debug.LogWarning("Korkuluk izliyor: sahnede gerekli objelerden biri yok (korkuluklar, ahır kapısı, çit, ev kapısı).");
            return;
        }

        var old = GameObject.Find(RootName);
        if (old) Object.DestroyImmediate(old);
        var root = new GameObject(RootName);

        // Yüz: sahnedeki bütün korkuluklar (tarla, ahır, oyun sonu)
        // (önce listele: Build eski yüzleri siler)
        var crows = Object.FindObjectsByType<MeshFilter>(FindObjectsInactive.Include, FindObjectsSortMode.None)
                          .Where(m => m.sharedMesh && m.sharedMesh.name == "Scarecrow" && m.name != ArrivalScareBuilder.ShadowName).Select(m => m.transform).ToList();
        foreach (var c in crows) ScarecrowFace.Build(c);

        var watch = root.AddComponent<ScarecrowWatch>();
        watch.crows = field.transform.Cast<Transform>().Where(t => t.name == "Scarecrow").ToArray();

        // Ahır kapısı: iki kanadın ortası, dışarı yön
        Vector3 r = doorR.GetComponentInChildren<Renderer>().bounds.center, l = doorL.GetComponentInChildren<Renderer>().bounds.center;
        Vector3 along = r - l; along.y = 0f; along.Normalize();
        Vector3 outward = new Vector3(along.z, 0f, -along.x);
        Vector3 mid = (r + l) * 0.5f;
        Vector3 barnCenter = doorR.transform.root.Find("Barn_Model") ? GasLampBuilder.BoundsOf(doorR.transform.root.Find("Barn_Model")).center : mid;
        if (Vector3.Dot(outward, mid - barnCenter) < 0f) outward = -outward;

        var road = root.AddComponent<RoadScare>();
        road.barn = barn;
        road.bang = Resources.Load<AudioClip>("Wind/Ruzgar_Carpma");
        var bang = new GameObject("KapiCarpma").transform;
        bang.SetParent(root.transform, false);
        bang.position = new Vector3(mid.x, mid.y - 1.5f, mid.z);
        road.bangPoint = bang;

        Vector3 house = houseDoor.transform.position;
        Vector3 aside = Vector3.Dot(along, house - mid) > 0f ? along : -along;   // kapının eve yakın yanı
        var lamp = GasLampBuilder.Build(root.transform, "AhirLambasi", GasLampBuilder.Ground(mid + outward * LampOut + aside * LampAside));
        road.lamp = lamp.light;
        road.flame = lamp.flame;
        road.glare = lamp.glare;
        road.outFx = GasLampBuilder.OutFx(lamp.light, lamp.glare);
        road.outFx.hearDistance = BarnLampHear;
        road.crow = BuildRoadCrow(root.transform, watch.crows[0], house, mid);

        var rustle = root.AddComponent<FieldRustle>();
        rustle.rustle = Resources.Load<AudioClip>("Rustle/Hisirti");
        var fb = GasLampBuilder.BoundsOf(fence.transform);
        rustle.areaMin = fb.min;
        rustle.areaMax = fb.max;

        EditorSceneManager.MarkSceneDirty(root.scene);
        Debug.Log("Korkuluk izliyor kuruldu. Lamba " + road.lamp.transform.position + ", yoldaki korkuluk " + road.crow.position);
    }

    // Ağaçların arasında, gelen oyuncuya dönük. Üzerine ışık ya da ses konmaz, collider'ı yoktur.
    static Transform BuildRoadCrow(Transform root, Transform src, Vector3 house, Vector3 barnDoor)
    {
        Vector3 a = Flat(house), path = Flat(barnDoor) - a, dir = path.normalized, right = new Vector3(dir.z, 0f, -dir.x);
        Vector3 spot = a + path * CrowAlong + right * CrowOff;

        var go = new GameObject("YolKorkulugu");
        go.transform.SetParent(root, false);
        go.AddComponent<MeshFilter>().sharedMesh = src.GetComponent<MeshFilter>().sharedMesh;
        go.AddComponent<MeshRenderer>().sharedMaterials = src.GetComponent<MeshRenderer>().sharedMaterials;
        go.transform.localScale = src.lossyScale;
        Vector3 toward = a + path * CrowAlong - dir * 25f;
        go.transform.SetPositionAndRotation(GasLampBuilder.Ground(spot), Quaternion.Euler(270f, WatchMath.FacingYaw(spot, toward), 0f));
        ScarecrowFace.Build(go.transform);
        return go.transform;
    }

    static Vector3 Flat(Vector3 v) => new Vector3(v.x, 0f, v.z);
}
