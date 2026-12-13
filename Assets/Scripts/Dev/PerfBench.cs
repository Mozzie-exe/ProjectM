using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Unity.Profiling;
using UnityEngine;

public struct PerfSummary
{
    public int frames;
    public float avgMs, avgFps, low1Fps, maxMs;
    public int spikes;
}

public static class PerfStats
{
    public const float SpikeMs = 50f;   // 20 FPS'in altına düşen kare: oyuncu takılma olarak hisseder

    public static PerfSummary Summarize(IList<float> ms)
    {
        var s = new PerfSummary { frames = ms.Count };
        if (ms.Count == 0) return s;
        float sum = 0f;
        foreach (float m in ms)
        {
            sum += m;
            if (m > s.maxMs) s.maxMs = m;
            if (m > SpikeMs) s.spikes++;
        }
        s.avgMs = sum / ms.Count;
        s.avgFps = 1000f / s.avgMs;

        var sorted = new List<float>(ms);
        sorted.Sort((a, b) => b.CompareTo(a));
        int n = Mathf.Max(1, Mathf.RoundToInt(ms.Count * 0.01f));
        float worst = 0f;
        for (int i = 0; i < n; i++) worst += sorted[i];
        s.low1Fps = 1000f / (worst / n);
        return s;
    }
}

// Geliştirme aracı: oyun "-perfbench" ile açılırsa menüyü ve girişi atlar, oyuncuyu sırayla ölçüm noktalarına
// ışınlar; her noktada önce durarak, sonra 360° dönerek kare sürelerini ölçer, sonucu
// persistentDataPath/perfbench.txt dosyasına yazıp oyunu kapatır. Parametre yoksa hiçbir şey yapmaz.
public class PerfBench : MonoBehaviour
{
    struct Spot
    {
        public string name; public Vector3 pos; public float yaw; public bool indoor;
        public Spot(string n, float x, float y, float z, float yaw, bool indoor) { name = n; pos = new Vector3(x, y, z); this.yaw = yaw; this.indoor = indoor; }
    }

    // indoor: zemini verilen yükseklikten aşağı ara (çatıya çarpmasın); dışarıda yukarıdan
    static readonly Spot[] Spots =
    {
        new Spot("Başlangıç (tarla)",  27.6f, 0f,    75.6f,   0f, false),
        new Spot("Ev önü",           -105f,   0f,   112f,     0f, false),
        new Spot("Ev salonu",        -101.4f, 13f,  189.6f,  -8f, true),
        new Spot("Bodrum",           -115.3f, 7f,   159.5f,   0f, true),
        new Spot("Ahır önü",          -90f,   0f,   452f,   -90f, false),
        new Spot("Ahır içi",         -128f,   12.5f, 452f,    0f, true),
        new Spot("Kazı yeri",          98f,   0f,   330f,    45f, false),
        new Spot("Korkuluk tarlası",  190f,   0f,   360f,     0f, false),
        new Spot("Kulübe",            231f,   13f,  605.3f,   0f, true),
    };

    const float Warmup = 2.5f, StillTime = 4f, TurnTime = 4f;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Boot()
    {
        if (System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-perfbench") < 0) return;
        SaveGame.Disabled = true;   // oyuncunun kaydına dokunma
        var go = new GameObject("PerfBench");
        DontDestroyOnLoad(go);
        go.AddComponent<PerfBench>();
    }

    readonly StringBuilder report = new StringBuilder();
    Transform player, camHolder;
    MouseLook look;
    float feetOffset;

    ProfilerRecorder batches, setPass, tris, shadowCasters;
    readonly FrameTiming[] timing = new FrameTiming[4];

    IEnumerator Start()
    {
        Application.runInBackground = true;
        QualitySettings.vSyncCount = 0;
        Application.targetFrameRate = -1;
        yield return null;

        yield return SkipMenuAndIntro();
        yield return new WaitForSecondsRealtime(2f);

        var pgo = GameObject.Find("Player");
        player = pgo.transform;
        look = player.GetComponentInChildren<MouseLook>(true);
        camHolder = look.transform;
        feetOffset = Physics.Raycast(player.position + Vector3.up * 0.5f, Vector3.down, out RaycastHit h0, 10f, ~0, QueryTriggerInteraction.Ignore)
            ? player.position.y - h0.point.y : 1.1f;

        // Ölçüm sırasında olaylar (ahır, korkuluk) oyuncuyu kilitleyip kamerayı çevirmesin
        foreach (var b in FindObjectsByType<BarnScare>(FindObjectsSortMode.None)) b.enabled = false;
        var fl = camHolder.GetComponentInChildren<Flashlight>(true);
        if (fl) fl.SetOn(true, false);

        batches = ProfilerRecorder.StartNew(ProfilerCategory.Render, "Batches Count");
        setPass = ProfilerRecorder.StartNew(ProfilerCategory.Render, "SetPass Calls Count");
        tris = ProfilerRecorder.StartNew(ProfilerCategory.Render, "Triangles Count");
        shadowCasters = ProfilerRecorder.StartNew(ProfilerCategory.Render, "Shadow Casters Count");

        report.AppendLine("STRAWMAN perfbench " + System.DateTime.Now.ToString("yyyy-MM-dd HH:mm"));
        report.AppendLine("GPU: " + SystemInfo.graphicsDeviceName + " (" + SystemInfo.graphicsDeviceType + ", " + SystemInfo.graphicsMemorySize + " MB)");
        report.AppendLine("CPU: " + SystemInfo.processorType + " x" + SystemInfo.processorCount + ", RAM " + SystemInfo.systemMemorySize + " MB");
        report.AppendLine("Ekran: " + Screen.width + "x" + Screen.height + " " + Screen.fullScreenMode + ", kalite " + QualitySettings.names[QualitySettings.GetQualityLevel()] + ", vSync kapalı");
        report.AppendLine("Sayaçlar: batches " + batches.Valid + ", setpass " + setPass.Valid + ", tris " + tris.Valid + ", shadowCasters " + shadowCasters.Valid
            + ", frameTiming " + FrameTimingManager.IsFeatureEnabled());
        report.AppendLine();
        report.AppendLine("nokta | hal | kare | ort FPS | %1 düşük FPS | en uzun ms | >50ms | CPU ms | GPU ms | batches | setpass | üçgen | gölge düşüren");

        foreach (var s in Spots)
        {
            Place(s);
            yield return new WaitForSecondsRealtime(Warmup);
            yield return Measure(s, "durağan", 0f, StillTime);
            yield return Measure(s, "dönerken", 360f, TurnTime);
        }

        string path = Path.Combine(Application.persistentDataPath, "perfbench.txt");
        File.WriteAllText(path, report.ToString());
        Debug.Log("[PerfBench] yazıldı: " + path + "\n" + report);
        batches.Dispose(); setPass.Dispose(); tris.Dispose(); shadowCasters.Dispose();
        Application.Quit();
    }

    IEnumerator SkipMenuAndIntro()
    {
        var intro = FindAnyObjectByType<IntroCinematic>(FindObjectsInactive.Include);
        var menu = FindAnyObjectByType<MainMenu>();
        float t0 = Time.realtimeSinceStartup;
        while (!menu && Time.realtimeSinceStartup - t0 < 10f) { yield return null; menu = FindAnyObjectByType<MainMenu>(); }
        if (menu)
        {
            typeof(MainMenu).GetMethod("OnStart", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic).Invoke(menu, null);
            t0 = Time.realtimeSinceStartup;
            while (MainMenu.IsOpen && Time.realtimeSinceStartup - t0 < 15f) yield return null;
        }
        if (intro)
        {
            var bf = System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic;
            var hf = typeof(IntroCinematic).GetField("handedOff", bf);
            var sk = typeof(IntroCinematic).GetField("skipClock", bf);
            t0 = Time.realtimeSinceStartup;
            while (hf != null && !(bool)hf.GetValue(intro) && Time.realtimeSinceStartup - t0 < 20f)
            {
                if (sk != null && (float)sk.GetValue(intro) < 0f) sk.SetValue(intro, 0f);
                yield return null;
            }
        }
    }

    void Place(Spot s)
    {
        float fromY = s.indoor ? s.pos.y : 120f;
        Vector3 p = new Vector3(s.pos.x, fromY, s.pos.z);
        if (Physics.Raycast(p, Vector3.down, out RaycastHit hit, 200f, ~0, QueryTriggerInteraction.Ignore))
            p.y = hit.point.y + feetOffset;
        var cc = player.GetComponent<CharacterController>();
        cc.enabled = false;
        player.position = p;
        player.rotation = Quaternion.Euler(0f, s.yaw, 0f);
        cc.enabled = true;
        look.Pitch = 0f;
        camHolder.localRotation = Quaternion.identity;
    }

    IEnumerator Measure(Spot s, string state, float turnDegrees, float duration)
    {
        var ms = new List<float>(1024);
        double cpu = 0, gpu = 0; int timed = 0;
        long bSum = 0, spSum = 0, trSum = 0, scSum = 0; int counted = 0;
        float yaw0 = player.eulerAngles.y, t = 0f;
        yield return null;
        while (t < duration)
        {
            float dt = Time.unscaledDeltaTime;
            t += dt;
            ms.Add(dt * 1000f);
            if (turnDegrees != 0f) player.rotation = Quaternion.Euler(0f, yaw0 + turnDegrees * Mathf.Clamp01(t / duration), 0f);

            // GPU süresi birkaç kare geriden gelir: son 4 karenin içinde dolu olanı al
            FrameTimingManager.CaptureFrameTimings();
            uint got = FrameTimingManager.GetLatestTimings((uint)timing.Length, timing);
            for (int i = 0; i < got; i++)
                if (timing[i].cpuMainThreadFrameTime > 0 && timing[i].gpuFrameTime > 0)
                {
                    cpu += timing[i].cpuMainThreadFrameTime; gpu += timing[i].gpuFrameTime; timed++;
                    break;
                }
            if (setPass.Valid) { spSum += setPass.LastValue; trSum += tris.LastValue; scSum += shadowCasters.LastValue; counted++; }
            if (batches.Valid) bSum += batches.LastValue;
            yield return null;
        }
        var sum = PerfStats.Summarize(ms);
        string Avg(long v) => counted > 0 && (v > 0 || batches.Valid) ? (v / counted).ToString() : "-";
        report.AppendLine(string.Format("{0} | {1} | {2} | {3:0} | {4:0} | {5:0.0} | {6} | {7} | {8} | {9} | {10} | {11} | {12}",
            s.name, state, sum.frames, sum.avgFps, sum.low1Fps, sum.maxMs, sum.spikes,
            timed > 0 ? (cpu / timed).ToString("0.0") : "-", timed > 0 ? (gpu / timed).ToString("0.0") : "-",
            Avg(bSum), Avg(spSum), Avg(trSum), Avg(scSum)));
    }
}
