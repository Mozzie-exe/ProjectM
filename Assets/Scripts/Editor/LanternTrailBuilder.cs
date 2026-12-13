using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// Yönlendirme (12 Aralık): ahırdan kulübeye fener izi ve kapı/korkuluk/harita yazıları.
// Tekrar çalıştırmak güvenli: eski "FenerIzi" silinir, yazılar aynı kalır. Sahneyi sen kaydedersin.
public static class LanternTrailBuilder
{
    public const string RootName = "FenerIzi";

    // Ahırdan kulübeye (x, z). Aradaki ağaçlar ve çit yüzünden ölçülerek seçildi: her lamba, bir öncekinin çevresindeki
    // 7 bakış noktasının en az 6'sından görünüyor (yapraklar dahil), aradaki yol açık. Ağaç ya da çit değişirse yeniden ölç.
    static readonly Vector2[] Spots =
    {
        new Vector2(-46.9f, 425.2f), new Vector2(17.5f, 429.7f), new Vector2(66.3f, 466.6f), new Vector2(115.2f, 503.5f),
        new Vector2(169.2f, 529.6f), new Vector2(207.2f, 561.3f), new Vector2(224.03f, 597.48f)
    };

    [MenuItem("Tools/Level/Build Lantern Trail")]
    public static void Build()
    {
        if (EditorApplication.isPlaying) { Debug.LogWarning("Önce Play'i durdur."); return; }
        var locks = Object.FindObjectsByType<KeyLock>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        var shed = locks.FirstOrDefault(k => k.name == "Kapi_Kulube");
        var barn = GameObject.Find("FarmSet/Barn_Model");
        if (!shed || !barn) { Debug.LogWarning("Fener izi: Kapi_Kulube ya da FarmSet/Barn_Model yok."); return; }

        var old = GameObject.Find(RootName);
        if (old) Object.DestroyImmediate(old);
        var root = new GameObject(RootName);
        var trail = root.AddComponent<LanternTrail>();
        trail.lamps = Spots.Select((s, i) => GasLampBuilder.Build(root.transform, "Lamba_" + (i + 1),
                                                                 GasLampBuilder.Ground(new Vector3(s.x, 0f, s.y)))).ToArray();
        foreach (var c in root.GetComponentsInChildren<Collider>(true)) Object.DestroyImmediate(c);   // yolun üstünde duruyorlar
        foreach (var l in trail.lamps) l.outFx = GasLampBuilder.OutFx(l.light, l.glare);
        trail.shedDoor = shed.GetComponent<Door>();
        trail.barn = GasLampBuilder.BoundsOf(barn.transform);
        trail.barn.Expand(2f);

        Texts(locks);
        EditorSceneManager.MarkSceneDirty(root.scene);
        Debug.Log("Fener izi kuruldu: " + trail.lamps.Length + " lamba, ahır " + trail.barn);
    }

    static void Texts(KeyLock[] locks)
    {
        foreach (var k in locks)
        {
            string first = "Kilitli.";
            switch (k.name)
            {
                case "DisKapi_Veranda":
                case "DisKapi_Veranda2": k.hint = "Anahtarı başka bir yerde olmalı."; break;
                case "Kapi_EbeveynYatakOdasi": k.hint = "Anahtarı evin içinde bir yerde olmalı."; break;
                case "Kapi_YatakOdasi2": k.hint = "Anahtarı yatak odasında olabilir."; break;
                case "Kapi_Kulube": first = "Kilitli. Paslı bir asma kilit var."; k.hint = "Anahtarı olmalı."; break;
                case "Kapak_Bodrum":
                    k.hint = "Anahtarı bulmam lazım.";
                    k.hintClue = ItemIds.CluePhoto;
                    k.clueHint = "\"Korkuluk onu hep izliyor...\" Anahtar onda olabilir mi?";
                    break;
                default: Debug.LogWarning("Fener izi: ipucu yazılmamış kapı " + k.name, k); continue;
            }
            k.noKeyMessage = first;
            Dirty(k);
        }

        foreach (var p in Object.FindObjectsByType<PickupItem>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            if (p.itemId == ItemIds.KeyBasement)
            {
                p.gatedMessage = "Eski bir korkuluk. Saman ve küf kokuyor... Gözleri sanki beni takip ediyor. Ceketinin cebi kabarık.";
                Dirty(p);
            }

        // İki kuyu var (biri evin yanında); kazı yeri tarladakinin doğusunda. Seslendirilen yorum değişmez.
        foreach (var c in Object.FindObjectsByType<ClueItem>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            if (c.entry.id == ItemIds.ClueMap)
            {
                c.entry.text = "Tarladaki kuyudan doğuya doğru adımlar ve kırmızı bir çarpı.";
                Dirty(c);
            }
    }

    static void Dirty(Object o)
    {
        EditorUtility.SetDirty(o);
        if (PrefabUtility.IsPartOfPrefabInstance(o)) PrefabUtility.RecordPrefabInstancePropertyModifications(o);
    }
}
