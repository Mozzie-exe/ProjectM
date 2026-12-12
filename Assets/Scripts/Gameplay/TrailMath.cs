using UnityEngine;

// Fener izi: ahırdan kulübeye sırayla yanan lambaların kuralları. Sahneye uygulayan LanternTrail.
public static class TrailMath
{
    public const float NearDistance = 12f;   // yanan lambaya bu kadar yaklaşınca söner
    public const float DarkTime = 1f;        // sönme ile ilerideki lambanın yanması arası
    public const float EmberTime = 1.8f;     // sönen lambanın fitili bu kadar sürede soğur
    public const float MaxGap = 70f;         // iki lamba arası en çok (kurulum)
    public const float PassMargin = 3f;      // oyuncu kulübeye lambadan bu kadar daha yakınsa onu geçmiştir

    public static bool Starts(bool hasKey, bool insideBarn, bool shedOpen) => hasKey && !insideBarn && !shedOpen;

    // Yanması gereken lamba: yanına gelinen ya da geride bırakılanlar atlanır. Geridekiler bir daha yanmaz, sonuncu kalır.
    public static int Next(Vector3[] lamps, Vector3 player, int lit)
    {
        int last = lamps.Length - 1;
        float left = Flat(player, lamps[last]);
        while (lit < last && (Flat(player, lamps[lit]) <= NearDistance || left <= Flat(lamps[lit], lamps[last]) - PassMargin)) lit++;
        return lit;
    }

    public static float Flat(Vector3 a, Vector3 b) => new Vector2(a.x - b.x, a.z - b.z).magnitude;

    // t: lamba söndüğünden beri geçen süre. Kor önce hızla, sonra yavaşça söner.
    public static float EmberGain(float t)
    {
        float k = 1f - Mathf.Clamp01(t / EmberTime);
        return k * k;
    }
}
