// Çalışma odasındaki masa olayının kuralları. Sahneye uygulayan DeskScare.
public static class DeskMath
{
    public const float BurstNear = 3.2f;     // oyuncu masaya bakıyorsa çekmece bu mesafede fırlar
    public const float BurstForce = 1.9f;    // bakmıyorsa en geç burada; fırlayan çekmece oyuncuya çarpmasın
    public const float BlinkLoop = 3.6f;

    // Karanlık aralıklar (başlangıç, bitiş); saniyede 3'ten az yanıp söner
    static readonly float[] Dark = { 0f, 0.35f, 1.1f, 1.25f, 1.5f, 2.1f, 2.9f, 3f };

    public static bool Bursts(float distance, bool inView) => distance <= BurstForce || (inView && distance <= BurstNear);

    // t: oyuncu odaya girdiğinden beri geçen süre
    public static bool LampOn(float t)
    {
        t %= BlinkLoop;
        for (int i = 0; i < Dark.Length; i += 2)
            if (t >= Dark[i] && t < Dark[i + 1]) return false;
        return true;
    }
}
