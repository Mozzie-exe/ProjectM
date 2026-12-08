using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

// Oyun sahnesindeki oyuncunun hızları (yol haritası 1.2): eskiden yürüme 8, koşma 14 idi; korkuyu öldürüyordu
public class PlayerSpeedTests
{
    const string ScenePath = "Assets/Scenes/SampleScene.unity";
    const string PrefabPath = "Assets/Prefabs/Player.prefab";
    Scene scene;
    bool openedHere;

    [OneTimeSetUp]
    public void OpenScene()
    {
        scene = SceneManager.GetSceneByPath(ScenePath);
        openedHere = !scene.isLoaded;
        if (openedHere) scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Additive);
    }

    [OneTimeTearDown]
    public void CloseScene()
    {
        if (openedHere) EditorSceneManager.CloseScene(scene, true);
    }

    PlayerMovement ScenePlayer()
    {
        PlayerMovement pm = null;
        foreach (var root in scene.GetRootGameObjects())
            if (!pm) pm = root.GetComponentInChildren<PlayerMovement>(true);
        Assert.IsNotNull(pm, "Sahnede PlayerMovement yok");
        return pm;
    }

    // 8 Aralık: önce 4 / 6.5 denendi, oynayınca 6 / 10.5'e çekildi (kullanıcı kararı)
    static void AssertSpeeds(PlayerMovement pm, string where)
    {
        Assert.That(pm.speed, Is.InRange(5.5f, 6.5f), where + ": yürüme");
        Assert.That(pm.sprintSpeed, Is.InRange(10f, 11f), where + ": koşma");
        Assert.That(pm.crouchSpeed, Is.LessThan(pm.speed * 0.6f), where + ": eğilme yürümeden belirgin yavaş olmalı");
        Assert.That(pm.crouchSpeed, Is.GreaterThan(1f), where + ": eğilme");
    }

    [Test]
    public void ScenePlayer_WalksAndRunsAtHorrorPace() => AssertSpeeds(ScenePlayer(), "sahne");

    [Test]
    public void PlayerPrefab_MatchesScene()
    {
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath);
        Assert.IsNotNull(prefab);
        var pm = prefab.GetComponentInChildren<PlayerMovement>(true);
        AssertSpeeds(pm, "prefab");
        var scenePm = ScenePlayer();
        Assert.AreEqual(scenePm.speed, pm.speed, "yürüme sahne ile aynı olmalı");
        Assert.AreEqual(scenePm.sprintSpeed, pm.sprintSpeed, "koşma sahne ile aynı olmalı");
        Assert.AreEqual(scenePm.crouchSpeed, pm.crouchSpeed, "eğilme sahne ile aynı olmalı");
    }
}
