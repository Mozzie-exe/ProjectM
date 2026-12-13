using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

// Bütün giriş ve çıkışların ortak perdesi: görüntü hafif radyo paraziti arasından kararır ya da açılır, bütün sesler
// onunla birlikte söner ya da yükselir. Sahne yüklenirken de durur; pencere kapatılırken de kararır.
public class ScreenFade : MonoBehaviour
{
    const float MaxStep = 1f / 30f;      // yükleme takılmasından sonraki ilk uzun kare geçişi atlatmasın
    const float StaticBoost = 0.06f;

    static ScreenFade instance;
    static bool quitting;

    Image black;
    MenuStatic noise;
    Coroutine run;
    float level;

    public static float Level => instance != null ? instance.level : 0f;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatic()
    {
        instance = null;
        quitting = false;
        AudioListener.volume = 1f;
        Application.wantsToQuit -= WantsToQuit;
        Application.wantsToQuit += WantsToQuit;
    }

    static ScreenFade Get()
    {
        if (instance != null) return instance;
        var canvas = UiFactory.CreateCanvas("ScreenFade", 1000);
        DontDestroyOnLoad(canvas.gameObject);   // sahne yüklenirken de kara kalır
        instance = canvas.gameObject.AddComponent<ScreenFade>();
        instance.black = UiFactory.Panel("Black", canvas.transform, Color.clear, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
        var st = UiFactory.Rect("Static", canvas.transform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
        st.gameObject.AddComponent<RawImage>();
        instance.noise = st.gameObject.AddComponent<MenuStatic>();
        instance.noise.alpha = 0f;
        instance.Set(0f);
        return instance;
    }

    // Anında kapkara (sahne yeni açıldı, In ile açılacak)
    public static void SetBlack()
    {
        var f = Get();
        f.Stop();
        f.Set(1f);
    }

    public static void Out(float duration, Action done = null) => Get().Begin(1f, duration, done);
    public static void In(float duration)
    {
        if (!quitting) Get().Begin(0f, duration, null);
    }

    // 0..1 ilerleme → karanlık
    public static float Curve(float from, float to, float k) => Mathf.Lerp(from, to, Mathf.SmoothStep(0f, 1f, k));

    // Oyunu kapat: karar, sonra çık
    public static void Quit()
    {
        if (quitting) return;
        quitting = true;
        GameSettings.Save();
        Out(1.1f, () =>
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        });
    }

    // Pencerenin X'i ya da Alt+F4: önce kaydet ve karar. Karardıktan sonraki (ya da ikinci) istek hemen geçer.
    static bool WantsToQuit()
    {
        if (quitting) return true;
        if (SaveRunner.Instance != null) SaveRunner.Instance.Save();
        Quit();
        return false;
    }

    void Begin(float to, float duration, Action done)
    {
        Stop();
        run = StartCoroutine(Run(to, duration, done));
    }

    void Stop()
    {
        if (run != null) StopCoroutine(run);
        run = null;
    }

    IEnumerator Run(float to, float duration, Action done)
    {
        float from = level, t = 0f;
        while (t < duration)
        {
            t += Mathf.Min(Time.unscaledDeltaTime, MaxStep);
            float k = Mathf.Clamp01(t / duration);
            Set(Curve(from, to, k));
            noise.SetBoost(Mathf.Sin(k * Mathf.PI) * StaticBoost);
            yield return null;
        }
        Set(to);
        noise.SetBoost(0f);
        run = null;
        done?.Invoke();
    }

    void Set(float a)
    {
        level = a;
        black.color = new Color(0f, 0f, 0f, a);
        black.raycastTarget = a > 0.01f;   // kararırken tıklanmasın
        black.enabled = a > 0f;
        noise.gameObject.SetActive(a > 0f && a < 1f);
        AudioListener.volume = 1f - a;
    }
}
