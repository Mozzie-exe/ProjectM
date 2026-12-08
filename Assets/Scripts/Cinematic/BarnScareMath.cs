using UnityEngine;

// Ahır gerilim olayının zamanlaması ve eğrileri (t = tetik anından beri geçen süre, saniye).
public static class BarnScareMath
{
    public const float T_Creak = 0f;
    public const float T_Pull = 0.3f, PullDuration = 0.6f;     // kamera samanlığa çekilir
    public const float T_Bales = 0.8f, BaleStagger = 0.12f;    // balyalar sırayla devrilir

    // Balya düşme sesleri (Resources/Barn, tepe ~0.86): üçü üst üste binse de toplam 1'i geçmesin
    // (eskiden 1.0/0.85/0.7, toplamı ~2.2'ye çıkabiliyordu)
    public const float BaleThudBase = 0.45f;
    public static float BaleThudVolume(int i) => BaleThudBase * (1f - i * 0.15f);
    public const float T_Steps = 1.0f;                          // samanlıkta uzaklaşan ayak sesi (isteğe bağlı)
    public const float T_Heart = 1.6f;
    public const float T_Whisper = T_Heart + 0.5f;            // Wayne'in fısıltısı ("...Kim var orada?")
    public const float T_Release = 3.2f;                       // kontrol geri gelir (korkuluğa bakış dahil)
    public const float TipDuration = 0.35f;
    public const float Gravity = 9.81f;
    // Kapı 8 Aralık'ta 1.5 m daha kapatıldı; açılınca eskisiyle aynı yere gitsin diye mesafe 2.5 → 4
    public const float DoorSlideDuration = 1.2f, DoorSlideDistance = 4f;

    // Kameranın samanlığa bakma ağırlığı: çekiş boyunca 0→1, bırakılana kadar 1.
    public static float LookWeight(float t)
    {
        if (t < T_Pull || t >= T_Release) return 0f;
        return Smooth((t - T_Pull) / PullDuration);
    }

    public static float SlideOffset(float t, float duration, float distance) =>
        Smooth(t / Mathf.Max(0.0001f, duration)) * distance;

    // Balya kenardan devrilirken açısı (yavaş başlar, hızlanır).
    public static float TipAngle(float tLocal)
    {
        float s = Mathf.Clamp01(tLocal / TipDuration);
        return s * s * 90f;
    }

    // Balyanın aşağı düştüğü mesafe; devrilmenin yarısında serbest düşüş başlar, yere değince durur.
    public static float FallDrop(float tLocal, float height)
    {
        float f = tLocal - TipDuration * 0.5f;
        if (f <= 0f) return 0f;
        return Mathf.Min(height, 0.5f * Gravity * f * f);
    }

    public static bool CanTrigger(bool doorOpen, bool alreadyFired) => doorOpen && !alreadyFired;

    // Korkuluk (v2): balyalar düşerken samanlıkta açılır, kamera balyalardan ona kayar.
    public const float T_Crow = 0.9f, T_CrowShift = 1.4f, CrowShiftDuration = 0.5f;
    // Sonrası: kontrol döndükten bu kadar saniye sonra samanlıktan tek gıcırtılar
    public static readonly float[] AfterCreakTimes = { 8f, 17f, 26f };

    // Kamera hedefinin balyalardan (0) korkuluğa (1) kayma ağırlığı; bırakılınca 0.
    public static float CrowWeight(float t)
    {
        if (t < T_CrowShift || t >= T_Release) return 0f;
        return Smooth((t - T_CrowShift) / CrowShiftDuration);
    }

    // Oyuncu korkuluğa bakmıyorsa (görüş dışı ya da arada engel) ya da ahırdan çıktıysa korkuluk kaybolur.
    public static bool ShouldVanish(float angleDeg, float halfAngleDeg, bool blocked, bool playerInBarn) =>
        !playerInBarn || blocked || angleDeg > halfAngleDeg + 10f;

    public static bool AfterCreakDue(float sinceRelease, int played) =>
        played < AfterCreakTimes.Length && sinceRelease >= AfterCreakTimes[played];

    // Bekleyişteki adım sesinin yeri: oyuncunun lead metre önü, samanlık kenarına (edgeA–edgeB) izdüşümü.
    public static Vector3 StepsPoint(Vector3 player, Vector3 edgeA, Vector3 edgeB, Vector3 inward, float lead)
    {
        Vector3 q = player + inward * lead;
        Vector3 ab = edgeB - edgeA; ab.y = 0f;
        Vector3 aq = q - edgeA; aq.y = 0f;
        float s = ab.sqrMagnitude > 1e-6f ? Mathf.Clamp01(Vector3.Dot(aq, ab) / ab.sqrMagnitude) : 0f;
        return Vector3.Lerp(edgeA, edgeB, s);
    }

    static float Smooth(float s) { s = Mathf.Clamp01(s); return s * s * (3f - 2f * s); }
}
