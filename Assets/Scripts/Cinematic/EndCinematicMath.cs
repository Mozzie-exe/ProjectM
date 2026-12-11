using UnityEngine;

// Oyun sonu sinematiğinin saf hesapları (test edilebilir, sahneye bağlı değil).
public static class EndCinematicMath
{
    // Kapı bakışı: cesede döner (1.1 sn), bakar (0.6 sn), eski bakışa döner (1.3 sn)
    public const float DoorLookDuration = 3f;
    const float LookIn = 1.1f, LookHold = 1.7f;
    public static float DoorLookWeight(float t)
    {
        if (t <= LookIn) return Smooth(t / LookIn);
        if (t <= LookHold) return 1f;
        return 1f - Smooth((t - LookHold) / (DoorLookDuration - LookHold));
    }

    // E'ye basıldığı andaki oyuncu bakışından sinematiğin başlangıç pozuna geçiş
    public const float StartBlendDuration = 1.2f;
    public static float StartBlend(float t) => Smooth(t / StartBlendDuration);

    // Örtü köşesinin kalkma oranı (0..1): yumuşak başlar, yumuşak durur
    public static float CornerLift(float t, float start, float end) => Smooth((t - start) / Mathf.Max(0.01f, end - start));

    // Korkuluğun kameraya atılma oranı (0..1): hızlanarak gelir, siyah anında varır
    public static float LungeProgress(float t, float start, float end)
    {
        float u = Mathf.Clamp01((t - start) / Mathf.Max(0.01f, end - start));
        return u * u;
    }

    // Fener duraksamadan sonra iki kez söner/yanar; pencere dışında hep açık
    public static bool FlashlightOn(float t, float flickerStart)
    {
        float u = t - flickerStart;
        if (u >= 0.04f && u < 0.10f) return false;
        if (u >= 0.17f && u < 0.25f) return false;
        return true;
    }

    // Ceset sessizliğinde susturulan kanallar (Cinematic açık kalır: gıcırtı, korkuluk sesleri oradan).
    // SFX burada yok: mixer'da Cinematic onun altında, kısılırsa sinematik sesleri de susar.
    // SFX kaynakları EndCinematic.Hush'ta tek tek susturulur.
    public static readonly AudioChannel[] HushChannels = { AudioChannel.Music, AudioChannel.Ambience, AudioChannel.UI };

    // ---- Telefon konuşması (Wayne Richard'ı arar) ----
    // Replik sırası: R1, W1, R2, W2, R3, W3, R4, R5, R6, R7
    public const float RingAt = 0.3f, FirstLineAt = 3.0f, LineGap = 0.45f,
        HushAfterR4 = 0.2f, SilenceBeforeR5 = 2.0f, CreakAfterR5 = 0.3f, R6AfterBlack = 1.6f,
        R7Gap = 1.2f, EndAfterR7 = 1.5f;
    // Örtünün köşesi W3'ten önce kalkar; W3'te Wayne kendi bileğine bakar, R4'te cesede döner
    public const float PullBeforeW3 = 1.6f, PullDuration = 1.0f, WristAfterW3 = 0.5f;
    // Gıcırtıdan sonra: dönüş, duraksama, fener titremesi, atılma (temas = siyah)
    public const float TurnStartAfterCreak = 0.7f, TurnDuration = 0.4f, PauseDuration = 1.2f,
        FlickerDuration = 0.3f, LungeDuration = 0.35f;
    const float BlendEnd = 1.2f;

    public struct EndSchedule
    {
        public float[] lineStarts;
        public float ringAt, pull, pullEnd, wrist, back, hush, creak, turnStart, turnEnd, pauseEnd, lungeStart, black, end;
    }

    public static EndSchedule Schedule(float[] lineLengths)
    {
        var s = new EndSchedule { lineStarts = new float[10], ringAt = RingAt };
        s.lineStarts[0] = FirstLineAt;
        for (int i = 1; i <= 6; i++) s.lineStarts[i] = s.lineStarts[i - 1] + lineLengths[i - 1] + LineGap;
        s.pull = s.lineStarts[5] - PullBeforeW3;
        s.pullEnd = s.pull + PullDuration;
        s.wrist = s.lineStarts[5] + WristAfterW3;
        s.back = s.lineStarts[6];
        s.hush = s.lineStarts[6] + lineLengths[6] + HushAfterR4;
        s.lineStarts[7] = s.hush + SilenceBeforeR5;
        s.creak = s.lineStarts[7] + lineLengths[7] + CreakAfterR5;
        s.turnStart = s.creak + TurnStartAfterCreak;
        s.turnEnd = s.turnStart + TurnDuration;
        s.pauseEnd = s.turnEnd + PauseDuration;
        s.lungeStart = s.pauseEnd + FlickerDuration;
        s.black = s.lungeStart + LungeDuration;
        s.lineStarts[8] = s.black + R6AfterBlack;
        s.lineStarts[9] = s.lineStarts[8] + lineLengths[8] + R7Gap;
        s.end = s.lineStarts[9] + lineLengths[9] + EndAfterR7;
        return s;
    }

    // Poz zaman çizelgesinin düğümleri: 0, blend sonu, köşe, köşe sonu, bilek, cesede dönüş, gıcırtı.
    // Kamera ve eller bu sabit zamanlara göre yazılır; gıcırtıdan sonra kayma sabit (saldırı gerçek sürelerinde).
    public static readonly float[] PoseKnots = { 0f, BlendEnd, 13f, 14f, 15.1f, 18.5f, 20.5f };

    static float[] RealKnots(EndSchedule s) => new[] { 0f, BlendEnd, s.pull, s.pullEnd, s.wrist, s.back, s.creak };

    // Gerçek sinematik zamanı → poz zamanı
    public static float BeatTime(float t, EndSchedule s) => Piecewise(t, RealKnots(s), PoseKnots);

    public static float BeatTimeInverse(float old, EndSchedule s) => Piecewise(old, PoseKnots, RealKnots(s));

    static float Piecewise(float x, float[] xs, float[] ys)
    {
        if (x <= xs[0]) return ys[0] + (x - xs[0]);
        for (int i = 1; i < xs.Length; i++)
            if (x <= xs[i]) return Mathf.Lerp(ys[i - 1], ys[i], (x - xs[i - 1]) / Mathf.Max(1e-5f, xs[i] - xs[i - 1]));
        return x - xs[xs.Length - 1] + ys[ys.Length - 1];
    }

    static float Smooth(float s) { s = Mathf.Clamp01(s); return s * s * (3f - 2f * s); }
}
