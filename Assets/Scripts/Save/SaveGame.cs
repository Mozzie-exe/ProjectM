using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

// Tek yuvalı kayıt: persistentDataPath/kayit.json. Eşya, ipucu, kilit ve büyük olaylardan sonra kendiliğinden
// (SaveRunner), Esc menüsünden çıkarken ve pencere kapanırken yazılır. Ana menüdeki "Devam Et" bunu yükler.
// Sahne objeleri ISaveState ile kendi durumunu verir; anahtarları hiyerarşideki yollarıdır.
public static class SaveGame
{
    // Sahnede objelerin yeri/adı eski kayıtları bozacak kadar değişirse artır: eski kayıt yok sayılır
    public const int Version = 1;

    [Serializable]
    public class Data
    {
        public int version = Version;
        public List<string> itemIds = new List<string>(), itemNames = new List<string>(), clues = new List<string>();
        public Vector3 position;
        public float yaw, pitch, battery = 1f;
        public bool flashlightOn = true;
        public List<string> keys = new List<string>(), states = new List<string>();
    }

    public static string PathOverride;    // testler gerçek kayda dokunmasın
    public static bool Disabled;          // geliştirme araçları (PerfBench, DemoRecorder) kayıt yazmasın

    public static string FilePath => PathOverride ?? Path.Combine(Application.persistentDataPath, "kayit.json");

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatic() { PathOverride = null; Disabled = false; }

    // İlerleme oldu: uygun ilk anda otomatik kaydet
    public static void Request()
    {
        if (SaveRunner.Instance != null) SaveRunner.Instance.Request();
    }

    // ------------------------------------------------------------------ dosya
    // Yoksa, bozuksa ya da eski sürümse null
    public static Data Read()
    {
        try
        {
            if (!File.Exists(FilePath)) return null;
            return Parse(File.ReadAllText(FilePath));
        }
        catch (Exception e)
        {
            Debug.LogWarning("Kayıt okunamadı: " + e.Message);
            return null;
        }
    }

    public static Data Parse(string json)
    {
        var d = JsonUtility.FromJson<Data>(json);
        if (d == null || d.version != Version || d.keys.Count != d.states.Count || d.itemIds.Count != d.itemNames.Count) return null;
        return d;
    }

    // Önce yan dosyaya yazılır: yazarken elektrik giderse eski kayıt sağlam kalır
    public static bool Write(Data d)
    {
        if (Disabled) return false;
        try
        {
            string tmp = FilePath + ".tmp";
            File.WriteAllText(tmp, JsonUtility.ToJson(d));
            if (File.Exists(FilePath)) File.Replace(tmp, FilePath, null);
            else File.Move(tmp, FilePath);
            return true;
        }
        catch (Exception e)
        {
            Debug.LogWarning("Kayıt yazılamadı: " + e.Message);
            return false;
        }
    }

    public static void Delete()
    {
        if (Disabled) return;
        try { if (File.Exists(FilePath)) File.Delete(FilePath); }
        catch (Exception e) { Debug.LogWarning("Kayıt silinemedi: " + e.Message); }
    }

    // ------------------------------------------------------------------ sahne
    public static List<(string key, ISaveState obj)> Objects() => Objects(UnityEngine.SceneManagement.SceneManager.GetActiveScene());

    public static List<(string key, ISaveState obj)> Objects(UnityEngine.SceneManagement.Scene scene)
    {
        var seen = new Dictionary<string, int>();
        var list = new List<(string, ISaveState)>();
        foreach (var mb in scene.GetRootGameObjects()
                     .SelectMany(r => r.GetComponentsInChildren<MonoBehaviour>(true)))
        {
            if (!(mb is ISaveState s)) continue;
            string key = mb.name;
            for (var p = mb.transform.parent; p != null; p = p.parent) key = p.name + "/" + key;
            key += ":" + mb.GetType().Name;
            // Aynı yolda aynı adlı ikinci obje: sıra numarası eklenir
            seen.TryGetValue(key, out int n);
            seen[key] = n + 1;
            list.Add((n == 0 ? key : key + "#" + n, s));
        }
        return list;
    }

    public static Data Capture(Vector3 position, float yaw, float pitch)
    {
        var d = new Data { position = position, yaw = yaw, pitch = pitch };
        var inv = PlayerInventory.Instance;
        if (inv != null)
            foreach (var id in inv.ItemIdsHeld) { d.itemIds.Add(id); d.itemNames.Add(inv.DisplayName(id)); }
        if (Notebook.Instance != null) d.clues.AddRange(Notebook.Instance.Entries.Select(e => e.id));
        var light = UnityEngine.Object.FindAnyObjectByType<Flashlight>(FindObjectsInactive.Include);
        if (light != null) d.flashlightOn = light.IsOn;
        var battery = UnityEngine.Object.FindAnyObjectByType<FlashlightBattery>(FindObjectsInactive.Include);
        if (battery != null) d.battery = battery.charge;
        foreach (var (key, obj) in Objects())
        {
            string s = obj.SaveState();
            if (s == null) continue;
            d.keys.Add(key);
            d.states.Add(s);
        }
        return d;
    }

    public static void Apply(Data d)
    {
        // Önce taşınanlar ve ipuçları: sahnedeki şartlar (Progress) bunlara bakıyor
        for (int i = 0; i < d.itemIds.Count; i++) PlayerInventory.Instance.Restore(d.itemIds[i], d.itemNames[i]);
        var clues = UnityEngine.Object.FindObjectsByType<ClueItem>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        foreach (var id in d.clues)
        {
            var c = clues.FirstOrDefault(x => x.entry.id == id);
            if (c == null) { Debug.LogWarning("Kayıttaki ipucu sahnede yok: " + id); continue; }
            Notebook.Instance.Restore(c.entry);
            if (c.removeAfterReading) c.gameObject.SetActive(false);
        }
        foreach (var a in UnityEngine.Object.FindObjectsByType<ProgressActivator>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            a.Refresh();

        var byKey = Objects().ToDictionary(o => o.key, o => o.obj);
        for (int i = 0; i < d.keys.Count; i++)
        {
            if (!byKey.TryGetValue(d.keys[i], out var obj)) { Debug.LogWarning("Kayıttaki obje sahnede yok: " + d.keys[i]); continue; }
            try { obj.LoadState(d.states[i]); }
            catch (Exception e) { Debug.LogException(e); }   // tek obje bozuksa gerisi yine yüklensin
        }

        var battery = UnityEngine.Object.FindAnyObjectByType<FlashlightBattery>(FindObjectsInactive.Include);
        if (battery != null) battery.charge = d.battery;
        var light = UnityEngine.Object.FindAnyObjectByType<Flashlight>(FindObjectsInactive.Include);
        if (light != null) light.SetOn(d.flashlightOn, false);

        var look = UnityEngine.Object.FindAnyObjectByType<MouseLook>(FindObjectsInactive.Include);
        var body = look.playerBody;
        var cc = body.GetComponent<CharacterController>();
        cc.enabled = false;
        body.SetPositionAndRotation(d.position, Quaternion.Euler(0f, d.yaw, 0f));
        cc.enabled = true;
        look.Pitch = d.pitch;
        look.transform.localRotation = Quaternion.Euler(look.Pitch, 0f, 0f);
        Physics.SyncTransforms();
        if (SaveRunner.Instance != null) SaveRunner.Instance.Loaded(d);
    }
}
