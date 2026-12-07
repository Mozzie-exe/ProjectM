using NUnit.Framework;
using UnityEngine;
using UnityEngine.UI;

public class LocMenuTests
{
    const string Key = "Settings.Language";
    string savedLang;
    bool hadLang;

    [SetUp]
    public void Setup()
    {
        hadLang = PlayerPrefs.HasKey(Key);
        savedLang = PlayerPrefs.GetString(Key, "");
        Loc.UseTable("tr\ten\nDil\tLanguage\nBaşla\tStart");
    }

    [TearDown]
    public void Restore()
    {
        if (hadLang) PlayerPrefs.SetString(Key, savedLang); else PlayerPrefs.DeleteKey(Key);
        Loc.UseTable(null);
    }

    [Test]
    public void Header_UppercasesWithLanguageCulture()
    {
        Loc.Current = Language.Turkish;
        Assert.AreEqual("DİL", RadioMenuView.Header("Language"));
        Loc.Current = Language.English;
        Assert.AreEqual("LANGUAGE", RadioMenuView.Header("Language"));
    }

    [Test]
    public void LanguageName_IsNotTranslated()
    {
        foreach (var l in new[] { Language.Turkish, Language.English })
        {
            Loc.Current = l;
            Assert.AreEqual("Türkçe", RadioMenuView.LanguageName(Language.Turkish));
            Assert.AreEqual("English", RadioMenuView.LanguageName(Language.English));
        }
    }

    static RadioMenuView BuildView(GameObject go)
    {
        var view = go.AddComponent<RadioMenuView>();
        view.Build("MenuTestUI", 0f);
        return view;
    }

    [Test]
    public void Settings_HasTenRowsChainedInOrder()
    {
        var go = new GameObject("MenuTest");
        try
        {
            var rows = BuildView(go).SettingsRows;
            Assert.AreEqual(10, rows.Count);
            for (int i = 0; i < rows.Count; i++)
                Assert.AreSame(rows[(i + 1) % rows.Count], rows[i].navigation.selectOnDown, "satır " + i);
            Assert.IsInstanceOf<Slider>(rows[0]);
            Assert.IsNotNull(rows[1].GetComponent<MenuChoice>(), "Y ters aç/kapa satırı");
            Assert.IsInstanceOf<Slider>(rows[5], "Parlaklık");
            Assert.IsNotNull(rows[8].GetComponent<MenuChoice>(), "Dil");
            Assert.AreEqual("Back", rows[9].name);
        }
        finally { Object.DestroyImmediate(go); }
    }

    [Test]
    public void InvertRow_StepTogglesSetting()
    {
        const string K = "Settings.InvertY";
        bool had = PlayerPrefs.HasKey(K);
        int saved = PlayerPrefs.GetInt(K, 0);
        var go = new GameObject("MenuTest");
        try
        {
            GameSettings.InvertY = false;
            var choice = BuildView(go).SettingsRows[1].GetComponent<MenuChoice>();
            choice.onStep(1);
            Assert.IsTrue(GameSettings.InvertY);
            choice.onStep(-1);
            Assert.IsFalse(GameSettings.InvertY);
        }
        finally
        {
            Object.DestroyImmediate(go);
            if (had) PlayerPrefs.SetInt(K, saved); else PlayerPrefs.DeleteKey(K);
        }
    }

    [Test]
    public void ToggleValues_Translate()
    {
        Loc.UseTable("tr\ten\nAçık\tOn\nKapalı\tOff");
        const string K = "Settings.Subtitles";
        bool had = PlayerPrefs.HasKey(K);
        int saved = PlayerPrefs.GetInt(K, 1);
        GameSettings.Subtitles = true;
        Loc.Current = Language.Turkish;
        var go = new GameObject("MenuTest");
        try
        {
            var value = BuildView(go).SettingsRows[7].transform.parent.Find("SubtitlesValue").GetComponent<Text>();
            Assert.AreEqual("Açık", value.text);
            Loc.Current = Language.English;
            Assert.AreEqual("On", value.text);
            GameSettings.Subtitles = false;
            go.GetComponent<RadioMenuView>().SettingsRows[7].GetComponent<MenuChoice>().onStep(1);
            Assert.IsTrue(GameSettings.Subtitles);
        }
        finally
        {
            Object.DestroyImmediate(go);
            if (had) PlayerPrefs.SetInt(K, saved); else PlayerPrefs.DeleteKey(K);
        }
    }

    [Test]
    public void MenuText_RetranslatesOnLanguageChange()
    {
        Loc.Current = Language.Turkish;
        var go = new GameObject("MenuTest");
        try
        {
            var view = go.AddComponent<RadioMenuView>();
            view.Build("MenuTestUI", 0f);
            var item = view.AddItem("Start", 0f, () => { }).GetComponent<Text>();
            Assert.AreEqual("Başla", item.text);
            Loc.Current = Language.English;
            Assert.AreEqual("Start", item.text);
        }
        finally { Object.DestroyImmediate(go); }
    }
}
