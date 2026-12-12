using NUnit.Framework;
using UnityEngine;

// Kilitli kapının yazısı: yanlış anahtarla da kapının kendi ipucu görünmeli
public class KeyLockTests
{
    const string Key = "Settings.Language";
    const string Bedroom = "Anahtarı yatak odasında olabilir.";
    const string Crow = "\"Korkuluk onu hep izliyor...\" Anahtar onda olabilir mi?";
    string savedLang;
    bool hadLang;
    GameObject go;

    [SetUp]
    public void SetUp()
    {
        hadLang = PlayerPrefs.HasKey(Key);
        savedLang = PlayerPrefs.GetString(Key, "");
        Loc.UseTable("tr\ten\nKilitli.\tLocked.\nBu anahtar uymuyor.\tThis key doesn't fit.\n" + Bedroom + "\tThe key might be in the bedroom.");
        Loc.Current = Language.Turkish;
    }

    [TearDown]
    public void TearDown()
    {
        if (hadLang) PlayerPrefs.SetString(Key, savedLang); else PlayerPrefs.DeleteKey(Key);
        Loc.UseTable(null);
        if (go) Object.DestroyImmediate(go);
    }

    KeyLock Lock(string hint, string clueHint = "")
    {
        go = new GameObject("kapi");
        go.AddComponent<Door>().lockedText = "Kapı kilitli.";
        var k = go.AddComponent<KeyLock>();
        k.noKeyMessage = "Kilitli.";
        k.hint = hint;
        k.clueHint = clueHint;
        return k;
    }

    [Test] public void NoKey_ShowsHint() => Assert.AreEqual("Kilitli. " + Bedroom, Lock(Bedroom).LockedLine(false, false));
    [Test] public void WrongKey_KeepsHint() => Assert.AreEqual("Bu anahtar uymuyor. " + Bedroom, Lock(Bedroom).LockedLine(true, false));
    [Test] public void NoHint_NoTrailingSpace() => Assert.AreEqual("Bu anahtar uymuyor.", Lock("").LockedLine(true, false));

    [Test]
    public void EmptyNoKeyMessage_UsesDoorText()
    {
        var k = Lock(Bedroom);
        k.noKeyMessage = "";
        Assert.AreEqual("Kapı kilitli. " + Bedroom, k.LockedLine(false, false));
    }

    [Test] public void ClueFound_PointsToClue() => Assert.AreEqual("Kilitli. " + Crow, Lock(Bedroom, Crow).LockedLine(false, true));
    [Test] public void ClueNotFound_ShowsHint() => Assert.AreEqual("Kilitli. " + Bedroom, Lock(Bedroom, Crow).LockedLine(false, false));

    [Test]
    public void English_TranslatesBothParts()
    {
        Loc.Current = Language.English;
        Assert.AreEqual("This key doesn't fit. The key might be in the bedroom.", Lock(Bedroom).LockedLine(true, false));
    }
}
