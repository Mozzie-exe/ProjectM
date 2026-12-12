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
