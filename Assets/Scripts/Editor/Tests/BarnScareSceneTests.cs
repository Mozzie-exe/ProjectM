using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

// 11 Aralık oyun testi: "balyaların atıldığı platformun altında kaldığım için balyaların düştüğünü gördüm sadece".
// Ahır olayı tetik alanının neresinde tetiklenirse tetiklensin, oyuncu düşen balyaları görebilmeli; samanlığın
// altı alana girmemeli.
public class BarnScareSceneTests
{
    const string ScenePath = "Assets/Scenes/SampleScene.unity";
    const float EyeHeight = 1.6f;
    const float BaleTopLift = 1.2f;      // balya merkezinin üstü; samanlık kenar kirişini sıyırmasın
    public const float MinVisibleShare = 0.9f;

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

    BarnScare FindScare()
    {
        foreach (var root in scene.GetRootGameObjects())
        {
            var s = root.GetComponentInChildren<BarnScare>(true);
            if (s != null) return s;
        }
        return null;
    }

    [Test]
    public void TriggerArea_SeesFallingBales()
    {
        var scare = FindScare();
        Assert.IsNotNull(scare);
        Assert.That(scare.bales.Length, Is.GreaterThan(0));

        int total = 0, seeing = 0;
        string blind = "";
        Vector3 half = scare.areaSize * 0.5f;
        for (float x = -half.x; x <= half.x + 1e-3f; x += 1.5f)
        for (float z = -half.z; z <= half.z + 1e-3f; z += 1.75f)
        {
            Vector3 w = scare.transform.TransformPoint(scare.areaCenter + new Vector3(x, 0f, z));
            if (!Physics.Raycast(new Vector3(w.x, w.y + half.y, w.z), Vector3.down, out RaycastHit ground,
                                 scare.areaSize.y + 2f, ~0, QueryTriggerInteraction.Ignore)) continue;
            Vector3 eye = ground.point + Vector3.up * EyeHeight;
            total++;
            bool sees = false;
            foreach (var b in scare.bales)
            {
                // Olayın kendi objeleri (balyalar, alttaki balyalar) engel sayılmaz
                bool blocked = Physics.Linecast(eye, b.position + Vector3.up * BaleTopLift, out RaycastHit hit, ~0,
                                                QueryTriggerInteraction.Ignore) && !hit.transform.IsChildOf(scare.transform);
                if (!blocked) { sees = true; break; }
            }
            if (sees) seeing++;
            else blind += "(" + x.ToString("0.0") + "," + z.ToString("0.0") + ") ";
        }
        Assert.That(total, Is.GreaterThan(20));
        Assert.That(seeing / (float)total, Is.GreaterThanOrEqualTo(MinVisibleShare),
                    seeing + "/" + total + " noktadan balya görünüyor; görmeyenler (yerel x,z): " + blind);
    }
}
