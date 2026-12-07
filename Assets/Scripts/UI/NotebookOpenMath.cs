using UnityEngine;

// Not defteri açılışının eğrileri. t: açılışın kaçıncı saniyesinde olduğumuz (0..OpenTime);
// kapanış aynı eğrileri tersine, daha hızlı oynatır (NotebookFlow).
public static class NotebookOpenMath
{
    public const float OpenTime = 0.5f;
    public const float CloseTime = 0.3f;
    public const float SoundAt = 0.15f;       // kapak ayrılmaya başlarken defter açma sesi
    public const float RiseOffset = 120f;     // kapalı defter bu kadar aşağıdan kalkar (px)

    const float RiseEnd = 0.2f;
    const float CoverStart = 0.15f, CoverEnd = 0.45f;
    const float ContentStart = 0.4f;

    // Karartma ve vinyet: 0 → 0.2 sn doğrusal
    public static float DimAlpha(float t) => Mathf.Clamp01(t / RiseEnd);

    // Defter aşağıdan kalkar, yavaşlayarak oturur (ease-out)
    public static float BookRise(float t)
    {
        float x = Mathf.Clamp01(t / RiseEnd);
        return RiseOffset * (1f - x) * (1f - x);
    }

    // Ön kapak cilt etrafında 0° → 180° (ease-in-out)
    public static float CoverAngle(float t) => 180f * Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(CoverStart, CoverEnd, t));

    // Sayfadaki yazılar en sonda belirir
    public static float ContentAlpha(float t) => Mathf.InverseLerp(ContentStart, OpenTime, t);
}
