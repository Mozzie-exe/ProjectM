using System.Collections.Generic;
using UnityEngine;

public enum Language { Turkish, English }

// Türkçe / İngilizce çeviri. Metinler Inspector'da ve kodda olduğu gibi durur; ekrana basılırken Loc.T ile
// seçili dile çevrilir. Tablo: Resources/Localization/strings.txt (.tsv değil: Unity onu TextAsset saymaz; tr<TAB>en, satır sonu hücrede "\n" olarak).
// Eşleme iki yönlü: aranan metin bir satırın Türkçe ya da İngilizce hücresiyle eşleşirse seçili dilin hücresi döner.
// Eksik çeviri çalışırken uyarı vermez; LocCoverageTests yakalar.
public static class Loc
{
    const string PrefKey = "Settings.Language";

    public static event System.Action Changed;

    public static Language Current
    {
        get
        {
            string v = PlayerPrefs.GetString(PrefKey, "");
            if (v == "tr") return Language.Turkish;
            if (v == "en") return Language.English;
            return DefaultFor(Application.systemLanguage);
        }
        set
        {
            bool changed = value != Current;
            PlayerPrefs.SetString(PrefKey, value == Language.Turkish ? "tr" : "en");
            if (changed) Changed?.Invoke();
        }
    }

    public static Language DefaultFor(SystemLanguage sys) => sys == SystemLanguage.Turkish ? Language.Turkish : Language.English;

    static Dictionary<string, (string tr, string en)> byText;   // normalize edilmiş metin → satır

    // Testler için tabloyu değiştirir; null verilirse sonraki çeviride Resources'tan yeniden yüklenir.
    public static void UseTable(string tsv) => byText = tsv == null ? null : Index(Parse(tsv));

    public static string T(string s)
    {
        if (string.IsNullOrEmpty(s)) return s;
        if (byText == null)
        {
            var asset = Resources.Load<TextAsset>("Localization/strings");
            byText = Index(Parse(asset ? asset.text : ""));
        }
        if (!byText.TryGetValue(Normalize(s), out var row)) return s;
        string target = Current == Language.Turkish ? row.tr : row.en;
        return string.IsNullOrEmpty(target) ? s : target;
    }

    public static string F(string format, params object[] args) => string.Format(T(format), args);

    // Dilin kuralıyla büyük harf: Türkçede "Dil" → "DİL", İngilizcede "Music" → "MUSIC" (tr-TR "MUSİC" yapardı)
    public static string Upper(string s, Language lang)
        => s?.ToUpper(lang == Language.Turkish ? new System.Globalization.CultureInfo("tr-TR") : System.Globalization.CultureInfo.InvariantCulture);

    public static string Normalize(string s) => s?.Replace("\r\n", "\n").Trim();

    public static List<(string tr, string en)> Parse(string tsv)
    {
        var rows = new List<(string tr, string en)>();
        if (string.IsNullOrEmpty(tsv)) return rows;
        var lines = tsv.TrimStart('﻿').Replace("\r\n", "\n").Split('\n');
        for (int i = 1; i < lines.Length; i++)   // ilk satır başlık
        {
            if (lines[i].Trim().Length == 0) continue;
            var cells = lines[i].Split('\t');
            rows.Add((Unescape(cells[0]), cells.Length > 1 ? Unescape(cells[1]) : ""));
        }
        return rows;
    }

    static string Unescape(string cell) => cell.Replace("\\n", "\n").Trim();

    static Dictionary<string, (string tr, string en)> Index(List<(string tr, string en)> rows)
    {
        var d = new Dictionary<string, (string tr, string en)>();
        foreach (var r in rows)   // aynı metin iki satırda varsa ilki kazanır
        {
            if (r.tr.Length > 0 && !d.ContainsKey(r.tr)) d[r.tr] = r;
            if (r.en.Length > 0 && !d.ContainsKey(r.en)) d[r.en] = r;
        }
        return d;
    }
}
