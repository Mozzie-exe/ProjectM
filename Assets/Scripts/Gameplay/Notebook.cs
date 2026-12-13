using System;
using System.Collections.Generic;
using UnityEngine;

// Bulunan ipuçlarının kaydı. Player objesine eklenir; NotebookUI bunu gösterir.
public class Notebook : MonoBehaviour
{
    [Serializable]
    public class Entry
    {
        public string id;
        public string title;
        public Texture2D image;
        public Texture2D backImage;
        [Tooltip("İngilizce modda gösterilecek kağıt (yazısı İngilizce); boşsa Türkçe resim")]
        public Texture2D imageEn;
        public Texture2D backImageEn;
        [TextArea] public string text;     // notun okunur hali
        [TextArea] public string comment;  // karakterin kısa yorumu

        public Texture2D Front(Language lang) => lang == Language.English && imageEn ? imageEn : image;
        public Texture2D Back(Language lang) => lang == Language.English && backImageEn ? backImageEn : backImage;
    }

    public static Notebook Instance { get; private set; }

    readonly List<Entry> entries = new List<Entry>();

    public IReadOnlyList<Entry> Entries => entries;
    public event Action<Entry> EntryAdded;

    void Awake()
    {
        Instance = this;
    }

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    public bool Has(string id)
    {
        foreach (var e in entries)
            if (e.id == id) return true;
        return false;
    }

    // Yeni eklendiyse true döner
    public bool Add(Entry entry)
    {
        if (entry == null || string.IsNullOrEmpty(entry.id) || Has(entry.id)) return false;
        entries.Add(entry);
        EntryAdded?.Invoke(entry);
        SaveGame.Request();
        return true;
    }

    // Kayıttan yükleme: "not defterine eklendi" yazısı çıkmadan
    public void Restore(Entry entry)
    {
        if (!Has(entry.id)) entries.Add(entry);
    }
}
