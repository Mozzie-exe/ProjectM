using UnityEngine;
using UnityEngine.SceneManagement;

// Dışarıda korku atmosferi:
//  - areas: kutularda uğultu (her birine AmbienceLoop + AmbienceZone), kapalı alana girince AmbienceLoop kendisi boğar;
//  - spots: oyuncunun geçeceği yerlerde kutu; dinleyici kutuya girince bir kez kısa bir ses (ahıra yaklaşınca içeriden
//    vuruş gibi). Kutudan çıkıp cooldown geçince yeniden kurulur;
//  - oyuncu hiçbir kapalı alanda (IndoorZone) değilken arada bir, etrafından rastgele kısa bir korku sesi.
// Sahneye konmasa da oyuncunun olduğu sahnede kendini kurar ("Reload Scene" kapalı Play'de de).
// Sesler Resources/Korku/Ugultu ve Resources/Korku/Ani.
public class HorrorAmbience : MonoBehaviour
{
    [System.Serializable]
    public struct Area
    {
        public string name;
        public Vector3 center, size;
        public float yaw;
    }

    [System.Serializable]
    public struct Spot
    {
        public string name;
        public Vector3 center, size;
        public float yaw;
        [Tooltip("Sesin geldiği yer (dünya)")] public Vector3 soundPos;
        [Tooltip("Resources/Korku/Ani içindeki klip adları ('/' varsa Resources köküne göre), biri rastgele çalar")] public string[] clips;
        [Range(0f, 1f)] public float volume;
    }

    public Area[] areas =
    {
        // Dünya konumları SampleScene'den (FarmSet z -60 kaydırılmış hali); yapı taşınırsa burayı da güncelle
        new Area { name = "Tarla",          center = new Vector3(181.6f, 12f, 341.4f), size = new Vector3(110f, 40f, 150f), yaw = 0f },
        new Area { name = "Ahir_Cevresi",   center = new Vector3(-128f, 17f, 452f),    size = new Vector3(90f, 40f, 75f),   yaw = 16f },
        new Area { name = "Kulube_Cevresi", center = new Vector3(231f, 13.5f, 608.8f), size = new Vector3(40f, 30f, 40f),   yaw = 197f },
    };
    public float edgeFade = 15f;
    [Range(0f, 1f)] public float droneVolume = 0.5f;

    // Ahır, kuyular, korkuluklar, tuvalet, bahçe kapısı, ev-ahır arası, barınak, kulübe
    public Spot[] spots =
    {
        new Spot { name = "Ahira_Yaklasma",  center = new Vector3(-128f, 15f, 452f), size = new Vector3(95f, 30f, 80f), yaw = 16f,
                   soundPos = new Vector3(-128f, 12f, 452f), clips = new[] { "Korku_Vurus" }, volume = 0.9f },
        new Spot { name = "Kuyu_Tarla",      center = new Vector3(84.4f, 15f, 338.8f), size = new Vector3(14f, 30f, 14f),
                   soundPos = new Vector3(84.4f, 9f, 338.8f), clips = new[] { "Korku_Fisilti" }, volume = 0.4f },
        new Spot { name = "Kuyu_Bahce",      center = new Vector3(-52f, 15f, 190f),  size = new Vector3(10f, 30f, 10f),
                   soundPos = new Vector3(-52f, 9f, 190f),   clips = new[] { "Korku_Fisilti", "Korku_Inilti" }, volume = 0.35f },
        new Spot { name = "Korkuluklar",     center = new Vector3(171f, 15f, 341f),  size = new Vector3(70f, 30f, 25f),
                   soundPos = new Vector3(190.3f, 11f, 385.9f),  clips = new[] { "Korku_Vurgu_Orta_01", "Korku_Vurgu_Tiz_01" }, volume = 0.6f },
        // Evin arka (batı) bahçesi: ses evin içinden, duvar arkasından boğuk gelir (kaynak IndoorZone_Ev içinde)
        new Spot { name = "Ev_Arkasi",       center = new Vector3(-140f, 15f, 165f), size = new Vector3(22f, 30f, 60f),
                   soundPos = new Vector3(-118f, 15f, 165f), clips = new[] { "Doors/Kapi_Acma" }, volume = 0.7f },
        new Spot { name = "Kumes",           center = new Vector3(-150f, 15f, 198f), size = new Vector3(16f, 30f, 16f),
                   soundPos = new Vector3(-150f, 11f, 198f), clips = new[] { "Korku_Vurus" }, volume = 0.5f },
        new Spot { name = "Tuvalet",         center = new Vector3(-154f, 15f, 120f), size = new Vector3(14f, 30f, 14f),
                   soundPos = new Vector3(-154f, 11f, 120f), clips = new[] { "Korku_Vurus" }, volume = 0.7f },
        new Spot { name = "Bahce_Kapisi",    center = new Vector3(-40f, 15f, 169f),  size = new Vector3(12f, 30f, 16f),
                   soundPos = new Vector3(-20f, 11f, 185f),  clips = new[] { "Korku_Dal_Kirilma" }, volume = 0.8f },
        new Spot { name = "Ev_Ahir_Yolu",    center = new Vector3(-95f, 15f, 300f),  size = new Vector3(70f, 30f, 20f),
                   soundPos = new Vector3(-60f, 11f, 310f),   clips = new[] { "Korku_Dal_Kirilma", "Korku_Vurgu_Bas_01" }, volume = 0.7f },
        new Spot { name = "Barinak",         center = new Vector3(-20f, 15f, 542f),  size = new Vector3(50f, 30f, 35f), yaw = 256f,
                   soundPos = new Vector3(-20f, 12f, 542f),  clips = new[] { "Korku_Darbe", "Korku_Vurgu_Cok_Bas" }, volume = 0.8f },
        new Spot { name = "Kulube",          center = new Vector3(231f, 15f, 608.8f), size = new Vector3(35f, 30f, 35f), yaw = 197f,
                   soundPos = new Vector3(231f, 12f, 608.8f), clips = new[] { "Korku_Inilti", "Korku_Vurus" }, volume = 0.8f },
    };
    [Tooltip("Bir nokta tekrar çalmadan önce en az bu kadar beklenir (sn)")]
    public float spotCooldown = 120f;

    [Header("Rastgele korku sesi (sadece dışarıda)")]
    public Vector2 scareInterval = new Vector2(40f, 90f);
    public float firstScareDelay = 60f;
    public Vector2 scareDistance = new Vector2(8f, 20f);
    [Range(0f, 1f)] public float scareVolume = 0.7f;

    AudioClip[] scares;
    float nextScare;
    int lastScare = -1;
    bool[] inside;
    float[] armedAt;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Boot()
    {
        SceneManager.sceneLoaded -= OnLoaded;   // Domain reload kapalıyken ikinci kez eklenmesin
        SceneManager.sceneLoaded += OnLoaded;
        Ensure();
    }

    static void OnLoaded(Scene s, LoadSceneMode m) => Ensure();

    static void Ensure()
    {
        if (!FindAnyObjectByType<HorrorAmbience>() && FindAnyObjectByType<PlayerMovement>(FindObjectsInactive.Include))
            new GameObject("HorrorAmbience").AddComponent<HorrorAmbience>();
    }

    void Start()
    {
        scares = Resources.LoadAll<AudioClip>("Korku/Ani");
        nextScare = Time.time + firstScareDelay;
        inside = new bool[spots.Length];
        armedAt = new float[spots.Length];

        var drones = Resources.LoadAll<AudioClip>("Korku/Ugultu");
        if (drones.Length == 0) return;
        for (int i = 0; i < areas.Length; i++)
        {
            var a = areas[i];
            var go = new GameObject("KorkuZone_" + a.name);
            go.SetActive(false);   // AmbienceLoop klip atanmadan Awake/OnEnable çalışmasın
            go.transform.SetParent(transform, false);
            go.transform.SetPositionAndRotation(a.center, Quaternion.Euler(0f, a.yaw, 0f));
            var loop = go.AddComponent<AmbienceLoop>();
            loop.clip = drones[i % drones.Length];
            // Çapraz geçişin iki kaynağı obje kapalıyken klipli hazırlanır. Yoksa AmbienceLoop.Awake ikinciyi açık,
            // filtreli objeye klipsiz ekler ve Unity "Only custom filters can be played" uyarısı verir.
            if (go.GetComponents<AudioSource>().Length < 2) go.AddComponent<AudioSource>();
            foreach (var s in go.GetComponents<AudioSource>())
            {
                s.playOnAwake = false;
                s.clip = loop.clip;
            }
            loop.volume = droneVolume;
            loop.crossfade = 4f;
            loop.pitchRange = new Vector2(0.94f, 1.02f);
            var z = go.AddComponent<AmbienceZone>();
            z.size = a.size;
            z.edgeFade = edgeFade;
            z.own = loop;
            z.duck = new AmbienceLoop[0];
            go.SetActive(true);
        }
    }

    // Başka bir olay aynı anda ses çalacaksa noktayı bir süre susturur (RoadScare: kapı çarpması ile ahır vuruşu
    // üst üste binmesin)
    public void Hold(string spotName, float seconds)
    {
        if (armedAt == null) return;
        for (int i = 0; i < spots.Length; i++)
            if (spots[i].name == spotName) armedAt[i] = Mathf.Max(armedAt[i], Time.time + seconds);
    }

    void Update()
    {
        if (!GameAudio.TryListener(out Vector3 lp)) return;

        for (int i = 0; i < spots.Length; i++)
        {
            var s = spots[i];
            bool now = InBox(s.center, s.size, s.yaw, lp);
            if (now && !inside[i] && Time.time >= armedAt[i] && s.clips != null && s.clips.Length > 0)
            {
                string c = s.clips[Random.Range(0, s.clips.Length)];
                // biraz yavaş/kalın: daha ağır, tekinsiz (perde PlayAt'e verilir, yoksa sesin kuyruğu kesilir)
                GameAudio.PlayAt(Resources.Load<AudioClip>(c.Contains("/") ? c : "Korku/Ani/" + c), s.soundPos, s.volume, AudioChannel.SFX, 60f, 8f, true,
                                 Random.Range(0.8f, 0.95f));
                armedAt[i] = Time.time + spotCooldown;
                nextScare = Mathf.Max(nextScare, Time.time + 20f);   // hemen arkasından rastgele ses gelmesin
            }
            inside[i] = now;
        }

        if (scares.Length == 0 || Time.time < nextScare) return;
        nextScare = Time.time + Random.Range(scareInterval.x, scareInterval.y);
        if (IndoorZone.At(lp) != null) return;   // ev/ahır/kulübe içindeyken yok

        int k = Random.Range(0, scares.Length);
        if (scares.Length > 1 && k == lastScare) k = (k + 1) % scares.Length;
        lastScare = k;
        Vector2 d = Random.insideUnitCircle.normalized * Random.Range(scareDistance.x, scareDistance.y);
        GameAudio.PlayAt(scares[k], lp + new Vector3(d.x, 0f, d.y), scareVolume, AudioChannel.SFX, 45f, 6f, false, Random.Range(0.9f, 1.05f));
    }

    static bool InBox(Vector3 c, Vector3 size, float yaw, Vector3 p)
    {
        Vector3 l = Quaternion.Euler(0f, -yaw, 0f) * (p - c), h = size * 0.5f;
        return Mathf.Abs(l.x) <= h.x && Mathf.Abs(l.y) <= h.y && Mathf.Abs(l.z) <= h.z;
    }

    // Seçiliyken kutular: kırmızı uğultu bölgesi, sarı ses noktası (çizgi: kutudan sesin geldiği yere)
    void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(1f, 0.3f, 0.3f, 0.5f);
        foreach (var a in areas)
        {
            Gizmos.matrix = Matrix4x4.TRS(a.center, Quaternion.Euler(0f, a.yaw, 0f), Vector3.one);
            Gizmos.DrawWireCube(Vector3.zero, a.size);
        }
        foreach (var s in spots)
        {
            Gizmos.color = new Color(1f, 0.85f, 0.2f, 0.7f);
            Gizmos.matrix = Matrix4x4.TRS(s.center, Quaternion.Euler(0f, s.yaw, 0f), Vector3.one);
            Gizmos.DrawWireCube(Vector3.zero, s.size);
            Gizmos.matrix = Matrix4x4.identity;
            Gizmos.DrawLine(s.center, s.soundPos);
            Gizmos.DrawSphere(s.soundPos, 0.6f);
        }
    }
}
