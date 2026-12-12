using UnityEngine;

// Korkuluk izliyor: mesafe, açı ve zaman kuralları. Sahneye uygulayanlar ScarecrowWatch ve RoadScare.
// Oyuncu hiçbir korkuluğun döndüğünü ya da kaybolduğunu görmemeli.
public static class WatchMath
{
    public const float NoticeDistance = 25f;     // fotoğraftan önce: bu kadar yakından görülen korkuluk bir kez döner
    public const float MinTurnDistance = 3f;     // daha yakında kıpırdamaz, kolları oyuncuya çarpmasın
    public const float ArmHalfWidth = 2.2f;      // tarladaki korkuluğun kol yarı açıklığı

    public const float LampNear = 35f;           // oyuncu bakarken lamba bu mesafede söner
    public const float LampForce = 15f;          // bakmıyorsa en geç burada
    public const float LampOutAt = 0.9f;
    public const float BangDelay = 1f;           // lamba söndükten sonra kapı çarpması
    public const float RoadCrowNear = 18f;

    const float ViewMargin = 10f, ArmMargin = 5f;

    // Korkuluk kollarıyla birlikte görüş alanının tamamen dışında mı? Yakında kollar daha geniş açı kaplar.
    public static bool Unseen(float angleDeg, float halfViewDeg, float distance, float halfWidth)
    {
        float arms = Mathf.Atan2(halfWidth, Mathf.Max(0.01f, distance)) * Mathf.Rad2Deg + ArmMargin;
        return angleDeg > halfViewDeg + Mathf.Max(ViewMargin, arms);
    }

    // Fotoğraftan önce yalnızca fark edilmiş korkuluk, bir kez; sonra hepsi, her bakılmadığında
    public static bool ShouldTurn(bool unseen, float distance, bool hasPhoto, bool noticed, bool firstTurnUsed)
        => unseen && distance >= MinTurnDistance && (hasPhoto || (noticed && !firstTurnUsed));

    // Modelin önü yerel -Y; duruşu Euler(270, yaw, 0)
    public static float FacingYaw(Vector3 from, Vector3 to) => Mathf.Atan2(to.x - from.x, to.z - from.z) * Mathf.Rad2Deg;

    public static bool LampTrigger(float distance, bool inView) => distance <= LampForce || (inView && distance <= LampNear);

    // t: tetikten beri geçen süre. İki titreme, sonra söner.
    public static float LampGain(float t)
    {
        if (t >= LampOutAt) return 0f;
        bool dip = (t >= 0.15f && t < 0.25f) || (t >= 0.45f && t < 0.6f);
        return dip ? 0.15f : 1f;
    }

    // Görüş alanının köşesine kadar olan yarı açı (en geniş yön)
    public static float HalfView(float verticalFov, float aspect)
        => Mathf.Atan(Mathf.Tan(verticalFov * 0.5f * Mathf.Deg2Rad) * Mathf.Sqrt(1f + aspect * aspect)) * Mathf.Rad2Deg;
}
