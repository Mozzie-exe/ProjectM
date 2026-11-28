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

    // Ceset sessizliğinde susturulan kanallar (Cinematic açık kalır: dolap sesleri oradan)
    public static readonly AudioChannel[] HushChannels = { AudioChannel.Music, AudioChannel.SFX, AudioChannel.Ambience, AudioChannel.UI };

    // Siyah ekranda telefon titreşimi: from (çınlamanın bitişi) sonrası vızıltıların başlangıçları
    public const float PhoneGap = 0.8f, BuzzOn = 0.6f, BuzzOff = 0.4f, RoundGap = 1.5f, PhoneTail = 1.5f;
    public const int PhoneRounds = 3;
    // Tur = vızıltı + ara + vızıltı; turlar arası RoundGap
    public static float[] PhoneBuzzStarts(float from)
    {
        var s = new float[PhoneRounds * 2];
        for (int r = 0; r < PhoneRounds; r++)
        {
            float t = from + PhoneGap + r * (2f * BuzzOn + BuzzOff + RoundGap);
            s[2 * r] = t;
            s[2 * r + 1] = t + BuzzOn + BuzzOff;
        }
        return s;
    }

    // Son vızıltının bitişi + sessizlik: sinematik burada biter, credits başlar
    public static float PhoneEnd(float from)
    {
        var s = PhoneBuzzStarts(from);
        return s[s.Length - 1] + BuzzOn + PhoneTail;
    }

    static float Smooth(float s) { s = Mathf.Clamp01(s); return s * s * (3f - 2f * s); }
}
