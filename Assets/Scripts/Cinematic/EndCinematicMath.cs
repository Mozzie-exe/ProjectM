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

    // Dolabın açısı (derece), sinematik zamanında. Gıcırtıyla yavaşça CabinetPreLean'e eğilir,
    // devrilmede hızlanarak 35°'ye varır (ağır cisim: yavaş başlar, hızlanır).
    public const float CabinetPreLean = 5f, CabinetFinalAngle = 35f, CabinetFallDuration = 0.8f;
    public static float CabinetAngle(float t, float creakAt, float fallAt)
    {
        float lean = CabinetPreLean * Smooth((t - creakAt) / Mathf.Max(0.01f, fallAt - creakAt));
        float u = Mathf.Clamp01((t - fallAt) / CabinetFallDuration);
        return lean + (CabinetFinalAngle - CabinetPreLean) * u * u;
    }

    // Ceset sessizliğinde susturulan kanallar (Cinematic açık kalır: dolap sesleri oradan).
    // SFX burada yok: mixer'da Cinematic onun altında, kısılırsa dolap sesleri de susar.
    // SFX kaynakları EndCinematic.Hush'ta tek tek susturulur.
    public static readonly AudioChannel[] HushChannels = { AudioChannel.Music, AudioChannel.Ambience, AudioChannel.UI };

    // ---- Telefon konuşması (Wayne Richard'ı arar) ----
    // Replik sırası: R1, W1, R2, W2, R3, W3, R4, R5, R6, R7
    public const float RingAt = 0.3f, FirstLineAt = 3.0f, LineGap = 0.45f, ReachAfterW3 = 0.6f,
        HushAfterR4 = 0.2f, SilenceBeforeR5 = 2.0f, CreakAfterR5 = 0.3f, R6AfterBlack = 1.6f,
        R7Gap = 1.2f, EndAfterR7 = 1.5f, OldReach = 13f, OldCreak = 15f;
    // Gıcırtıdan sonraki eski aralıklar (dönüş, devrilme, siyah) aynen korunur
    const float TurnStartAfterCreak = 0.7f, TurnEndAfterCreak = 1.1f, BlackAfterCreak = 1.9f;
    const float BlendEnd = 1.2f;

    public struct EndSchedule
    {
        public float[] lineStarts;
        public float ringAt, reach, hush, creak, turnStart, turnEnd, fall, black, end;
    }

    public static EndSchedule Schedule(float[] lineLengths)
    {
        var s = new EndSchedule { lineStarts = new float[10], ringAt = RingAt };
        s.lineStarts[0] = FirstLineAt;
        for (int i = 1; i <= 6; i++) s.lineStarts[i] = s.lineStarts[i - 1] + lineLengths[i - 1] + LineGap;
        s.reach = s.lineStarts[5] + ReachAfterW3;
        s.hush = s.lineStarts[6] + lineLengths[6] + HushAfterR4;
        s.lineStarts[7] = s.hush + SilenceBeforeR5;
        s.creak = s.lineStarts[7] + lineLengths[7] + CreakAfterR5;
        s.turnStart = s.creak + TurnStartAfterCreak;
        s.turnEnd = s.fall = s.creak + TurnEndAfterCreak;
        s.black = s.creak + BlackAfterCreak;
        s.lineStarts[8] = s.black + R6AfterBlack;
        s.lineStarts[9] = s.lineStarts[8] + lineLengths[8] + R7Gap;
        s.end = s.lineStarts[9] + lineLengths[9] + EndAfterR7;
        return s;
    }

    // Yeni sinematik zamanı → eski poz zaman çizelgesi (kamera/eller eski zamanlara göre yazıldı).
    // Düğümler (0,0), (1.2,1.2), (reach,13), (creak,15); gıcırtıdan sonra kayma sabit.
    public static float BeatTime(float t, float reach, float creak) =>
        Piecewise(t, new[] { 0f, BlendEnd, reach, creak }, new[] { 0f, BlendEnd, OldReach, OldCreak });

    public static float BeatTimeInverse(float old, float reach, float creak) =>
        Piecewise(old, new[] { 0f, BlendEnd, OldReach, OldCreak }, new[] { 0f, BlendEnd, reach, creak });

    static float Piecewise(float x, float[] xs, float[] ys)
    {
        if (x <= xs[0]) return ys[0] + (x - xs[0]);
        for (int i = 1; i < xs.Length; i++)
            if (x <= xs[i]) return Mathf.Lerp(ys[i - 1], ys[i], (x - xs[i - 1]) / Mathf.Max(1e-5f, xs[i] - xs[i - 1]));
        return x - xs[xs.Length - 1] + ys[ys.Length - 1];
    }

    static float Smooth(float s) { s = Mathf.Clamp01(s); return s * s * (3f - 2f * s); }
}
