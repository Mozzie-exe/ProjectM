using NUnit.Framework;
using UnityEngine;

public class LocTests
{
    const string Key = "Settings.Language";
    string savedLang;
    bool hadLang;

    [SetUp]
    public void Save()
    {
        hadLang = PlayerPrefs.HasKey(Key);
        savedLang = PlayerPrefs.GetString(Key, "");
        Loc.UseTable("tr\ten\nKapıyı Aç\tOpen door\nBir\\nİki\tOne\\nTwo\nTaslak\t\n{0} alındı.\t{0} taken.");
    }

    [TearDown]
    public void Restore()
    {
        if (hadLang) PlayerPrefs.SetString(Key, savedLang); else PlayerPrefs.DeleteKey(Key);
        Loc.UseTable(null);
    }

    [Test]
    public void T_TurkishSourceInEnglish_ReturnsEnglish()
    {
        Loc.Current = Language.English;
        Assert.AreEqual("Open door", Loc.T("Kapıyı Aç"));
    }

    [Test]
    public void T_EnglishSourceInTurkish_ReturnsTurkish()
    {
        Loc.Current = Language.Turkish;
        Assert.AreEqual("Kapıyı Aç", Loc.T("Open door"));
    }

    [Test]
    public void T_SameLanguage_ReturnsColumnText()
    {
        Loc.Current = Language.Turkish;
        Assert.AreEqual("Kapıyı Aç", Loc.T("Kapıyı Aç"));
    }

    [Test]
    public void T_Unknown_ReturnsInput()
    {
        Loc.Current = Language.English;
        Assert.AreEqual("Yok böyle", Loc.T("Yok böyle"));
        Assert.IsNull(Loc.T(null));
        Assert.AreEqual("", Loc.T(""));
    }

    [Test]
    public void T_IgnoresSurroundingWhitespaceAndCrlf()
    {
        Loc.Current = Language.English;
        Assert.AreEqual("One\nTwo", Loc.T(" Bir\r\nİki "));
    }

    [Test]
    public void T_EmptyTargetCell_FallsBackToInput()
    {
        Loc.Current = Language.English;
        Assert.AreEqual("Taslak", Loc.T("Taslak"));
    }

    [Test]
    public void F_TranslatesFormatThenFills()
    {
        Loc.Current = Language.English;
        Assert.AreEqual("Key taken.", Loc.F("{0} alındı.", "Key"));
    }

    [Test]
    public void Parse_HandlesCrlfBomAndBlankLines()
    {
        var rows = Loc.Parse("﻿tr\ten\r\nA\tB\r\n\r\n");
        Assert.AreEqual(1, rows.Count);
        Assert.AreEqual("A", rows[0].tr);
        Assert.AreEqual("B", rows[0].en);
    }

    [Test]
    public void Current_PersistsAndRaisesChangedOnce()
    {
        Loc.Current = Language.Turkish;
        int calls = 0;
        System.Action h = () => calls++;
        Loc.Changed += h;
        try
        {
            Loc.Current = Language.English;
            Loc.Current = Language.English;
        }
        finally { Loc.Changed -= h; }
        Assert.AreEqual("en", PlayerPrefs.GetString(Key));
        Assert.AreEqual(1, calls);
    }

    [Test]
    public void DefaultFor_TurkishSystemIsTurkish_OthersEnglish()
    {
        Assert.AreEqual(Language.Turkish, Loc.DefaultFor(SystemLanguage.Turkish));
        Assert.AreEqual(Language.English, Loc.DefaultFor(SystemLanguage.French));
        Assert.AreEqual(Language.English, Loc.DefaultFor(SystemLanguage.English));
    }
}
