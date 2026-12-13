using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

// Direkte asılı gaz lambası: ahırın önündeki (ScarecrowWatchBuilder) ve fener izindekiler (LanternTrailBuilder).
// Gölge düşürmez. Direğin collider'ı vardır; fener izi onu kaldırır.
public static class GasLampBuilder
{
    const float PostHeight = 2f;

    public static LanternTrail.Lamp Build(Transform parent, string name, Vector3 ground)
    {
        var lamp = new LanternTrail.Lamp();
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        go.transform.position = ground;

        var post = GameObject.CreatePrimitive(PrimitiveType.Cube);
        post.name = "Direk";
        post.transform.SetParent(go.transform, false);
        post.transform.localScale = new Vector3(0.16f, PostHeight + 0.2f, 0.16f);
        post.transform.localPosition = Vector3.up * (PostHeight * 0.5f - 0.1f);
        post.transform.localRotation = Quaternion.Euler(1.5f, 24f, -2f);
        post.GetComponent<MeshRenderer>().sharedMaterial =
            AssetDatabase.LoadAssetAtPath<Material>("Assets/Models/StreetLamp/Materials/SL_Wood.mat");

        var src = GameObject.Find("FarmSet/Kulube_Model/Kulube_Int_Lantern");
        Vector3 center = ground + Vector3.up * (PostHeight + 0.25f);
        if (src != null)
        {
            var lantern = Object.Instantiate(src, go.transform);
            lantern.name = "Fener";
            lantern.transform.SetPositionAndRotation(ground, src.transform.rotation);
            lantern.transform.localScale = src.transform.lossyScale;
            foreach (var c in lantern.GetComponentsInChildren<Collider>(true)) Object.DestroyImmediate(c);
            foreach (var x in lantern.GetComponentsInChildren<Light>(true)) Object.DestroyImmediate(x);
            var b = BoundsOf(lantern.transform);
            lantern.transform.position += new Vector3(ground.x - b.center.x, ground.y + PostHeight - b.min.y, ground.z - b.center.z);
            foreach (var r in lantern.GetComponentsInChildren<MeshRenderer>(true))
            {
                r.shadowCastingMode = ShadowCastingMode.Off;
                if (r.name.Contains("glass")) center = r.bounds.center;
            }
        }

        var flame = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        flame.name = "Alev";
        Object.DestroyImmediate(flame.GetComponent<Collider>());
        flame.transform.SetParent(go.transform, false);
        flame.transform.position = center;
        flame.transform.localScale = new Vector3(0.05f, 0.1f, 0.05f);
        lamp.flame = flame.GetComponent<MeshRenderer>();
        lamp.flame.sharedMaterial = FlameMat();
        lamp.flame.shadowCastingMode = ShadowCastingMode.Off;

        var lg = new GameObject("Isik");
        lg.transform.SetParent(go.transform, false);
        lg.transform.position = center;
        var light = lg.AddComponent<Light>();
        light.type = LightType.Point;
        light.color = new Color(1f, 0.66f, 0.34f);
        light.intensity = 24f;
        light.range = 26f;
        light.shadows = LightShadows.None;
        lamp.light = light;

        var glareMat = AssetDatabase.LoadAssetAtPath<Material>("Assets/Models/IntroCinematic/Materials/IC_Glare.mat");
        if (glareMat != null)
        {
            var q = GameObject.CreatePrimitive(PrimitiveType.Quad);
            q.name = "Parlama";
            Object.DestroyImmediate(q.GetComponent<Collider>());
            q.transform.SetParent(go.transform, false);
            q.transform.position = center;
            var qr = q.GetComponent<MeshRenderer>();
            qr.sharedMaterial = glareMat;
            qr.shadowCastingMode = ShadowCastingMode.Off;
            qr.receiveShadows = false;
            var g = q.AddComponent<HeadlightGlare>();
            g.omni = true;
            g.size = 0.8f;
            g.distanceGrow = 0.03f;
            g.maxSize = 3.5f;
            g.farDim = 300f;
            g.color = new Color(1f, 0.66f, 0.34f, 1f) * 1.2f;
            lamp.glare = g;
        }
        return lamp;
    }

    // Sönerken görünen kor ve duman; başta ikisi de kapalı
    public static LampOutFx OutFx(Light light, HeadlightGlare glare)
    {
        var go = new GameObject("Sonme");
        go.transform.SetParent(light.transform.parent, false);
        go.transform.position = light.transform.position;
        var fx = go.AddComponent<LampOutFx>();
        fx.flutter = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Sfx/Lamp/Lamba_Titreme.wav");
        fx.puff = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Sfx/Lamp/Lamba_Sonme.wav");

        var ember = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        ember.name = "Kor";
        Object.DestroyImmediate(ember.GetComponent<Collider>());
        ember.transform.SetParent(go.transform, false);
        ember.transform.localScale = Vector3.one * 0.045f;
        fx.ember = ember.GetComponent<MeshRenderer>();
        fx.ember.sharedMaterial = EmberMat();
        fx.ember.shadowCastingMode = ShadowCastingMode.Off;
        fx.ember.enabled = false;

        if (glare != null)
        {
            fx.emberGlare = Object.Instantiate(glare, go.transform);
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

    static Material FlameMat()
    {
        const string path = "Assets/Models/Farm/Lamba_Alev.mat";
        var m = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (m != null) return m;
        m = new Material(Shader.Find("Universal Render Pipeline/Unlit"));
        m.SetColor("_BaseColor", new Color(2.6f, 1.6f, 0.6f, 1f));
        AssetDatabase.CreateAsset(m, path);
        return m;
    }

    public static Vector3 Ground(Vector3 p)
    {
        foreach (var t in Terrain.activeTerrains)
        {
            Vector3 o = t.transform.position, s = t.terrainData.size;
            if (p.x >= o.x && p.x <= o.x + s.x && p.z >= o.z && p.z <= o.z + s.z) { p.y = t.SampleHeight(p) + o.y; break; }
        }
        return p;
    }

    public static Bounds BoundsOf(Transform t)
    {
        var rs = t.GetComponentsInChildren<Renderer>();
        var b = rs[0].bounds;
        foreach (var r in rs) b.Encapsulate(r.bounds);
        return b;
    }
}
