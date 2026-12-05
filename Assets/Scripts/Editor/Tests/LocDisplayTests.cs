using NUnit.Framework;
using UnityEngine;

public class LocDisplayTests
{
    const string Key = "Settings.Language";
    string savedLang;
    bool hadLang;

    [SetUp]
    public void Setup()
    {
        hadLang = PlayerPrefs.HasKey(Key);
        savedLang = PlayerPrefs.GetString(Key, "");
        Loc.UseTable("tr\ten\nAl\tTake\nBodrum anahtarı\tBasement key\n{0} alındı.\t{0} taken.\n" +
                     "Not defterine eklendi: {0}   [Tab]\tAdded to notebook: {0}   [Tab]\nTakvim\tCalendar\n" +
                     "Bulunan: {0} / {1}\tFound: {0} / {1}");
        Loc.Current = Language.English;
    }

    [TearDown]
    public void Restore()
    {
        if (hadLang) PlayerPrefs.SetString(Key, savedLang); else PlayerPrefs.DeleteKey(Key);
        Loc.UseTable(null);
    }

    [Test]
    public void PickupItem_PromptIsTranslatedPerPart()
    {
        Assert.AreEqual("Take: Basement key", PickupItem.PromptText("Al", "Bodrum anahtarı"));
    }

    [Test]
    public void PickupItem_TakenTextUsesTemplateWhenMessageEmpty()
    {
        Assert.AreEqual("Basement key taken.", PickupItem.TakenText("", "Bodrum anahtarı"));
    }

    [Test]
    public void Notebook_AddedTextTranslatesTemplateAndTitle()
    {
        Assert.AreEqual("Added to notebook: Calendar   [Tab]", NotebookUI.AddedText("Takvim"));
    }

    [Test]
    public void Notebook_CounterTextIsTranslated()
    {
        Assert.AreEqual("Found: 4 / 7", NotebookUI.CounterText(4, 7));
        Loc.Current = Language.Turkish;
        Assert.AreEqual("Bulunan: 4 / 7", NotebookUI.CounterText(4, 7));
    }

    [Test]
    public void CreditsSource_FallsBackToTurkish()
    {
        Assert.AreEqual("TR", CreditsScreen.CreditsSource(Language.English, "TR", null));
        Assert.AreEqual("EN", CreditsScreen.CreditsSource(Language.English, "TR", "EN"));
        Assert.AreEqual("TR", CreditsScreen.CreditsSource(Language.Turkish, "TR", "EN"));
    }

    [Test]
    public void CreditsHeading_UppercasesWithLanguageCulture()
    {
        Assert.AreEqual("MUSIC", CreditsScreen.Heading("Music", Language.English));
        Assert.AreEqual("MÜZİK", CreditsScreen.Heading("Müzik", Language.Turkish));
    }

    [Test]
    public void Entry_EnglishImageUsedOnlyWhenPresent()
    {
        var tr = new Texture2D(2, 2);
        var en = new Texture2D(2, 2);
        var e = new Notebook.Entry { image = tr, backImage = tr };
        Assert.AreSame(tr, e.Front(Language.English));
        Assert.AreSame(tr, e.Back(Language.English));
        e.imageEn = en;
        e.backImageEn = en;
        Assert.AreSame(en, e.Front(Language.English));
        Assert.AreSame(en, e.Back(Language.English));
        Assert.AreSame(tr, e.Front(Language.Turkish));
        Object.DestroyImmediate(tr);
        Object.DestroyImmediate(en);
    }
}
