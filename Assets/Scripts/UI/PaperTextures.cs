using UnityEngine;

// Okuma ekranındaki kağıdın dokuları.
public static class PaperTextures
{
    public static readonly Color PaperColor = new Color(0.86f, 0.83f, 0.76f);
    public const float GhostStrength = 0.12f;

    // Arka resmi olmayan kağıdın arka yüzü: ön yüzün aynalı, gri ve çok soluk izi (ışığa tutulmuş kağıt gibi).
    // Doku okunmaz olsa da çalışır (RenderTexture üzerinden okunur).
    public static Texture2D Ghost(Texture front, Color paper, float strength, int maxSize = 512)
    {
        int w = front.width, h = front.height;
        float s = Mathf.Min(1f, (float)maxSize / Mathf.Max(w, h));
        w = Mathf.Max(1, Mathf.RoundToInt(w * s));
        h = Mathf.Max(1, Mathf.RoundToInt(h * s));

        var rt = RenderTexture.GetTemporary(w, h, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
        Graphics.Blit(front, rt, new Vector2(-1f, 1f), new Vector2(1f, 0f));
        var prev = RenderTexture.active;
        RenderTexture.active = rt;
        var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
        tex.ReadPixels(new Rect(0, 0, w, h), 0, 0);
        RenderTexture.active = prev;
        RenderTexture.ReleaseTemporary(rt);

        var px = tex.GetPixels();
        for (int i = 0; i < px.Length; i++)
        {
            float g = px[i].grayscale;
            var c = Color.Lerp(paper, new Color(g, g, g), strength);
            c.a = px[i].a;   // yırtık kenarlar arkada da saydam
            px[i] = c;
        }
        tex.SetPixels(px);
        tex.wrapMode = TextureWrapMode.Clamp;
        tex.Apply(false, false);
        return tex;
    }
}
