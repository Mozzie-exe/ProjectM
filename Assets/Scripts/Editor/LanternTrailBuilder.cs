using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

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
        new Vector2(169.2f, 529.6f), new Vector2(207.2f, 561.3f), new Vector2(227.6f, 601.2f)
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
        foreach (var l in trail.lamps) l.outFx = OutFx(l);
        trail.shedDoor = shed.GetComponent<Door>();
        trail.barn = GasLampBuilder.BoundsOf(barn.transform);
        trail.barn.Expand(2f);

        Texts(locks);
        EditorSceneManager.MarkSceneDirty(root.scene);
        Debug.Log("Fener izi kuruldu: " + trail.lamps.Length + " lamba, ahır " + trail.barn);
    }

    // Sönerken görünen kor ve duman; başta ikisi de kapalı
    static LampOutFx OutFx(LanternTrail.Lamp lamp)
    {
        var go = new GameObject("Sonme");
        go.transform.SetParent(lamp.light.transform.parent, false);
        go.transform.position = lamp.light.transform.position;
        var fx = go.AddComponent<LampOutFx>();

        var ember = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        ember.name = "Kor";
        Object.DestroyImmediate(ember.GetComponent<Collider>());
        ember.transform.SetParent(go.transform, false);
        ember.transform.localScale = Vector3.one * 0.045f;
        fx.ember = ember.GetComponent<MeshRenderer>();
        fx.ember.sharedMaterial = EmberMat();
        fx.ember.shadowCastingMode = ShadowCastingMode.Off;
        fx.ember.enabled = false;

        if (lamp.glare != null)
        {
            fx.emberGlare = Object.Instantiate(lamp.glare, go.transform);
            fx.emberGlare.name = "KorParlama";
            fx.emberGlare.transform.position = go.transform.position;
            fx.emberGlare.size = 0.4f;
            fx.emberGlare.distanceGrow = 0.015f;
            fx.emberGlare.color = new Color(1f, 0.22f, 0.06f, 1f) * 1.1f;
            fx.emberGlare.gameObject.SetActive(false);
        }

        var sm = new GameObject("Duman");
        sm.transform.SetParent(go.transform, false);
        sm.transform.SetPositionAndRotation(go.transform.position + Vector3.up * 0.15f, Quaternion.Euler(-90f, 0f, 0f));
        var ps = sm.AddComponent<ParticleSystem>();
        ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        var main = ps.main;
        main.playOnAwake = false;
        main.loop = false;
        main.duration = 1.6f;
        main.startLifetime = new ParticleSystem.MinMaxCurve(2.2f, 3.4f);
        main.startSpeed = new ParticleSystem.MinMaxCurve(0.45f, 0.7f);
        main.startSize = new ParticleSystem.MinMaxCurve(0.16f, 0.26f);
        main.startRotation = new ParticleSystem.MinMaxCurve(0f, Mathf.PI * 2f);
        main.startColor = new Color(0.2f, 0.21f, 0.24f, 0.32f);
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.maxParticles = 60;
        var em = ps.emission;
        em.rateOverTime = 14f;
        em.SetBursts(new[] { new ParticleSystem.Burst(0f, 8) });
        var sh = ps.shape;
        sh.shapeType = ParticleSystemShapeType.Cone;
        sh.angle = 5f;
        sh.radius = 0.03f;
        var size = ps.sizeOverLifetime;
        size.enabled = true;
        size.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0f, 0.5f, 1f, 2.3f));
        var col = ps.colorOverLifetime;
        col.enabled = true;
        var grad = new Gradient();
        grad.SetKeys(new[] { new GradientColorKey(new Color(1f, 0.75f, 0.55f), 0f), new GradientColorKey(Color.white, 0.3f) },
                     new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(1f, 0.1f), new GradientAlphaKey(0f, 1f) });
        col.color = grad;
        var noise = ps.noise;                    // düz çıkmasın, kıvrılsın
        noise.enabled = true;
        noise.strength = 0.18f;
        noise.frequency = 0.6f;
        var pr = sm.GetComponent<ParticleSystemRenderer>();
        pr.sharedMaterial = AssetDatabase.LoadAssetAtPath<Material>("Assets/Vfx/Fireplace/FireSmoke.mat");
        pr.shadowCastingMode = ShadowCastingMode.Off;
        pr.receiveShadows = false;
        fx.smoke = ps;
        return fx;
    }

    static Material EmberMat()
    {
        const string path = "Assets/Models/Farm/Lamba_Kor.mat";
        var m = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (m != null) return m;
        m = new Material(Shader.Find("Universal Render Pipeline/Unlit"));
        m.SetColor("_BaseColor", new Color(2.2f, 0.45f, 0.1f, 1f));
        AssetDatabase.CreateAsset(m, path);
        return m;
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
