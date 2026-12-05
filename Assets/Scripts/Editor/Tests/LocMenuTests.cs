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
