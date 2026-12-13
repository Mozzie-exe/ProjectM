using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

// Oyuncunun gördüğü metinleri sahneden ve koddan toplar; Tools > Localization > Collect Strings
// tabloda olmayanları strings.txt'ye boş karşı hücreyle ekler (çeviri elle yazılır).
public static class LocCollector
{
    const string TablePath = "Assets/Resources/Localization/strings.txt";

    // Kodun içinde yazılı, sahnede görünmeyen metinler
    public static readonly string[] CodeStrings =
    {
        "Yedek pil alındı.",
        "Kaydedildi",
        "Yedek pili feneri taktım.",
        "Kaz (basılı tut)",
        "İncele",
        "{0} alındı.",
        "Not defterine eklendi: {0}   [Tab]",
        "Not Defteri",
        "W/S  seç     [Tab]  Kapat",
        "Bulunan: {0} / {1}",
        "Henüz bir şey bulmadım.",
        "[R] Çevir    [E] Kapat",
        "Hold SPACE to skip",   // giriş sinematiğinin Text bileşeninde (IntroCinematicBuilder yazar)
    };

    // Kaynağı bugün İngilizce olan alanlar: bunların metni tablonun en sütununa yazılır
    public static readonly Dictionary<string, string[]> EnglishSourceFields = new Dictionary<string, string[]>
    {
        { "RadioMenuView", new[] { "settingsLabel", "sensitivityLabel", "soundLabel", "backLabel", "hint", "languageLabel",
                                   "invertLabel", "musicLabel", "effectsLabel", "brightnessLabel", "fullscreenLabel",
                                   "subtitlesLabel", "onLabel", "offLabel", "yesLabel", "noLabel" } },
        { "MainMenu", new[] { "startLabel", "settingsLabel", "quitLabel", "quitConfirm", "continueLabel", "newGameLabel",
                              "newGameConfirm", "newGameWarning" } },
        { "PauseMenu", new[] { "pausedCaption", "resumeLabel", "settingsLabel", "saveMenuLabel", "saveQuitLabel", "saveFailed", "progressWarning" } },
        { "CreditsScreen", new[] { "skipHint" } },
    };

    // Kimlik alanları: oyun mantığı bunlarla eşleşir (eşya/ipucu kimliği, obje adı, animator durumu), çevrilmez
    static readonly HashSet<string> IdentityFields = new HashSet<string>
    {
        "id", "itemId", "requiredKey", "requiredClue", "hintClue", "grantItemId", "requiredItem", "requiredTool",
        "houseLightsName", "idleState", "idleBreakState", "eatState",
    };

    static bool IsIdentity(string field) => IdentityFields.Contains(field) || field.EndsWith("Id") || field.StartsWith("m_");

    public static List<string> Collect(Scene scene) => Gather(scene).Select(g => g.text).Distinct().ToList();

    static IEnumerable<(string text, bool english)> Gather(Scene scene)
    {
        foreach (var root in scene.GetRootGameObjects())
        foreach (var mb in root.GetComponentsInChildren<MonoBehaviour>(true))
        {
            if (mb == null) continue;   // eksik script
            var type = mb.GetType();
            if (!string.IsNullOrEmpty(type.Namespace)) continue;   // Unity/UI/paket bileşenleri değil, oyunun kendi script'leri
            EnglishSourceFields.TryGetValue(type.Name, out var englishFields);

            var it = new SerializedObject(mb).GetIterator();
            bool enter = true;
            while (it.Next(enter))
            {
                bool isString = it.propertyType == SerializedPropertyType.String;
                enter = !isString;
                if (!isString || IsIdentity(it.name)) continue;
                var s = Loc.Normalize(it.stringValue);
                if (string.IsNullOrEmpty(s)) continue;
                yield return (s, englishFields != null && englishFields.Contains(it.name));
            }
        }
        foreach (var c in CodeStrings) yield return (Loc.Normalize(c), false);
    }

    [MenuItem("Tools/Localization/Collect Strings")]
    static void CollectOpenScene()
    {
        var table = File.Exists(TablePath) ? File.ReadAllText(TablePath) : "tr\ten\n";
        var known = new HashSet<string>();
        foreach (var (tr, en) in Loc.Parse(table)) { if (!string.IsNullOrEmpty(tr)) known.Add(tr); if (!string.IsNullOrEmpty(en)) known.Add(en); }

        var sb = new StringBuilder();
        int added = 0;
        foreach (var (text, english) in Gather(SceneManager.GetActiveScene()))
        {
            if (!known.Add(text)) continue;
            var cell = text.Replace("\n", "\\n");
            sb.Append(english ? "\t" + cell : cell + "\t").Append('\n');
            added++;
        }
        if (added > 0)
        {
            var prefix = table.Length > 0 && !table.EndsWith("\n") ? "\n" : "";
            File.AppendAllText(TablePath, prefix + sb, new UTF8Encoding(false));
            AssetDatabase.ImportAsset(TablePath);
        }
        Debug.Log("Localization: " + added + " satır eklendi (" + TablePath + ")");
    }
}
