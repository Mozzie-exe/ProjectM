using NUnit.Framework;
using UnityEngine;
using UnityEngine.UI;

// Menülerdeki "emin misin?" adımı: Çık ve Ana Menü yanlışlıkla tek tıkla çalışmasın.
public class MenuConfirmTests
{
    const string LangKey = "Settings.Language";
    GameObject go;
    RadioMenuView view;
    string savedLang;
    bool hadLang;

    [SetUp]
    public void Setup()
    {
        hadLang = PlayerPrefs.HasKey(LangKey);
        savedLang = PlayerPrefs.GetString(LangKey, "");
        Loc.UseTable("tr\ten\nEvet\tYes\nHayır\tNo\nOyundan çıkılsın mı?\tQuit the game?");
        go = new GameObject("ConfirmTest");
        view = go.AddComponent<RadioMenuView>();
        view.Build("ConfirmTestUI", 0f);
        view.AddItem("Start", 0f, () => { });
        view.ShowSettings(false);
    }

    [TearDown]
    public void Teardown()
    {
        Object.DestroyImmediate(go);
        Loc.UseTable(null);
        if (hadLang) PlayerPrefs.SetString(LangKey, savedLang); else PlayerPrefs.DeleteKey(LangKey);
    }

    Transform Part(string name) => go.transform.Find("ConfirmTestUI/Confirm/" + name);
    Button Find(string name) => Part(name).GetComponent<Button>();

    [Test]
    public void Confirm_HidesMainListAndDoesNotRunYet()
    {
        bool ran = false;
        view.Confirm("Quit the game?", "", () => ran = true);
        Assert.IsTrue(view.InConfirm);
        Assert.IsFalse(view.MainList.interactable);
        Assert.IsFalse(ran);
    }

    [Test]
    public void Yes_RunsActionOnce()
    {
        int ran = 0;
        view.Confirm("Quit the game?", "", () => ran++);
        Find("Yes").onClick.Invoke();
        Assert.AreEqual(1, ran);
        Assert.IsFalse(view.InConfirm);
    }

    [Test]
    public void No_ReturnsToMainListWithoutRunning()
    {
        bool ran = false;
        view.Confirm("Quit the game?", "", () => ran = true);
        Find("No").onClick.Invoke();
        Assert.IsFalse(ran);
        Assert.IsFalse(view.InConfirm);
        Assert.IsTrue(view.MainList.interactable);
    }

    [Test]
    public void CancelConfirm_ReturnsToMainListWithoutRunning()
    {
        bool ran = false;
        view.Confirm("Quit the game?", "", () => ran = true);
        view.CancelConfirm();
        Assert.IsFalse(ran);
        Assert.IsFalse(view.InConfirm);
        Assert.IsTrue(view.MainList.interactable);
    }

    [Test]
    public void Question_FollowsLanguage()
    {
        Loc.Current = Language.Turkish;
        view.Confirm("Quit the game?", "", () => { });
        var q = Part("Question").GetComponent<Text>();
        Assert.AreEqual("Oyundan çıkılsın mı?", q.text);
        Assert.AreEqual("Evet", Part("Yes").GetComponent<Text>().text);
        Loc.Current = Language.English;
        Assert.AreEqual("Quit the game?", q.text);
        Assert.AreEqual("No", Part("No").GetComponent<Text>().text);
    }
}
