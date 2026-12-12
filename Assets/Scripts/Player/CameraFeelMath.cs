using UnityEngine;

// Kameranın hissi için saf hesaplar (CameraFeel kullanır, CameraFeelTests sınar).
// Açılar derece. "intensity" Ayarlar > Kafa sallanması (0-1): mide bulantısı için aynı ayar bunları da kısar.
public static class CameraFeelMath
{
    // K1: koşarken görüş açısı bu kadar genişler. Gerilim oyunu: hız hissi versin, güç hissi vermesin
    // (5° denendi, aksiyon oyunu gibi bulundu)
    public const float SprintFovKick = 2.5f;
    // K3 (yana yürürken yatma) denendi, oynayınca beğenilmedi ve kaldırıldı (11 Aralık)
    // Yumuşatma hızı (1/sn)
    public const float FovBlend = 5f;

    // K4: ahırda korkuluk belirirken sarsıntı (derece, saniye). Balya düşüşleri bilerek sarsmaz:
    // arka arkaya sarsıntı aksiyon sahnesine benzer ve asıl anın etkisini azaltır.
    public const float StingerShake = 2.2f, StingerShakeDuration = 0.6f;
    public const float ShakeFrequency = 18f;

    public static float TargetFov(float baseFov, bool sprinting, float intensity)
        => baseFov + (sprinting ? SprintFovKick * Mathf.Clamp01(intensity) : 0f);

    // 1'den 0'a hızla sönen zarf
    public static float ShakeEnvelope(float elapsed, float duration)
    {
        if (duration <= 0f || elapsed < 0f || elapsed >= duration) return 0f;
        float k = 1f - elapsed / duration;
        return k * k;
    }

    // Eksen başına -amplitude..amplitude arası pürüzsüz gürültü (Perlin)
    public static Vector3 ShakeAngles(float time, float amplitude)
    {
        if (amplitude <= 0f) return Vector3.zero;
        float f = time * ShakeFrequency;
        return new Vector3(
            Noise(f, 0.13f) * amplitude,
            Noise(f, 3.71f) * amplitude * 0.6f,
            Noise(f, 7.29f) * amplitude * 0.4f);
    }

    static float Noise(float x, float row) => Mathf.Clamp(Mathf.PerlinNoise(x, row) * 2f - 1f, -1f, 1f);

    // Tek sarsıntı yuvası: yenisi ancak o an daha güçlüyse eskisinin yerine geçer
    public struct ShakeState
    {
        float amplitude, duration, start;

        public void Add(float amp, float dur, float now)
        {
            if (amp * ShakeEnvelope(0f, dur) >= Amplitude(now))
            {
                amplitude = amp; duration = dur; start = now;
            }
        }

        public float Amplitude(float now) => amplitude * ShakeEnvelope(now - start, duration);
    }
}
