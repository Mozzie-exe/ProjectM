using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;

// Oyuncunun gördüğü her metnin tabloda iki dili de olmalı: sahnede biri Türkçe bir yazı ekleyip
// tabloyu unutursa bu test hangi metnin eksik olduğunu söyler.
public class LocCoverageTests
{
    const string ScenePath = "Assets/Scenes/SampleScene.unity";
    const string TablePath = "Assets/Resources/Localization/strings.txt";

    // Oyunda tablo Resources'tan yüklenir; Unity'nin TextAsset saymadığı bir uzantı (ör. .tsv) burada null döner
    [Test]
    public void RuntimeTableLoadsFromResources()
    {
        Assert.IsNotNull(UnityEngine.Resources.Load<UnityEngine.TextAsset>("Localization/strings"));
    }

    [Test]
    public void EveryPlayerTextHasBothLanguages()
    {
        List<string> texts;
        var open = SceneManager.GetSceneByPath(ScenePath);
        bool wasOpen = open.isLoaded;
        var scene = wasOpen ? open : EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Additive);
        try { texts = LocCollector.Collect(scene); }
        finally { if (!wasOpen) EditorSceneManager.CloseScene(scene, true); }

        var complete = new HashSet<string>();
        foreach (var (tr, en) in Loc.Parse(File.ReadAllText(TablePath)))
            if (!string.IsNullOrEmpty(tr) && !string.IsNullOrEmpty(en)) { complete.Add(tr); complete.Add(en); }

        var missing = texts.Where(t => !complete.Contains(t)).ToList();
        Assert.IsEmpty(missing, missing.Count + " metnin çevirisi eksik:\n" +
            string.Join("\n", missing.Take(30).Select(m => "  " + m.Replace("\n", "\\n"))));
    }
}
