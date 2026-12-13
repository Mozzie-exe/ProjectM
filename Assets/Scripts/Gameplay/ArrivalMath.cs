using UnityEngine;

// İlk 5 dakika: sinematikten sonra eve varışın kuralları. Sahneye uygulayan ArrivalScare.
public static class ArrivalMath
{
    public const float WindowNear = 56f;     // pencere bu mesafeden, oyuncu o yöne bakarken yanar
    public const float WindowMin = 28f;      // daha yakından bakılırsa siluet ele verir: yanmaz, yanıyorsa söner
    public const float WindowAngle = 36f;     // ekranda görünsün: posta kutusundan kapıya yürürken 31° yanda
    public const float WindowTime = 6.5f;

    public const int Knocks = 3;
    public const float KnockGap = 0.75f;
    public const float KnockDelay = 1.3f;    // kapı denendikten sonra
    public const float DoorNear = 6f, DoorLeave = 9f;   // denemeden uzaklaşan da duyar
    public const float HintDelay = 1.5f;     // son vuruştan sonra

    public static bool WindowStarts(float distance, float angle, bool sees)
        => sees && distance <= WindowNear && distance >= WindowMin && angle <= WindowAngle;

    // t: yanmaya başladığından beri geçen süre. Bir kez yoklayıp yanar, sonunda iki kez titreyip söner.
    public static float WindowGain(float t)
    {
        if (t < 0f || t >= WindowTime) return 0f;
        if (t < 0.12f) return 0.5f;
        if (t < 0.3f) return 0f;
        if ((t >= 5.6f && t < 5.75f) || (t >= 6f && t < 6.25f)) return 0.1f;
        return 1f;
    }

    // Vuruş anında kapının sarsılması (derece), hızla söner
    public static float Shake(float sinceKnock)
        => sinceKnock < 0f || sinceKnock > 0.35f ? 0f : 0.9f * Mathf.Exp(-sinceKnock * 12f) * Mathf.Cos(sinceKnock * 70f);
}
