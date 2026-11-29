using UnityEngine;

// Okuma ekranındaki kağıdın saf hesapları: zamana göre kat açıları, çevirme, esneme ve ağın bükülmesi.
// Kağıt yatay kat çizgileriyle eşit şeritlere bölünür; ortadaki şerit sabit kalır, katlar ortadan dışa açılır.
public static class PaperFoldMath
{
    public const float Rise = 0.2f, PerFold = 0.25f, Settle = 0.15f, Flip = 0.45f, Close = 0.25f;
    public const float FlipBendMax = 0.04f, RestCurl = 0.015f;
    const float LayerGap = 0.0005f;   // katlı destede her katman kameraya bu kadar yakın

    public static float OpenDuration(int folds) => Rise + Mathf.Max(0, folds) * PerFold + Settle;

    public static float RiseWeight(float t) => Smooth(t / Rise);

    // hinge: açılma sırası (0 ilk açılan)
    public static float HingeAngle(float t, int hinge, int folds)
    {
        float start = Rise + hinge * PerFold;
        return 180f * (1f - Smooth((t - start) / PerFold));
    }

    public static float[] HingeAngles(float t, int folds)
    {
        var a = new float[Mathf.Max(0, folds)];
        for (int i = 0; i < a.Length; i++) a[i] = HingeAngle(t, i, folds);
        return a;
    }

    public static float SettleWeight(float t, int folds) => Smooth((t - Rise - Mathf.Max(0, folds) * PerFold) / Settle);

    public static float FlipAngle(float t, bool toBack)
    {
        float u = Smooth(t / Flip);
        return toBack ? 180f * u : 180f * (1f - u);
    }

    public static float FlipBend(float t, bool stiff)
    {
        if (stiff) return 0f;
        return Mathf.Sin(Mathf.PI * Mathf.Clamp01(t / Flip)) * FlipBendMax;
    }

    public static float CloseWeight(float t) => Smooth(t / Close);

    // Kat çizgisi (alttan c. çizgi, şerit c ile c+1 arası) → açılma sırası
    static int OrderOfCrease(int crease, int fixedStrip)
    {
        return crease >= fixedStrip ? 2 * (crease - fixedStrip) : 2 * (fixedStrip - 1 - crease) + 1;
    }

    // uv (0..1) → yerel 3B konum. Merkez (0,0,0); +y yukarı, −z kameraya. hinges: açılma sırasına göre açılar (derece).
    public static Vector3 Deform(Vector2 uv, float[] hinges, float width, float height, float bend)
    {
        int folds = hinges != null ? hinges.Length : 0;
        int n = folds + 1;
        int f = folds / 2;
        float sh = height / n;
        float v = Mathf.Clamp01(uv.y) * height;
        int strip = Mathf.Min(n - 1, Mathf.FloorToInt(v / sh));

        float y, z = 0f;
        float layer = 0f;
        if (strip == f)
        {
            y = v;
        }
        else if (strip > f)
        {
            // Sabit şeridin üst kenarından yukarı doğru zincir; komşu katlar zıt yönde (akordeon)
            float py = (f + 1) * sh, pz = 0f, phi = 0f, sign = 1f;
            for (int k = f + 1; k <= strip; k++)
            {
                float a = hinges[OrderOfCrease(k - 1, f)];
                phi += sign * a * Mathf.Deg2Rad;
                sign = -sign;
                layer += a / 180f;
                float len = k < strip ? sh : v - k * sh;
                py += Mathf.Cos(phi) * len;
                pz += -Mathf.Sin(phi) * len;
            }
            y = py; z = pz;
        }
        else
        {
            // Sabit şeridin alt kenarından aşağı doğru zincir
            float py = f * sh, pz = 0f, phi = 0f, sign = 1f;
            for (int k = f - 1; k >= strip; k--)
            {
                float a = hinges[OrderOfCrease(k, f)];
                phi += sign * a * Mathf.Deg2Rad;
                sign = -sign;
                layer += a / 180f;
                float len = k > strip ? sh : (k + 1) * sh - v;
                py += -Mathf.Cos(phi) * len;
                pz += -Mathf.Sin(phi) * len;
            }
            y = py; z = pz;
        }

        float u = Mathf.Clamp01(uv.x);
        float w = 2f * u - 1f;
        z += bend * (1f - w * w) - bend * 0.5f;
        z -= LayerGap * layer;
        return new Vector3((u - 0.5f) * width, y - height * 0.5f, z);
    }

    static float Smooth(float s) { s = Mathf.Clamp01(s); return s * s * (3f - 2f * s); }
}
