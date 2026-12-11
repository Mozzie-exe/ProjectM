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
    public void Settings_HasFourteenRowsChainedInOrder()
    {
        var go = new GameObject("MenuTest");
        try
        {
            var rows = BuildView(go).SettingsRows;
            Assert.AreEqual(14, rows.Count);
            for (int i = 0; i < rows.Count; i++)
                Assert.AreSame(rows[(i + 1) % rows.Count], rows[i].navigation.selectOnDown, "satır " + i);
            Assert.IsInstanceOf<Slider>(rows[0]);
            Assert.IsNotNull(rows[1].GetComponent<MenuChoice>(), "Y ters aç/kapa satırı");
            Assert.AreEqual("FovSlider", rows[2].name);
            Assert.AreEqual("BobSlider", rows[3].name);
            Assert.IsInstanceOf<Slider>(rows[7], "Parlaklık");
            Assert.AreEqual("QualityLabel", rows[8].name);
            Assert.IsNotNull(rows[10].GetComponent<MenuChoice>(), "Kare sınırı");
            Assert.IsNotNull(rows[12].GetComponent<MenuChoice>(), "Dil");
            Assert.AreEqual("Back", rows[13].name);
        }
        finally { Object.DestroyImmediate(go); }
    }

    [Test]
    public void QualityRow_StepsAndWraps()
    {
        const string K = "Settings.Quality";
        bool had = PlayerPrefs.HasKey(K);
        int saved = PlayerPrefs.GetInt(K, 0);
        var go = new GameObject("MenuTest");
        try
        {
            GameSettings.Quality = 0;
            var choice = BuildView(go).SettingsRows[8].GetComponent<MenuChoice>();
            choice.onStep(1);
            Assert.AreEqual(1, GameSettings.Quality);
            choice.onStep(-1);
            choice.onStep(-1);
            Assert.AreEqual(QualitySettings.names.Length - 1, GameSettings.Quality);
        }
        finally
        {
            Object.DestroyImmediate(go);
            if (had) PlayerPrefs.SetInt(K, saved); else PlayerPrefs.DeleteKey(K);
        }
    }

    // Satırlar başlık ile ipucu (y -440) arasına, frekans göstergesinin (y 225) altına sığmalı
    [Test]
    public void Settings_RowsFitBetweenHeaderAndHint()
    {
        var go = new GameObject("MenuTest");
        try
        {
            var rows = BuildView(go).SettingsRows;
            float top = ((RectTransform)rows[0].transform).anchoredPosition.y;
            float bottom = ((RectTransform)rows[rows.Count - 1].transform).anchoredPosition.y;
            var header = ((RectTransform)rows[0].transform.parent.Find("Header")).anchoredPosition.y;
            Assert.Less(top, header - 30f);
            Assert.Greater(bottom, -440f + 35f);
            Assert.Less(header, 225f - 20f, "frekans göstergesinin altında");
        }
        finally { Object.DestroyImmediate(go); }
    }

    [Test]
    public void FrameLimitRow_StepsAndWraps()
    {
        const string K = "Settings.FrameLimit";
        bool had = PlayerPrefs.HasKey(K);
        int saved = PlayerPrefs.GetInt(K, 0);
        var go = new GameObject("MenuTest");
        try
        {
            GameSettings.FrameLimit = 0;
            var choice = BuildView(go).SettingsRows[10].GetComponent<MenuChoice>();
            choice.onStep(1);
            Assert.AreEqual(1, GameSettings.FrameLimit);
            choice.onStep(-1);
            choice.onStep(-1);
            Assert.AreEqual(GameSettings.FrameLimitOptions.Length - 1, GameSettings.FrameLimit);
        }
        finally
        {
            Object.DestroyImmediate(go);
            if (had) PlayerPrefs.SetInt(K, saved); else PlayerPrefs.DeleteKey(K);
        }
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
            var value = BuildView(go).SettingsRows[11].transform.parent.Find("SubtitlesValue").GetComponent<Text>();
            Assert.AreEqual("Açık", value.text);
            Loc.Current = Language.English;
            Assert.AreEqual("On", value.text);
            GameSettings.Subtitles = false;
            go.GetComponent<RadioMenuView>().SettingsRows[11].GetComponent<MenuChoice>().onStep(1);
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
